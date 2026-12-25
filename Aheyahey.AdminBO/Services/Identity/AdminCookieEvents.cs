using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Aheyahey.AdminBO.Services.Identity;

public sealed class AdminCookieEvents(AdminAuthClient api) : CookieAuthenticationEvents
{
    public const string TokenName = "access_token";

    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        var token = context.Properties.GetTokenValue(TokenName);
        var ct = context.HttpContext.RequestAborted;
        try
        {
            if (token is not null)
            {
                var session = await api.SessionAsync(token, ct);
                if (session is not null && session.Id == context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier))
                    return;
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException ||
                                   ex is OperationCanceledException && !ct.IsCancellationRequested)
        {
            // End the local session if the API cannot confirm it.
        }

        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync(context.Scheme.Name);
    }
}
