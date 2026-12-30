using Aheyahey.AdminBO.Services.Catalog;
using DtoLayer.Communication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

[Authorize(Roles = "Admin,SuperAdmin"), AutoValidateAntiforgeryToken]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class PublishingController(PublishingClient api) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct, int page = 1, int? recipient = null)
    {
        if (!ModelState.IsValid || page is < 1 or > 10000000 || recipient <= 0) return BadRequest();
        ViewData["Recipient"] = recipient;
        using var result = await api.SendAsync(HttpMethod.Get, $"?page={page}", ct);
        return View(result.IsSuccessStatusCode ? await result.Content.ReadFromJsonAsync<PublishingPage>(ct) : null);
    }

    [HttpPost]
    public Task<IActionResult> Notice([FromForm] NoticeInput input, CancellationToken ct, [FromRoute] int id = 0) =>
        Save("announcements", id, input with { PublishAt = Utc(input.PublishAt), ExpiresAt = Utc(input.ExpiresAt) }, ct);

    [HttpPost]
    public Task<IActionResult> Banner([FromForm] BannerInput input, CancellationToken ct, [FromRoute] int id = 0) =>
        Save("banners", id, input with { StartsAt = Utc(input.StartsAt), EndsAt = Utc(input.EndsAt) }, ct);

    // datetime-local carries wall-clock values; the panel explicitly labels these fields UTC.
    private static DateTimeOffset? Utc(DateTimeOffset? date) =>
        date is { } value ? new DateTimeOffset(value.DateTime, TimeSpan.Zero) : null;

    [HttpPost]
    public Task<IActionResult> Send([FromForm] MessageInput input, CancellationToken ct) =>
        Save("notifications", 0, input, ct);

    private async Task<IActionResult> Save(string resource, int id, object input, CancellationToken ct)
    {
        if (!ModelState.IsValid || id < 0) return BadRequest();
        var suffix = "/" + resource + (id == 0 ? "" : "/" + id);
        using var result = await api.SendAsync(id == 0 ? HttpMethod.Post : HttpMethod.Put, suffix, ct, input);
        if (result.IsSuccessStatusCode)
            TempData["Notice"] = resource == "notifications" ? "Bildirim gönderildi." : "Yayın bilgileri kaydedildi.";
        else TempData["Error"] = (int)result.StatusCode switch
        {
            400 => "Yayın aralığını, görsel onayını ve site içi bağlantıyı kontrol edin.",
            404 => "Kayıt veya alıcı bulunamadı.",
            _ => "İşlem doğrulanamadı. Tekrar göndermeden önce listeyi kontrol edin."
        };
        return RedirectToAction(nameof(Index));
    }
}
