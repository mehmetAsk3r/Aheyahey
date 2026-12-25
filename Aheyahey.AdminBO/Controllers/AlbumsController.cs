using System.Net;
using Aheyahey.AdminBO.Models.Catalog;
using Aheyahey.AdminBO.Services.Catalog;
using DtoLayer.Catalog;
using DtoLayer.Common;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

public sealed class AlbumsController(AlbumClient api, MediaClient media) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? q, int page = 1, CancellationToken ct = default)
    {
        if (!ModelState.IsValid || page < 1 || page > int.MaxValue / 100 || q?.Length > 200) return BadRequest();
        using var response = await api.SendAsync(HttpMethod.Get, $"?page={page}&q={Uri.EscapeDataString(q ?? "")}", ct);
        ViewData["Query"] = q;
        if (!response.IsSuccessStatusCode)
        {
            Response.StatusCode = (int)response.StatusCode;
            ViewData["Error"] = "Albümler yüklenemedi. Lütfen tekrar deneyin.";
            return View(new PageResult<AlbumSummary>([], 0, 1, 25));
        }
        var result = await response.Content.ReadFromJsonAsync<PageResult<AlbumSummary>>(ct);
        if (page > 1 && result!.Items.Count == 0) return RedirectToAction(nameof(Index), new { q });
        return View(result);
    }

    [HttpGet]
    public Task<IActionResult> Create(int? artistId, CancellationToken ct) =>
        ShowForm(new AlbumForm { ArtistId = artistId }, ct);

    private async Task<IActionResult> ShowForm(AlbumForm form, CancellationToken ct)
    {
        using var response = await api.SendAsync(HttpMethod.Get, "/artists", ct);
        if (!response.IsSuccessStatusCode)
            ModelState.AddModelError("", "Sanatçılar yüklenemedi. Lütfen tekrar deneyin.");
        else
        {
            var choices = await response.Content.ReadFromJsonAsync<List<ArtistChoice>>(ct);
            form.Artists = choices!.Select(a => new Option(a.Id, a.Name)).ToList();
        }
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
        if (!response.IsSuccessStatusCode) return Failure("Albüm bilgileri alınamadı.");
        var album = (await response.Content.ReadFromJsonAsync<AlbumDetails>(ct))!;
        ViewData["Songs"] = album.Songs;
        return await ShowForm(new AlbumForm
        {
            Id = album.Id, Title = album.Title, ArtistId = album.ArtistId,
            ReleaseYear = album.ReleaseYear, CoverImageUrl = album.CoverImageUrl, CoverAssetId = album.CoverAssetId
        }, ct);
    }

    [HttpPost]
    public Task<IActionResult> Create(AlbumForm form, CancellationToken ct) => Save(null, form, ct);

    [HttpPost]
    public Task<IActionResult> Edit([FromRoute] int id, AlbumForm form, CancellationToken ct) =>
        id > 0 && id == form.Id ? Save(id, form, ct) : Task.FromResult<IActionResult>(BadRequest());

    private async Task<IActionResult> Save(int? id, AlbumForm form, CancellationToken ct)
    {
        form.Id = id;
        if (!ModelState.IsValid) return await ShowForm(form, ct);
        using var response = await api.SendAsync(id == null ? HttpMethod.Post : HttpMethod.Put,
            id == null ? "" : $"/{id}", ct, new(form.Title, form.ArtistId!.Value, form.ReleaseYear!.Value, form.CoverImageUrl, form.CoverAssetId));
        if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", response.StatusCode == HttpStatusCode.BadRequest
                ? "Sanatçı ve yıl alanlarını kontrol edin. Kapak için geçerli bir HTTPS adresi girin."
                : "Kayıt doğrulanamadı. Tekrar denemeden önce listeyi kontrol edin.");
            return await ShowForm(form, ct);
        }
        TempData["Notice"] = id == null ? "Albüm eklendi." : "Albüm güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
    {
        using var response = await api.SendAsync(HttpMethod.Delete, $"/{id}", ct);
        if (response.StatusCode == HttpStatusCode.Conflict)
            return Failure("Bağlı kayıtları olan albüm silinemez.");
        if (!response.IsSuccessStatusCode) return Failure("Albüm silinemedi. Listeyi kontrol edin.");
        TempData["Notice"] = "Albüm silindi.";
        return RedirectToAction(nameof(Index));
    }

    private IActionResult Failure(string message)
    {
        TempData["Error"] = message;
        return RedirectToAction(nameof(Index));
    }
}
