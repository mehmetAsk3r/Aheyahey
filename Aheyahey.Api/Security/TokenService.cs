using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BusinessLayer.Repositories.Identity;
using BusinessLayer.Services.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Aheyahey.Api.Security;

internal sealed class TokenService(SigningCredentials signing) : ITokenService
{
    public const string Issuer = "Aheyahey.Api";
    public const string Audience = "Aheyahey";
    public const string Session = "session_id";
    public const string Version = "session_version";

    public string Create(Account account, long sessionId, DateTimeOffset now, DateTimeOffset expiresAt)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, account.Id.ToString()),
            new(ClaimTypes.Name, account.UserName),
            new("display_name", account.DisplayName),
            new(ClaimTypes.Email, account.Email),
            new(Session, sessionId.ToString()),
            new(Version, account.Version),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };
        claims.AddRange(account.Roles.Select(role => new Claim(ClaimTypes.Role, role)));
        var jwt = new JwtSecurityToken(Issuer, Audience, claims, now.UtcDateTime,
            expiresAt.UtcDateTime, signing);
        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }

    public static bool TryGetSession(ClaimsPrincipal principal, out int userId, out long sessionId)
    {
        sessionId = 0;
        return int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out userId)
            && long.TryParse(principal.FindFirstValue(Session), out sessionId);
    }
}