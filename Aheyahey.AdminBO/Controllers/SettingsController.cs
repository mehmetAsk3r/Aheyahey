using System.Net;
using Aheyahey.AdminBO.Services.Catalog;
using DtoLayer.Management;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class SettingsController(SettingsClient api) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(await api.GetAsync<PanelSettings>("", ct));

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Save([FromForm] UpdateSettings input, CancellationToken ct)
    {
        if (!ModelState.IsValid || !input.IsValid()) return BadRequest();
        using var response = await api.SendAsync(HttpMethod.Put, "", ct, input);
        if (response.IsSuccessStatusCode) TempData["Notice"] = "Panel ayarları kaydedildi.";
        else TempData["Error"] = response.StatusCode == HttpStatusCode.Conflict
            ? "Ayarlar başka bir oturumda değişti. Güncel değerleri kontrol edip tekrar deneyin."
            : "Ayarlar kaydedilemedi. Lütfen tekrar deneyin.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Audit(CancellationToken ct, int page = 1, bool? success = null)
    {
        if (!ModelState.IsValid || page is < 1 or > int.MaxValue / 50) return BadRequest();
        var result = await api.GetAsync<AuditPage>($"/history?page={page}&success={success}", ct);
        if (result != null && page > 1 && result.Items.Count == 0) return RedirectToAction(nameof(Audit), new { success });
        return View(result);
    }
}
