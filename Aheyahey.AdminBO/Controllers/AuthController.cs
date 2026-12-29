using System.Security.Claims;
using Aheyahey.AdminBO.Services.Identity;
using DtoLayer.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

public sealed class AuthController(AdminAuthClient api) : Controller
{
    [HttpGet, AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return LocalRedirect(Destination(returnUrl));

        ViewData["ReturnUrl"] = Destination(returnUrl);
        return View();
    }

    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting(Aheyahey.Shared.HttpSecurity.AccountPolicy)]
    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> Login(LoginDto model, string? returnUrl, CancellationToken ct)
    {
        ViewData["ReturnUrl"] = Destination(returnUrl);
        if (!ModelState.IsValid)
            return Failure("Kullanıcı adınızı veya e-postanızı ve parolanızı girin.");

        try
        {
            var tokens = await api.LoginAsync(model, ct);
            if (tokens is null)
                return Failure("Giriş bilgileri geçersiz.");

            var session = await api.SessionAsync(tokens.AccessToken, ct);
            if (session is null)
            {
                await api.LogoutAsync(tokens.AccessToken, ct);
                return RedirectToAction(nameof(AccessDenied));
            }

            var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, session.Id));
            identity.AddClaim(new Claim(ClaimTypes.Name, session.UserName));
            identity.AddClaims(session.Roles.Select(role => new Claim(ClaimTypes.Role, role)));
            var properties = new AuthenticationProperties
            {
                ExpiresUtc = tokens.AccessExpiresAt,
                AllowRefresh = false,
                IsPersistent = false
            };
            properties.StoreTokens([new AuthenticationToken
            {
                Name = AdminCookieEvents.TokenName,
                Value = tokens.AccessToken
            }]);
            await HttpContext.SignInAsync(new ClaimsPrincipal(identity), properties);
            return LocalRedirect(Destination(returnUrl));
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
        {
            Response.StatusCode = 429;
            return Failure("Çok fazla giriş denemesi. Bir dakika sonra tekrar deneyin.");
        }
        catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException ||
                                   ex is OperationCanceledException && !ct.IsCancellationRequested)
        {
            Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            return Failure("Giriş hizmetine ulaşılamıyor. Lütfen tekrar deneyin.");
        }
    }

    [HttpGet, AllowAnonymous]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View("Login", (object)"Bu hesabın yönetim paneline erişim yetkisi yok.");
    }

    [HttpPost, Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var token = await HttpContext.GetTokenAsync(AdminCookieEvents.TokenName);
        await HttpContext.SignOutAsync();
        if (token is not null)
        {
            try { await api.LogoutAsync(token, ct); }
            catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException)
            {
                Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                return Failure("Bu tarayıcıdan çıkış yapıldı. Sunucudaki oturumun kapatıldığı doğrulanamadı.");
            }
        }
        return RedirectToAction(nameof(Login));
    }

    private string Destination(string? url) => Url.IsLocalUrl(url) ? url! : Url.Content("~/");

    private ViewResult Failure(string message) => View("Login", (object)message);
}