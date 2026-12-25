using BusinessLayer.Services.Catalog;
using DtoLayer.Catalog;
using DtoLayer.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.Api.Controllers.Admin;

[ApiController, Authorize(Policy = "AdminOnly"), Route("api/admin/albums")]
public sealed class AlbumsController(IAlbumService service) : ControllerBase
{
    [HttpGet]
    public Task<PageResult<AlbumSummary>> List([FromQuery] PageRequest pagination, string? q, CancellationToken ct) =>
        service.SearchAsync(q, pagination, ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AlbumDetails>> Get(int id, CancellationToken ct) =>
        await service.GetAsync(id, ct) is { } album ? Ok(album) : NotFound();

    [HttpGet("artists")]
    public Task<List<ArtistChoice>> Artists(CancellationToken ct) => service.ArtistsAsync(ct);

    [HttpPost]
    public async Task<ActionResult<AlbumDetails>> Create(AlbumInput input, CancellationToken ct)
    {
        var album = await service.CreateAsync(input, ct);
        return CreatedAtAction(nameof(Get), new { album.Id }, album);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AlbumInput input, CancellationToken ct) =>
        await service.UpdateAsync(id, input, ct) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        await service.DeleteAsync(id, ct) switch
        {
            AlbumDeletion.Deleted => NoContent(),
            AlbumDeletion.Linked => Problem(statusCode: 409, title: "Bağlı kayıtları olan albüm silinemez."),
            _ => NotFound()
        };
}
