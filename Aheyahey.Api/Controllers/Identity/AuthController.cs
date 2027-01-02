using System.Security.Claims;
using Aheyahey.Api.Security;
using BusinessLayer.Services.Identity;
using DtoLayer.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.Api.Controllers.Identity;

[ApiController]
[Route("api/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AuthController(IAuthService auth) : ControllerBase
{
    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting(Aheyahey.Shared.HttpSecurity.AccountPolicy)]
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterDto request)
    {
        if (!await auth.RegisterAsync(request))
            return BadRequest(new { message = "Kayıt oluşturulamadı. Hesap bilgilerini ve paketi kontrol edin." });
        return StatusCode(StatusCodes.Status201Created);
    }

    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting(Aheyahey.Shared.HttpSecurity.AccountPolicy)]
    [HttpPost("admin/start")]
    [AllowAnonymous]
    public async Task<ActionResult<AdminChallenge>> StartAdmin(LoginDto request) =>
        await auth.BeginAdminAsync(request) is { } challenge ? Ok(challenge) : Unauthorized();

    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting(Aheyahey.Shared.HttpSecurity.AccountPolicy)]
    [HttpPost("admin/verify")]
    [AllowAnonymous]
    public async Task<ActionResult<AdminLoginResult>> VerifyAdmin(AdminProof proof) =>
        await auth.VerifyAdminAsync(proof) is { } result ? Ok(result) : Unauthorized();

    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting(Aheyahey.Shared.HttpSecurity.AccountPolicy)]
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenResponseDto>> Login(LoginDto request)
    {
        var result = await auth.LoginAsync(request);
        return result is null ? Unauthorized(new { message = "Giriş bilgileri geçersiz." }) : Ok(result);
    }

    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting(Aheyahey.Shared.HttpSecurity.AccountPolicy)]
    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenResponseDto>> Refresh(RefreshTokenDto request)
    {
        var result = await auth.RefreshAsync(request.RefreshToken);
        return result is null ? Unauthorized() : Ok(result);
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult Me() => Ok(new
    {
        id = User.FindFirstValue(ClaimTypes.NameIdentifier),
        userName = User.Identity!.Name,
        displayName = User.FindFirstValue("display_name") ?? User.Identity.Name,
        email = User.FindFirstValue(ClaimTypes.Email),
        roles = User.FindAll(ClaimTypes.Role).Select(x => x.Value)
    });

    [HttpGet("admin-session")]
    [Authorize(Policy = "AdminOnly")]
    public ActionResult<AdminSessionDto> AdminSession() =>
        new AdminSessionDto(User.FindFirstValue(ClaimTypes.NameIdentifier)!, User.Identity!.Name!,
            User.FindAll(ClaimTypes.Role).Select(x => x.Value).ToArray());

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        if (!TokenService.TryGetSession(User, out var userId, out var sessionId))
            return Unauthorized();
        await auth.LogoutAsync(userId, sessionId);
        return NoContent();
    }
}
