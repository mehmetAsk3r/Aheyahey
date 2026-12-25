using System.Security.Claims;
using System.Security.Cryptography;
using Aheyahey.Api.Security;
using BusinessLayer.Services.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Aheyahey.Api.DependencyInjection;

internal static class JwtRegistration
{
    internal static void AddJwtServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(sp =>
        {
            var value = configuration["Jwt:SigningKey"];
            if (string.IsNullOrWhiteSpace(value) && sp.GetRequiredService<IHostEnvironment>().IsDevelopment())
                return new SigningCredentials(new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32)),
                    SecurityAlgorithms.HmacSha256);

            if (string.IsNullOrWhiteSpace(value) ||
                !Convert.TryFromBase64String(value, new byte[value.Length], out var size) || size < 32)
                throw new InvalidOperationException("Jwt:SigningKey için en az 32 baytlık Base64 anahtar gerekli.");
            return new SigningCredentials(new SymmetricSecurityKey(Convert.FromBase64String(value)),
                SecurityAlgorithms.HmacSha256);
        });

        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<SigningCredentials>((options, signing) =>
            {
                options.MapInboundClaims = false;
                options.IncludeErrorDetails = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = signing.Key,
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ValidateIssuer = true,
                    ValidIssuer = TokenService.Issuer,
                    ValidateAudience = true,
                    ValidAudience = TokenService.Audience,
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = ClaimTypes.Name,
                    RoleClaimType = ClaimTypes.Role
                };
                options.Events = new JwtBearerEvents();
                options.Events.OnTokenValidated = async context =>
                {
                    var principal = context.Principal!;
                    var auth = context.HttpContext.RequestServices.GetRequiredService<IAuthService>();
                    if (!TokenService.TryGetSession(principal, out var userId, out var sessionId) ||
                        !await auth.IsCurrentAsync(userId, sessionId, principal.FindFirstValue(TokenService.Version) ?? ""))
                        context.Fail("Oturum geçersiz.");
                };
            }).ValidateOnStart();
    }
}