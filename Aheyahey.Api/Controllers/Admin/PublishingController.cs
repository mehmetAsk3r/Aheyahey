using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using BusinessLayer.Services.Communication;
using DtoLayer.Communication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.Api.Controllers.Admin;

[ApiController, Authorize(Policy = "AdminOnly"), Route("api/admin/publishing")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class PublishingController(PublishingService service) : ControllerBase
{
    private int Actor => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    [HttpGet]
    public Task<PublishingPage> List(CancellationToken ct, [Range(1, 10000000)] int page = 1) => service.PageAsync(page, ct);

    [HttpPost("announcements"), HttpPut("announcements/{id:int:min(1)}")]
    public async Task<IActionResult> Notice(NoticeInput input, CancellationToken ct, [FromRoute] int id = 0)
    {
        if (Actor <= 0) return Forbid();
        return Result(await service.NoticeAsync(id, input, Actor, ct), id);
    }

    [HttpPost("banners"), HttpPut("banners/{id:int:min(1)}")]
    public async Task<IActionResult> Banner(BannerInput input, CancellationToken ct, [FromRoute] int id = 0)
    {
        if (Actor <= 0) return Forbid();
        return Result(await service.BannerAsync(id, input, Actor, ct), id);
    }

    [HttpPost("notifications")]
    public async Task<IActionResult> Send(MessageInput input, CancellationToken ct)
    {
        if (Actor <= 0) return Forbid();
        return Result(await service.SendAsync(input, Actor, ct), 0);
    }

    private IActionResult Result(long? saved, int id) => saved switch
    {
        null => NotFound(),
        0 => BadRequest(),
        _ => id == 0 ? StatusCode(201, new { id = saved }) : NoContent()
    };
}
