using Aheyahey.Shared;
using Aheyahey.WebUI.Models;
using Aheyahey.WebUI.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Aheyahey.WebUI.ViewComponents;

public sealed class ProfileViewComponent(IHttpClientFactory factory) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(bool offline)
    {
        using var client = factory.CreateClient(ApiConnection.ClientName);
        if (!ListenerCookie.Attach(client, HttpContext)) return View(new ProfileMenu());

        if (offline) return View(new ProfileMenu(Unavailable: true));
        client.Timeout = TimeSpan.FromSeconds(4);
        var ct = HttpContext.RequestAborted;
        try
        {
            using var response = await client.GetAsync("api/auth/me", ct);
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                HttpContext.Response.Cookies.Delete(ListenerCookie.Name, new CookieOptions { Secure = true, Path = "/" });
                return View(new ProfileMenu());
            }
            if (response.IsSuccessStatusCode &&
                await response.Content.ReadFromJsonAsync<ListenerProfile>(ct) is { UserName.Length: > 0, Roles: not null } profile)
                return View(new ProfileMenu(profile));
        }
        catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException ||
                                   ex is OperationCanceledException && !ct.IsCancellationRequested)
        {
            // Connectivity failure is not proof of logout.
        }
        return View(new ProfileMenu(Unavailable: true));
    }
}
