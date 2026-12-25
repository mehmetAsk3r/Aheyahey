using System.Net;
using Aheyahey.AdminBO.Models.Catalog;
using Aheyahey.AdminBO.Services.Catalog;
using DtoLayer.Catalog;
using DtoLayer.Common;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

public sealed class GenresController(GenreClient api) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? q, int page = 1, CancellationToken ct = default)
    {
        if (!ModelState.IsValid || page < 1 || page > int.MaxValue / 100 || q?.Length > 100) return BadRequest();
        using var response = await api.SendAsync(HttpMethod.Get, $"?page={page}&q={Uri.EscapeDataString(q ?? "")}", ct);
        ViewData["Query"] = q;
        if (!response.IsSuccessStatusCode)
        {
            Response.StatusCode = (int)response.StatusCode;
            ViewData["Error"] = "Türler yüklenemedi. Lütfen tekrar deneyin.";
            return View(new PageResult<GenreSummary>([], 0, 1, 25));
        }
        var result = await response.Content.ReadFromJsonAsync<PageResult<GenreSummary>>(ct);
        if (page > 1 && result!.Items.Count == 0) return RedirectToAction(nameof(Index), new { q });
        return View(result);
    }

    [HttpGet]
    public IActionResult Create() => View("Form", new GenreForm());

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        using var response = await api.SendAsync(HttpMethod.Get, $"/{id}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
        if (!response.IsSuccessStatusCode) return Failure("Tür bilgileri alınamadı.");
        var genre = (await response.Content.ReadFromJsonAsync<GenreSummary>(ct))!;

        return View("Form", new GenreForm
        {
            Id = genre.Id, Name = genre.Name
        });
    }

    [HttpPost]
    public Task<IActionResult> Create(GenreForm form, CancellationToken ct) => Save(null, form, ct);

    [HttpPost]
    public Task<IActionResult> Edit([FromRoute] int id, GenreForm form, CancellationToken ct) =>
        id > 0 && id == form.Id ? Save(id, form, ct) : Task.FromResult<IActionResult>(BadRequest());

    private async Task<IActionResult> Save(int? id, GenreForm form, CancellationToken ct)
    {
        form.Id = id;
        if (!ModelState.IsValid) return View("Form", form);
        using var response = await api.SendAsync(id == null ? HttpMethod.Post : HttpMethod.Put,
            id == null ? "" : $"/{id}", ct, new(form.Name));
        if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
        if (!response.IsSuccessStatusCode)
        {
            if (response.StatusCode == HttpStatusCode.Conflict)
                ModelState.AddModelError(nameof(form.Name), "Bu adla bir tür zaten var.");
            else ModelState.AddModelError("", response.StatusCode == HttpStatusCode.BadRequest
                ? "Tür adı 1–100 karakter olmalıdır."
                : "Kayıt doğrulanamadı. Tekrar denemeden önce listeyi kontrol edin.");
            return View("Form", form);
        }
        TempData["Notice"] = id == null ? "Tür eklendi." : "Tür güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
    {
        using var response = await api.SendAsync(HttpMethod.Delete, $"/{id}", ct);
        if (response.StatusCode == HttpStatusCode.Conflict)
            return Failure("Bağlı kayıtları olan tür silinemez.");
        if (!response.IsSuccessStatusCode) return Failure("Tür silinemedi. Listeyi kontrol edin.");
        TempData["Notice"] = "Tür silindi.";
        return RedirectToAction(nameof(Index));
    }

    private IActionResult Failure(string message)
    {
        TempData["Error"] = message;
        return RedirectToAction(nameof(Index));
    }
}
