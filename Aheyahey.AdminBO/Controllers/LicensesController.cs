using System.Net;
using Aheyahey.AdminBO.Services.Catalog;
using DtoLayer.Licensing;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

public sealed class LicensesController(LicenseClient api) : Controller
{
    [HttpGet]
    public Task<IActionResult> Edit(int id, CancellationToken ct) => Form(id, null, ct);

    private async Task<IActionResult> Form(int id, LicenseInput? input, CancellationToken ct)
    {
        using var response = await api.SendAsync(HttpMethod.Get, $"/{id}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
        if (!response.IsSuccessStatusCode) return StatusCode(503);
        var info = (await response.Content.ReadFromJsonAsync<LicenseInfo>(ct))!;
        ViewData["Info"] = info;
        return View("Edit", input ?? new LicenseInput
        {
            WorkTitle = info.WorkTitle ?? "", Creator = info.Creator ?? "", LicenseName = info.LicenseName ?? "",
            SourceUrl = info.SourceUrl ?? "", LicenseUrl = info.LicenseUrl ?? "", Version = info.Version
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit([FromRoute] int id, LicenseInput input, CancellationToken ct)
    {
        if (!ModelState.IsValid) return await Form(id, input, ct);
        using var response = await api.SendAsync(HttpMethod.Put, $"/{id}", ct, input);
        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            ModelState.AddModelError("", "Alanları kontrol edin. Bağlantılar geçerli HTTPS adresleri olmalıdır.");
            return await Form(id, input, ct);
        }
        return Finish(id, response, "Lisans kaydedildi. Yayın onayı bekleniyor.");
    }

    [HttpPost]
    public async Task<IActionResult> Review([FromRoute] int id, ReviewInput input, CancellationToken ct)
    {
        if (!ModelState.IsValid) return BadRequest();
        using var response = await api.SendAsync(HttpMethod.Post, $"/{id}/review", ct, content: JsonContent.Create(input));
        return Finish(id, response, input.Decision == "approve" ? "Yayın onaylandı." :
            input.Decision == "withdraw" ? "Yayın onayı geri çekildi." : "Lisans reddedildi.");
    }

    private IActionResult Finish(int id, HttpResponseMessage response, string success)
    {
        TempData[response.IsSuccessStatusCode ? "Notice" : "Error"] = response.IsSuccessStatusCode ? success :
            response.StatusCode == HttpStatusCode.Conflict ? "Kayıt değişti. Güncel bilgileri inceleyin." :
            "İşlem tamamlanamadı. Onay kutusunu veya gerekçeyi kontrol edin.";
        return RedirectToAction(nameof(Edit), new { id });
    }
}
