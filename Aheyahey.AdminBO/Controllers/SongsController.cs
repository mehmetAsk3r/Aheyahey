using System.Net;
using DtoLayer.Catalog;
using DtoLayer.Common;
using DtoLayer.Subscription;
using Aheyahey.AdminBO.Services.Catalog;
using Aheyahey.AdminBO.Models.Catalog;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

public sealed class SongsController(SongClient api, AlbumClient albums, GenreClient genres, MediaClient media) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? q, int? albumId, PlanLevel? plan, int page = 1)
    {
        if (!ModelState.IsValid || page < 1 || page > int.MaxValue / 100 || q?.Length > 200) return BadRequest();
        var ct = HttpContext.RequestAborted;
        var query = $"?q={Uri.EscapeDataString(q ?? "")}&page={page}&albumId={albumId}&plan={plan}";
        using var response = await api.SendAsync(HttpMethod.Get, query, ct);
        ViewData["Albums"] = await AlbumOptions(ct);
        var result = response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<PageResult<SongDto>>(ct) : null;
        if (result == null || !ModelState.IsValid) ViewData["Error"] = "Şarkı veya albüm listesi alınamadı.";
        if (result != null && page > 1 && result.Items.Count == 0)
            return RedirectToAction(nameof(Index), new { q, albumId, plan });
        ViewData["Page"] = page;
        ViewData["Pages"] = result?.TotalPages ?? 0;
        return View(new ListPage<SongDto>(result?.Items ?? [], result?.TotalCount ?? 0, q, plan, albumId));
    }

    private async Task<List<Option>> AlbumOptions(CancellationToken ct)
    {
        using var response = await api.SendAsync(HttpMethod.Get, "/albums", ct);
        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Albümler alınamadı.");
            return [];
        }
        var rows = await response.Content.ReadFromJsonAsync<List<AlbumChoice>>(ct);
        return rows!.Select(a => new Option(a.Id, a.Name)).ToList();
    }

    [HttpGet]
    public Task<IActionResult> Create(int? albumId) => ShowForm(new SongForm { AlbumId = albumId });

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        using var response = await api.SendAsync(HttpMethod.Get, $"/{id}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
        if (!response.IsSuccessStatusCode) return Failure("Şarkı alınamadı.");
        var song = (await response.Content.ReadFromJsonAsync<SongDetails>(ct))!;
        return await ShowForm(new SongForm
        {
            Id = id, Title = song.Title, AlbumId = song.AlbumId, AudioAssetId = song.AudioAssetId,
            Duration = $"{(int)song.Duration.TotalMinutes:00}:{song.Duration.Seconds:00}",
            RequiredLevel = song.RequiredLevel, GenreIds = song.GenreIds, FeaturedArtistIds = song.FeaturedArtistIds
        });
    }

    private async Task<IActionResult> ShowForm(SongForm form)
    {
        var ct = HttpContext.RequestAborted;
        form.Albums = await AlbumOptions(ct);
        using var artists = await albums.SendAsync(HttpMethod.Get, "/artists", ct);
        using var options = await genres.SendAsync(HttpMethod.Get, "/options", ct);
        var audio = await media.OptionsAsync(true, ct);
        ViewData["Audio"] = audio;
        if (!artists.IsSuccessStatusCode || !options.IsSuccessStatusCode || audio == null)
        {
            ViewData["Blocked"] = true;
            ModelState.AddModelError("", "Seçenekler yüklenemedi. Sayfayı yenileyin.");
        }
        else
        {
            if (form.Albums.Count == 0 || audio.Count == 0)
                ViewData["Blocked"] = true;
            form.Artists = (await artists.Content.ReadFromJsonAsync<List<ArtistChoice>>(ct))!
                .Select(a => new Option(a.Id, a.Name)).ToList();
            form.Genres = (await options.Content.ReadFromJsonAsync<List<GenreChoice>>(ct))!
                .Select(g => new Option(g.Id, g.Name)).ToList();
        }
        return View("Form", form);
    }

    [HttpPost]
    public Task<IActionResult> Create(SongForm form) => Save(null, form);

    [HttpPost]
    public Task<IActionResult> Edit([FromRoute] int id, SongForm form) =>
        id > 0 && id == form.Id ? Save(id, form) : Task.FromResult<IActionResult>(BadRequest());

    private async Task<IActionResult> Save(int? id, SongForm form)
    {
        form.Id = id;
        if (!ModelState.IsValid) return await ShowForm(form);
        var parts = form.Duration.Split(':');
        var seconds = int.Parse(parts[0]) * 60 + int.Parse(parts[1]);
        if (seconds is <= 0 or >= 86400)
        {
            ModelState.AddModelError(nameof(form.Duration), "Süre sıfırdan büyük ve 24 saatten kısa olmalı.");
            return await ShowForm(form);
        }
        var input = new SongInput(form.Title, form.AlbumId!.Value, form.AudioAssetId!.Value,
            TimeSpan.FromSeconds(seconds), form.RequiredLevel, form.GenreIds, form.FeaturedArtistIds);
        using var response = await api.SendAsync(id == null ? HttpMethod.Post : HttpMethod.Put,
            id == null ? "" : $"/{id}", HttpContext.RequestAborted, input);
        if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", response.StatusCode == HttpStatusCode.BadRequest
                ? "Albüm, ses, tür ve sanatçı seçimlerini kontrol edin. Ana sanatçı konuk olamaz."
                : "Kayıt doğrulanamadı. Listeyi kontrol edin.");
            return await ShowForm(form);
        }
        TempData["Notice"] = id == null ? "Şarkı eklendi." : "Şarkı güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
    {
        using var response = await api.SendAsync(HttpMethod.Delete, $"/{id}", ct);
        if (response.StatusCode == HttpStatusCode.Conflict)
            return Failure("Bağlı kayıtları olan şarkı silinemez.");
        if (!response.IsSuccessStatusCode) return Failure("Şarkı silinemedi. Listeyi kontrol edin.");
        TempData["Notice"] = "Şarkı silindi.";
        return RedirectToAction(nameof(Index));
    }

    private IActionResult Failure(string message)
    {
        TempData["Error"] = message;
        return RedirectToAction(nameof(Index));
    }
}
