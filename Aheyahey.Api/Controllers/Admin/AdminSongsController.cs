using BusinessLayer.Services.Catalog;
using DtoLayer.Catalog;
using DtoLayer.Common;
using DtoLayer.Subscription;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.Api.Controllers.Admin;

[ApiController, Authorize(Policy = "AdminOnly"), Route("api/admin/songs")]
public sealed class AdminSongsController(SongAdminService service) : ControllerBase
{
    [HttpGet]
    public Task<PageResult<SongDto>> List([FromQuery] PageRequest pagination, string? q, int? albumId,
        PlanLevel? plan, CancellationToken ct) => service.SearchAsync(pagination, q, albumId, plan, ct);

    [HttpGet("albums")]
    public Task<List<AlbumChoice>> Albums(CancellationToken ct) => service.AlbumsAsync(ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SongDetails>> Get(int id, CancellationToken ct) =>
        await service.DetailsAsync(id, ct) is { } song ? Ok(song) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Create(SongInput input, CancellationToken ct)
    {
        var id = await service.SaveAsync(null, input, ct);
        if (id is null or 0) return BadRequest();
        return CreatedAtAction(nameof(Get), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SongInput input, CancellationToken ct) =>
        await service.SaveAsync(id, input, ct) switch
        {
            null => NotFound(),
            0 => BadRequest(),
            _ => NoContent()
        };

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        await service.DeleteAsync(id, ct) switch
        {
            SongDeletion.Linked => Problem(statusCode: 409, title: "Bağlı kayıtları olan şarkı silinemez."),
            SongDeletion.Missing => NotFound(),
            _ => NoContent()
        };
}
