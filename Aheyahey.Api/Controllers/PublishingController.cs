using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using BusinessLayer.Services.Communication;
using BusinessLayer.Services.Management;
using BusinessLayer.Services.Media;
using DtoLayer.Communication;
using DtoLayer.Management;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.Api.Controllers;

[ApiController, Route("api"), Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class PublishingController(PublishingService service, IAnnouncementService notices,
    IBannerService banners, MediaService media) : ControllerBase
{
    private int Recipient => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    [HttpGet("announcements"), AllowAnonymous]
    public Task<IReadOnlyList<AnnouncementDto>> Notices(CancellationToken ct) => notices.ListAsync(ct);

    [HttpGet("banners"), AllowAnonymous]
    public Task<IReadOnlyList<BannerDto>> Banners(CancellationToken ct) => banners.ListAsync(ct);

    [HttpGet("banners/{id:int:min(1)}/image"), AllowAnonymous]
    public async Task<IActionResult> Image(int id, CancellationToken ct)
    {
        if (await service.ImageAsync(id, ct) is not { } asset ||
            await media.PreviewAsync(asset, ct) is not { } file ||
            !file.Mime.StartsWith("image/", StringComparison.Ordinal)) return NotFound();
        Response.Headers["Cross-Origin-Resource-Policy"] = "same-site";
        return PhysicalFile(file.Path, file.Mime);
    }

    [HttpGet("notifications")]
    public async Task<IActionResult> Inbox(CancellationToken ct, [Range(1, 10000000)] int page = 1)
    {
        if (Recipient <= 0) return Forbid();
        return Ok(await service.InboxAsync(Recipient, page, ct));
    }

    [HttpPut("notifications/{id:long:min(1)}/read")]
    public async Task<IActionResult> Read(long id, CancellationToken ct)
    {
        if (Recipient <= 0) return Forbid();
        return await service.ReadAsync(Recipient, id, ct) ? NoContent() : NotFound();
    }
}
