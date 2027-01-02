using DtoLayer.Identity;

namespace BusinessLayer.Repositories.Identity;

public sealed record Account(int Id, string UserName, string Email, string[] Roles, string Version, string DisplayName);

public interface IAuthRepository
{
    Task<bool> RegisterAsync(RegisterDto request, string role);
    Task<AdminChallenge?> BeginAdminAsync(LoginDto request);
    Task<(Account Account, string[] Codes)?> VerifyAdminAsync(AdminProof proof);
    Task<Account?> AuthenticateAsync(LoginDto request);
    Task<Account?> FindAsync(int userId);
    Task<long?> SaveSessionAsync(int userId, byte[] hash, DateTimeOffset now,
        DateTimeOffset expiresAt, byte[]? previousHash);
    Task<bool> IsActiveAsync(int userId, long sessionId, DateTimeOffset now);
    Task RevokeAsync(int userId, long sessionId, DateTimeOffset now);
}