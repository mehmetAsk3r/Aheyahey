using System.Net;
using Aheyahey.AdminBO.Models.Catalog;
using Aheyahey.AdminBO.Services.Catalog;
using DtoLayer.Catalog;
using DtoLayer.Common;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

public sealed class ArtistsController(ArtistClient api, MediaClient media) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? q, int page = 1, CancellationToken ct = default)
    {
        if (!ModelState.IsValid || page < 1 || page > int.MaxValue / 100 || q?.Length > 150) return BadRequest();
        using var response = await api.SendAsync(HttpMethod.Get, $"?page={page}&q={Uri.EscapeDataString(q ?? "")}", ct);
        ViewData["Query"] = q;
        if (!response.IsSuccessStatusCode)
        {
            Response.StatusCode = (int)response.StatusCode;
            ViewData["Error"] = "Sanatçılar yüklenemedi. Lütfen tekrar deneyin.";
            return View(new PageResult<ArtistSummary>([], 0, 1, 25));
        }
        var result = await response.Content.ReadFromJsonAsync<PageResult<ArtistSummary>>(ct);
        if (page > 1 && result!.Items.Count == 0) return RedirectToAction(nameof(Index), new { q });
        return View(result);
    }

    [HttpGet]
    public Task<IActionResult> Create(CancellationToken ct) => ShowForm(new ArtistForm(), ct);

    private async Task<IActionResult> ShowForm(ArtistForm form, CancellationToken ct)
    {
        var images = await media.OptionsAsync(false, ct);
        if (images == null) ModelState.AddModelError("", "Görseller alınamadı. Kaydetmeden önce sayfayı yenileyin.");
        ViewData["Images"] = images;
        return View("Form", form);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        using var response = await api.SendAsync(HttpMethod.Get, $"/{id}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
        if (!response.IsSuccessStatusCode) return Failure("Sanatçı bilgileri alınamadı.");
        var artist = (await response.Content.ReadFromJsonAsync<ArtistDetails>(ct))!;
        ViewData["Albums"] = artist.Albums;
        return await ShowForm(new ArtistForm
        {
            Id = artist.Id, Name = artist.Name, Bio = artist.Bio, ImageUrl = artist.ImageUrl, ImageAssetId = artist.ImageAssetId
        }, ct);
    }

    [HttpPost]
    public Task<IActionResult> Create(ArtistForm form, CancellationToken ct) => Save(null, form, ct);

    [HttpPost]
    public Task<IActionResult> Edit([FromRoute] int id, ArtistForm form, CancellationToken ct) =>
        id > 0 && id == form.Id ? Save(id, form, ct) : Task.FromResult<IActionResult>(BadRequest());

    private async Task<IActionResult> Save(int? id, ArtistForm form, CancellationToken ct)
    {
        form.Id = id;
        if (!ModelState.IsValid) return await ShowForm(form, ct);
        using var response = await api.SendAsync(id == null ? HttpMethod.Post : HttpMethod.Put,
            id == null ? "" : $"/{id}", ct, new(form.Name, form.Bio, form.ImageUrl, form.ImageAssetId));
        if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", response.StatusCode == HttpStatusCode.BadRequest
                ? "Seçilen görseli ve HTTPS adresini kontrol edin."
                : "Kayıt doğrulanamadı. Tekrar denemeden önce listeyi kontrol edin.");
            return await ShowForm(form, ct);
        }
        TempData["Notice"] = id == null ? "Sanatçı eklendi." : "Sanatçı güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
    {
        using var response = await api.SendAsync(HttpMethod.Delete, $"/{id}", ct);
        if (response.StatusCode == HttpStatusCode.Conflict)
            return Failure("Bağlı kayıtları olan sanatçı silinemez.");
        if (!response.IsSuccessStatusCode) return Failure("Sanatçı silinemedi. Listeyi kontrol edin.");
        TempData["Notice"] = "Sanatçı silindi.";
        return RedirectToAction(nameof(Index));
    }

    private IActionResult Failure(string message)
    {
        TempData["Error"] = message;
        return RedirectToAction(nameof(Index));
    }
}
