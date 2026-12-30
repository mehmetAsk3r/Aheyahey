using System.Net;
using Aheyahey.AdminBO.Services.Catalog;
using DtoLayer.Common;
using DtoLayer.Communication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

[Authorize(Roles = "Admin,SuperAdmin"), AutoValidateAntiforgeryToken]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ContactsController(ContactClient api) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct, bool? handled = null, int page = 1)
    {
        if (!ModelState.IsValid || page is < 1 or > 10000000) return BadRequest();
        ViewData["Handled"] = handled;
        using var response = await api.SendAsync(HttpMethod.Get, $"?handled={handled}&page={page}", ct);
        var result = response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<PageResult<ContactSummary>>(ct) : null;
        if (result != null && page > 1 && result.Items.Count == 0)
            return RedirectToAction(nameof(Index), new { handled });
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Detail([FromRoute] long id, CancellationToken ct)
    {
        if (id <= 0) return NotFound();
        using var response = await api.SendAsync(HttpMethod.Get, $"/{id}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
        return View(response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<ContactDetail>(ct) : null);
    }

    [HttpPost]
    public async Task<IActionResult> Handle([FromRoute] long id, CancellationToken ct)
    {
        if (id <= 0) return NotFound();
        using var response = await api.SendAsync(HttpMethod.Put, $"/{id}/handle", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return NotFound();
        TempData["Notice"] = response.StatusCode switch
        {
            HttpStatusCode.NoContent => "Mesajı işleme aldınız.",
            HttpStatusCode.Conflict => "Bu mesaj daha önce işleme alındı. Mevcut kayıt korundu.",
            _ => "İşlem doğrulanamadı. Mesajın güncel durumunu kontrol edin."
        };
        return RedirectToAction(nameof(Detail), new { id });
    }
}
