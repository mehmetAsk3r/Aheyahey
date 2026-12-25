using Aheyahey.AdminBO.Services.Catalog;
using DtoLayer.Media;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.AdminBO.Controllers;

public sealed class MediaController(MediaClient media) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var items = await media.ListAsync(ct);
        if (items == null) ViewData["Error"] = "Medya kütüphanesi alınamadı.";
        return View(items ?? []);
    }

    [HttpPost, RequestSizeLimit(MediaItem.MaxRequest)]
    public async Task<IActionResult> Upload(IFormFile? file, CancellationToken ct)
    {
        if (file is null || file.Length is <= 0 or > MediaItem.MaxAudio || Request.Form.Files.Count != 1)
            return BadRequest();
        using var response = await media.UploadAsync(file, ct);
        if (!response.IsSuccessStatusCode) return StatusCode((int)response.StatusCode);
        return Json(await response.Content.ReadFromJsonAsync<MediaItem>(ct));
    }
}
