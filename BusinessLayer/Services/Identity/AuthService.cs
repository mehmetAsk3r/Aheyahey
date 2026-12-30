using System.Security.Cryptography;
using System.Text;
using BusinessLayer.Repositories.Identity;
using DtoLayer.Identity;
using EntityLayer.Enums;

namespace BusinessLayer.Services.Identity;

public sealed class AuthService(IAuthRepository repository, ITokenService tokens, TimeProvider clock) : IAuthService
{
    public Task<bool> RegisterAsync(RegisterDto request)
    {
        var role = Enum.GetNames<SubscriptionLevel>().SingleOrDefault(name =>
            name.Equals(request.Subscription, StringComparison.OrdinalIgnoreCase));
        return role is null ? Task.FromResult(false) : repository.RegisterAsync(request, role);
    }

    public Task<AdminChallenge?> BeginAdminAsync(LoginDto request) => repository.BeginAdminAsync(request);

    public async Task<AdminLoginResult?> VerifyAdminAsync(AdminProof proof)
    {
        if (await repository.VerifyAdminAsync(proof) is not { } verified) return null;
        var issued = await IssueAsync(verified.Account, null);
        return issued == null ? null : new(issued, verified.Codes);
    }

    public async Task<TokenResponseDto?> LoginAsync(LoginDto request)
    {
        var account = await repository.AuthenticateAsync(request);
        return account is null ? null : await IssueAsync(account, null);
    }

    public async Task<TokenResponseDto?> RefreshAsync(string token)
    {
        var separator = token.IndexOf('.');
        if (separator <= 0 || !int.TryParse(token.AsSpan(0, separator), out var id) || id <= 0)
            return null;

        var account = await repository.FindAsync(id);
        return account is null ? null : await IssueAsync(account, Hash(token, account.Version));
    }

    public async Task<bool> IsCurrentAsync(int userId, long sessionId, string version) =>
        await repository.IsActiveAsync(userId, sessionId, clock.GetUtcNow()) &&
        (await repository.FindAsync(userId))?.Version == version;

    public Task LogoutAsync(int userId, long sessionId) =>
        repository.RevokeAsync(userId, sessionId, clock.GetUtcNow());

    private static byte[] Hash(string token, string version) =>
        SHA256.HashData(Encoding.UTF8.GetBytes(token + ":" + version));

    private async Task<TokenResponseDto?> IssueAsync(Account account, byte[]? previousHash)
    {
        var now = clock.GetUtcNow();
        var refresh = $"{account.Id}.{Convert.ToHexString(RandomNumberGenerator.GetBytes(32))}";
        var refreshExpiry = now.AddDays(7);
        var session = await repository.SaveSessionAsync(account.Id, Hash(refresh, account.Version),
            now, refreshExpiry, previousHash);
        if (session is null)
            return null;

        var expiry = now.AddMinutes(15);
        return new TokenResponseDto
        {
            AccessToken = tokens.Create(account, session.Value, now, expiry),
            AccessExpiresAt = expiry,
            RefreshToken = refresh,
            RefreshExpiresAt = refreshExpiry
        };
    }
}