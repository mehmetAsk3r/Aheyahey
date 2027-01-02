using System.Data;
using System.Security.Cryptography;
using System.Text;
using BusinessLayer.Repositories.Identity;
using DataAccess.Context;
using DataAccess.Identity;
using DtoLayer.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Identity;

internal sealed partial class AuthRepository(AheyaheyContext db, UserManager<AppUser> users,
    SignInManager<AppUser> signIn, Microsoft.AspNetCore.DataProtection.IDataProtectionProvider protection, TimeProvider clock) : IAuthRepository
{
    public async Task<bool> RegisterAsync(RegisterDto request, string role)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var user = new AppUser
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            UserName = request.UserName,
            Email = request.Email.Trim()
        };
        if (!(await users.CreateAsync(user, request.Password)).Succeeded ||
            !(await users.AddToRoleAsync(user, role)).Succeeded)
            return false;

        await transaction.CommitAsync();
        return true;
    }

    public async Task<Account?> AuthenticateAsync(LoginDto request)
    {
        var key = request.UserNameOrEmail.Trim();
        var user = await users.FindByEmailAsync(key) ?? await users.FindByNameAsync(key);
        if (user != null && (user.TwoFactorEnabled || await IsAdminAsync(user))) return null;
        var result = user is { IsActive: true }
            ? await signIn.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true)
            : SignInResult.Failed;
        if (result.Succeeded && user != null && await ToAccountAsync(user) is { } account)
            return account.Roles.Any(IsAdminRole) ? null : account;

        db.AuditLogs.Add(new EntityLayer.Entities.Management.AuditLog
        {
            Action = result.IsLockedOut ? "Security.LockedOut" : "Security.LoginFailed",
            ResourceType = "Account", ResourceId = user?.Id.ToString(), Succeeded = false
        });
        await db.SaveChangesAsync();
        return null;
    }

    public async Task<Account?> FindAsync(int userId)
    {
        var user = await users.FindByIdAsync(userId.ToString());
        if (user is null || !user.IsActive || await users.IsLockedOutAsync(user))
            return null;
        return await ToAccountAsync(user);
    }

    private async Task<Account?> ToAccountAsync(AppUser user)
    {
        if (user.Email is null || user.UserName is null)
            return null;

        var roles = (await users.GetRolesAsync(user)).Order(StringComparer.Ordinal).ToArray();
        var admin = roles.Any(IsAdminRole);
        if (admin != user.TwoFactorEnabled) return null;
        // Bind both tokens to the current password stamp and role set.
        var state = user.SecurityStamp + (admin ? "|mfa-v1" : "") + "|" + string.Join("|", roles);
        var version = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(state)));
        return new Account(user.Id, user.UserName, user.Email, roles, version, $"{user.FirstName} {user.LastName}".Trim());
    }

    public async Task<long?> SaveSessionAsync(int userId, byte[] hash, DateTimeOffset now,
        DateTimeOffset expiresAt, byte[]? previousHash)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        if (previousHash is not null)
        {
            // A concurrent refresh can only consume the same row once.
            var changed = await db.RefreshTokens
                .Where(x => x.UserId == userId && x.TokenHash == previousHash &&
                            x.RevokedAt == null && x.ExpiresAt > now)
                .ExecuteUpdateAsync(set => set.SetProperty(x => x.RevokedAt, now));
            if (changed != 1)
                return null;
        }

        var session = new RefreshToken
        {
            UserId = userId, TokenHash = hash, CreatedAt = now, ExpiresAt = expiresAt
        };
        db.RefreshTokens.Add(session);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return session.Id;
    }

    public Task<bool> IsActiveAsync(int userId, long sessionId, DateTimeOffset now) =>
        db.RefreshTokens.AnyAsync(x => x.Id == sessionId && x.UserId == userId &&
            x.RevokedAt == null && x.ExpiresAt > now);

    public Task RevokeAsync(int userId, long sessionId, DateTimeOffset now) =>
        db.RefreshTokens.Where(x => x.Id == sessionId && x.UserId == userId && x.RevokedAt == null)
            .ExecuteUpdateAsync(set => set.SetProperty(x => x.RevokedAt, now));
}