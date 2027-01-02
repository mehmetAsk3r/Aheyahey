using System.Net;
using System.Net.Http.Headers;
using Aheyahey.Shared;
using DtoLayer.Catalog;
using DtoLayer.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.WebUI.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class PlaybackController(IHttpClientFactory factory) : Controller
{
    private const string Cookie = Aheyahey.WebUI.Services.ListenerCookie.Name;

    [HttpGet("/Auth/Login")]
    public IActionResult Login(int? songId) => View(songId);

    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting(Aheyahey.Shared.HttpSecurity.AccountPolicy)]
    [HttpPost("/Auth/Login"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SignInListener(LoginDto input, int? songId, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            using var client = factory.CreateClient(ApiConnection.ClientName);
            using var response = await client.PostAsJsonAsync("api/auth/login", input, ct);
            if ((int)response.StatusCode == 429)
            {
                Response.StatusCode = 429;
                ModelState.AddModelError("", "Çok fazla giriş denemesi. Bir dakika sonra tekrar deneyin.");
                return View("Login", songId);
            }
            if (response.IsSuccessStatusCode &&
                await response.Content.ReadFromJsonAsync<TokenResponseDto>(ct) is { } tokens)
            {
                Response.Cookies.Append(Cookie, tokens.AccessToken, new CookieOptions
                {
                    HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict,
                    Path = "/", Expires = tokens.AccessExpiresAt
                });
                return songId is > 0 ? RedirectToAction(nameof(Detail), new { id = songId }) : Redirect("/");
            }
        }
        ModelState.AddModelError("", "Giriş yapılamadı. Bilgilerinizi kontrol edin.");
        return View("Login", songId);
    }

    [HttpPost("/Auth/Logout"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        Response.Cookies.Delete(Cookie, new CookieOptions { Secure = true, Path = "/" });
        using var client = Client();
        if (client != null)
        {
            client.Timeout = TimeSpan.FromSeconds(3);
            try
            {
                using var response = await client.PostAsync("api/auth/logout", null, ct);
                if (!response.IsSuccessStatusCode && response.StatusCode != HttpStatusCode.Unauthorized)
                    TempData["LogoutUnconfirmed"] = true;
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is OperationCanceledException && !ct.IsCancellationRequested)
            {
                TempData["LogoutUnconfirmed"] = true;
            }
        }
        return RedirectToAction(nameof(Login));
    }

    private HttpClient? Client()
    {

        var client = factory.CreateClient(ApiConnection.ClientName);
        if (!Services.ListenerCookie.Attach(client, HttpContext)) { client.Dispose(); return null; }
        return client;
    }

    [HttpGet("/Auth/AccessDenied")]
    public async Task<IActionResult> AccessDenied(int? songId, CancellationToken ct)
    {
        if (!ModelState.IsValid || songId is <= 0) return BadRequest();
        using var client = Client();
        if (client == null) return RedirectToAction(nameof(Login), new { songId });
        client.Timeout = TimeSpan.FromSeconds(5);
        try
        {
            var path = songId.HasValue ? $"api/songs/access?songId={songId}" : "api/songs/access";
            using var response = await client.GetAsync(path, ct);
            if (response.StatusCode == HttpStatusCode.Unauthorized)
                return RedirectToAction(nameof(Login), new { songId });
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                Response.StatusCode = 404;
                return View("Unavailable", songId.GetValueOrDefault());
            }
            response.EnsureSuccessStatusCode();
            var access = await response.Content.ReadFromJsonAsync<SongAccessDto>(ct)
                ?? throw new System.Text.Json.JsonException();
            if (access.CanPlay && songId.HasValue)
                return RedirectToAction(nameof(Detail), new { id = songId.Value });
            Response.StatusCode = 403;
            return View(access);
        }
        catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException ||
                                   ex is OperationCanceledException && !ct.IsCancellationRequested)
        {
            Response.StatusCode = 503;
            return View();
        }
    }

    [HttpGet("/Song/Detail/{id:int:min(1)}")]
    public async Task<IActionResult> Detail(int id, CancellationToken ct)
    {
        var page = Request.GetTypedHeaders().Accept?.Any(x => x.MediaType == "text/html") == true
            && Request.Headers["Sec-Fetch-Mode"] != "cors" && Request.Headers["X-Requested-With"] != "XMLHttpRequest";
        using var client = Client();
        if (client == null)
            return page ? RedirectToAction(nameof(Login), new { songId = id }) : Unauthorized();

        client.Timeout = TimeSpan.FromSeconds(5);
        try
        {
            using var result = await client.GetAsync($"api/songs/{id}", ct);
            if (result.StatusCode == HttpStatusCode.Unauthorized)
                return page ? RedirectToAction(nameof(Login), new { songId = id }) : Unauthorized();
            if (result.StatusCode == HttpStatusCode.Forbidden)
                return page ? RedirectToAction(nameof(AccessDenied), new { songId = id }) : StatusCode(403);
            if (result.StatusCode == HttpStatusCode.NotFound) return Unavailable(404);
            if (!result.IsSuccessStatusCode) return Unavailable(503);
            var song = await result.Content.ReadFromJsonAsync<SongDto>(ct);
            if (song == null) return Unavailable(503);
            return page ? View(song) : Json(song);
        }
        catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException ||
                                   ex is OperationCanceledException && !ct.IsCancellationRequested)
        {
            return Unavailable(503);
        }

        IActionResult Unavailable(int status)
        {
            if (!page) return StatusCode(status);
            Response.StatusCode = status;
            ViewData["SkipCatalog"] = status == 503;
            return View("Unavailable", id);
        }
    }

    [HttpPost("/Song/Playback/{id:int:min(1)}"), ValidateAntiForgeryToken]
    public Task<IActionResult> Begin(int id, CancellationToken ct) =>
        Forward(HttpMethod.Post, $"api/songs/{id}/playback", ct);

    [HttpPost("/Song/Play/{id:int:min(1)}/{playbackId:guid}"), ValidateAntiForgeryToken]
    public Task<IActionResult> Play(int id, Guid playbackId, CancellationToken ct) =>
        Forward(HttpMethod.Post, $"api/songs/{id}/play/{playbackId:D}", ct);

    [HttpGet("/Song/Stream/{id:int:min(1)}")]
    public Task<IActionResult> Audio(int id, Guid? playbackId, CancellationToken ct)
    {
        if (!ModelState.IsValid) return Task.FromResult<IActionResult>(BadRequest());
        var query = playbackId.HasValue ? $"?playbackId={playbackId:D}" : "";
        return Forward(HttpMethod.Get, $"api/songs/{id}/stream{query}", ct);
    }

    private async Task<IActionResult> Forward(HttpMethod method, string url, CancellationToken ct)
    {
        using var client = Client();
        if (client == null) return Unauthorized();
        using var request = new HttpRequestMessage(method, url);
        if (method == HttpMethod.Get && RangeHeaderValue.TryParse(Request.Headers.Range, out var range))
            request.Headers.Range = range;
        Response.Headers["Cross-Origin-Resource-Policy"] = "same-origin";
        Response.Headers.XContentTypeOptions = "nosniff";
        try
        {
            using var result = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
            var headers = result.Content.Headers;
            if (headers.ContentRange != null) Response.Headers.ContentRange = headers.ContentRange.ToString();
            if (!result.IsSuccessStatusCode || result.StatusCode == HttpStatusCode.NoContent)
                return StatusCode((int)result.StatusCode);
            Response.StatusCode = (int)result.StatusCode;
            Response.ContentLength = headers.ContentLength;
            Response.ContentType = headers.ContentType?.MediaType;
            Response.Headers.AcceptRanges = result.Headers.AcceptRanges.ToString();
            await result.Content.CopyToAsync(Response.Body, ct);
        }
        catch (Exception ex) when (ct.IsCancellationRequested &&
            ex is OperationCanceledException or IOException or HttpRequestException or ObjectDisposedException)
        {
            return new EmptyResult();
        }
        catch (Exception ex) when (ex is IOException or HttpRequestException or OperationCanceledException)
        {
            if (Response.HasStarted) HttpContext.Abort();
            else { Response.Clear(); return StatusCode(502); }
        }
        return new EmptyResult();
    }
}
