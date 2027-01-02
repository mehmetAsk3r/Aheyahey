using Aheyahey.Shared;
using DtoLayer.Identity;
using DtoLayer.Subscription;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Aheyahey.WebUI.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class RegistrationController(IHttpClientFactory factory) : Controller
{
    [HttpGet("/Auth/Register")]
    public IActionResult Register() => View();

    [HttpPost("/Auth/Register"), ValidateAntiForgeryToken, EnableRateLimiting(HttpSecurity.AccountPolicy)]
    public async Task<IActionResult> Register([FromForm] RegisterDto input, CancellationToken ct)
    {
        if (!ModelState.IsValid || !Enum.GetNames<PlanLevel>().Contains(input.Subscription))
            return Invalid("Bilgilerini, paket seçimini ve parola tekrarını kontrol et.");

        using var client = factory.CreateClient(ApiConnection.ClientName);
        client.Timeout = TimeSpan.FromSeconds(8);
        try
        {
            using var response = await client.PostAsJsonAsync("api/auth/register", input, ct);
            if (response.IsSuccessStatusCode)
            {
                TempData["Registered"] = true;
                return Redirect("/Auth/Login");
            }
            if ((int)response.StatusCode == 429)
            {
                Response.StatusCode = 429;
                return Invalid("Çok fazla deneme yaptın. Bir dakika sonra tekrar dene.");
            }
            if ((int)response.StatusCode == 400)
                return Invalid("Hesap oluşturulamadı. Kullanıcı adını, e-postanı ve parola kurallarını kontrol et.");
        }
        catch (Exception ex) when (ex is HttpRequestException || ex is OperationCanceledException && !ct.IsCancellationRequested)
        {
            // Do not automatically replay a registration after a timeout.
        }
        Response.StatusCode = 503;
        return Invalid("Kayıt sonucu doğrulanamadı. Tekrar denemeden önce giriş yapmayı dene.");
    }

    private ViewResult Invalid(string message)
    {
        ViewData["Error"] = message;
        return View("Register");
    }
}
