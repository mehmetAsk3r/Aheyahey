using DtoLayer.Identity;

namespace BusinessLayer.Services.Identity;

public interface IAuthService
{
    Task<bool> RegisterAsync(RegisterDto request);
    Task<AdminChallenge?> BeginAdminAsync(LoginDto request);
    Task<AdminLoginResult?> VerifyAdminAsync(AdminProof proof);
    Task<TokenResponseDto?> LoginAsync(LoginDto request);
    Task<TokenResponseDto?> RefreshAsync(string token);
    Task<bool> IsCurrentAsync(int userId, long sessionId, string version);
    Task LogoutAsync(int userId, long sessionId);
}