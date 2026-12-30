using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DataAccess.Identity;
using DtoLayer.Identity;
using EntityLayer.Entities.Management;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OtpNet;
using BusinessLayer.Repositories.Identity;

namespace DataAccess.Repositories.Identity;

internal sealed partial class AuthRepository
{
    private const string Provider = "Aheyahey.Admin";
    private sealed record Factor(string Seed, long LastStep, string[] RecoveryHashes);
    private sealed record Pending(string Hash, string? Seed, string Stamp, DateTimeOffset Expires);

    private static bool IsAdminRole(string role) => role is "Admin" or "SuperAdmin";
    private async Task<bool> IsAdminAsync(AppUser user) => (await users.GetRolesAsync(user)).Any(IsAdminRole);
    private static string Digest(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    private IDataProtector Protector(int id, string name) =>
        protection.CreateProtector("Aheyahey.Admin.v1", id.ToString(), name);

    private async Task<T?> LoadAsync<T>(int id, string name) where T : class
    {
        var row = await db.UserTokens.FindAsync(id, Provider, name);
        if (row?.Value == null) return null;
        return JsonSerializer.Deserialize<T>(Protector(id, name).Unprotect(row.Value));
    }

    private async Task StoreAsync<T>(int id, string name, T state)
    {
        var row = await db.UserTokens.FindAsync(id, Provider, name);
        if (row == null)
        {
            row = new IdentityUserToken<int> { UserId = id, LoginProvider = Provider, Name = name };
            db.UserTokens.Add(row);
        }
        row.Value = Protector(id, name).Protect(JsonSerializer.Serialize(state));
    }

    // Hold the user row through challenge consumption, replay checks and lockout updates.
    private Task<AppUser?> LockAsync(int id) => db.Users.FromSqlInterpolated(
        $"SELECT * FROM [AspNetUsers] WITH (UPDLOCK, ROWLOCK) WHERE [Id] = {id}").SingleOrDefaultAsync();

    private void LogFactor(int id, string action, bool ok) => db.AuditLogs.Add(new AuditLog
    {
        ActorId = ok ? id : null, Action = action, ResourceType = "Account",
        ResourceId = id.ToString(), Succeeded = ok
    });

    public async Task<AdminChallenge?> BeginAdminAsync(LoginDto request)
    {
        var key = request.UserNameOrEmail.Trim();
        var email = users.NormalizeEmail(key);
        var name = users.NormalizeName(key);
        var id = await db.Users.Where(u => u.NormalizedEmail == email || u.NormalizedUserName == name)
            .OrderByDescending(u => u.NormalizedEmail == email).Select(u => u.Id).FirstOrDefaultAsync();
        if (id == 0) return null;

        await using var tx = await db.Database.BeginTransactionAsync();
        var user = await LockAsync(id);
        if (user is not { IsActive: true } || await users.IsLockedOutAsync(user) || !await IsAdminAsync(user))
            return null;
        if (!await users.CheckPasswordAsync(user, request.Password))
        {
            await users.AccessFailedAsync(user);
            LogFactor(id, await users.IsLockedOutAsync(user) ? "Security.LockedOut" : "Security.LoginFailed", false);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return null;
        }

        var ticket = $"{id}.{Convert.ToHexString(RandomNumberGenerator.GetBytes(32))}";
        var seed = user.TwoFactorEnabled ? null : Base32Encoding.ToString(RandomNumberGenerator.GetBytes(20));
        var pending = new Pending(Digest(ticket), seed, await users.GetSecurityStampAsync(user), clock.GetUtcNow().AddMinutes(5));
        await StoreAsync(id, "Challenge", pending);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        var label = Uri.EscapeDataString(user.UserName!);
        return new(ticket, seed == null ? null :
            $"otpauth://totp/Aheyahey:{label}?secret={seed}&issuer=Aheyahey&digits=6&period=30");
    }

    public async Task<(Account Account, string[] Codes)?> VerifyAdminAsync(AdminProof proof)
    {
        var separator = proof.Ticket.IndexOf('.');
        if (separator <= 0 || !int.TryParse(proof.Ticket.AsSpan(0, separator), out var id) || id <= 0) return null;
        await using var tx = await db.Database.BeginTransactionAsync();
        var user = await LockAsync(id);
        if (user is not { IsActive: true } || await users.IsLockedOutAsync(user) || !await IsAdminAsync(user))
            return null;
        var pending = await LoadAsync<Pending>(id, "Challenge");
        var now = clock.GetUtcNow();
        if (pending == null || pending.Expires <= now || pending.Hash != Digest(proof.Ticket) ||
            pending.Stamp != user.SecurityStamp || user.TwoFactorEnabled != (pending.Seed == null)) return null;

        var setup = pending.Seed != null;
        var factor = setup ? new Factor(pending.Seed!, -1, []) : await LoadAsync<Factor>(id, "Factor");
        if (factor == null) return null;
        var code = proof.Code.Trim().Replace("-", "").Replace(" ", "").ToUpperInvariant();
        var recovery = !setup && code.Length == 32 && factor.RecoveryHashes.Contains(Digest(code));
        if (recovery)
        {
            factor = factor with { RecoveryHashes = factor.RecoveryHashes.Where(h => h != Digest(code)).ToArray() };
            LogFactor(id, "Security.RecoveryUsed", true);
        }
        else if (code.Length == 6 && code.All(char.IsAsciiDigit) &&
            new Totp(Base32Encoding.ToBytes(factor.Seed)).VerifyTotp(now.UtcDateTime, code, out var step,
                new VerificationWindow(previous: 1, future: 1)) && step > factor.LastStep)
        {
            factor = factor with { LastStep = step };
        }
        else
        {
            await users.AccessFailedAsync(user);
            LogFactor(id, await users.IsLockedOutAsync(user) ? "Security.LockedOut" : "Security.FactorFailed", false);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return null;
        }

        string[] codes = [];
        if (setup)
        {
            codes = Enumerable.Range(0, 10).Select(_ => Convert.ToHexString(RandomNumberGenerator.GetBytes(16))).ToArray();
            factor = factor with { RecoveryHashes = codes.Select(Digest).ToArray() };
            if (!(await users.SetTwoFactorEnabledAsync(user, true)).Succeeded) return null;
            LogFactor(id, "Security.FactorEnabled", true);
        }
        if (!(await users.ResetAccessFailedCountAsync(user)).Succeeded) return null;
        await StoreAsync(id, "Factor", factor);
        db.UserTokens.Remove((await db.UserTokens.FindAsync(id, Provider, "Challenge"))!);
        await db.SaveChangesAsync();
        if (await ToAccountAsync(user) is not { } account) return null;
        await tx.CommitAsync();
        return (account, codes);
    }
}
