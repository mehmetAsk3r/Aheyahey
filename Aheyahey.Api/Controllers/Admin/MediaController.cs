using System.Security.Claims;
using BusinessLayer.Services.Media;
using DtoLayer.Media;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.Api.Controllers.Admin;

[ApiController, Authorize(Policy = "AdminOnly"), Route("api/admin/media")]
public sealed class MediaController(MediaService media) : ControllerBase
{
    [HttpGet]
    public Task<List<MediaItem>> List(CancellationToken ct) => media.ListAsync(ct);

    [HttpGet("{id:int:min(1)}/preview")]
    public async Task<IActionResult> Preview(int id, CancellationToken ct)
    {
        Response.Headers.CacheControl = "private, no-store";
        Response.Headers.XContentTypeOptions = "nosniff";
        if (await media.PreviewAsync(id, ct) is not { } file) return NotFound();
        return PhysicalFile(file.Path, file.Mime, enableRangeProcessing: true);
    }

    [HttpGet("options")]
    public Task<List<MediaOption>> Options([FromQuery] bool audio, CancellationToken ct) =>
        media.OptionsAsync(audio, ct);

    [HttpPost, Consumes("multipart/form-data"), RequestSizeLimit(MediaItem.MaxRequest)]
    public async Task<ActionResult<MediaItem>> Upload(IFormFile file, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Forbid();
        if (Request.Form.Files.Count != 1) return BadRequest();
        try
        {
            await using var stream = file.OpenReadStream();
            var item = await media.UploadAsync(stream, file.Length, file.FileName, userId, ct);
            return StatusCode(201, item);
        }
        catch (InvalidDataException ex) { return Problem(statusCode: 400, title: ex.Message); }
        catch (System.ComponentModel.Win32Exception) { return Problem(statusCode: 503, title: "Medya doğrulayıcı çalıştırılamadı."); }
    }
}
