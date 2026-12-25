using BusinessLayer.Services.Catalog;
using DtoLayer.Catalog;
using DtoLayer.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.Api.Controllers.Admin;

[ApiController, Authorize(Policy = "AdminOnly"), Route("api/admin/artists")]
public sealed class ArtistsController(IArtistService service) : ControllerBase
{
    [HttpGet]
    public Task<PageResult<ArtistSummary>> List([FromQuery] PageRequest pagination, string? q, CancellationToken ct) =>
        service.SearchAsync(q, pagination, ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ArtistDetails>> Get(int id, CancellationToken ct) =>
        await service.GetAsync(id, ct) is { } artist ? Ok(artist) : NotFound();

    [HttpPost]
    public async Task<ActionResult<ArtistDetails>> Create(ArtistInput input, CancellationToken ct)
    {
        var artist = await service.CreateAsync(input, ct);
        return CreatedAtAction(nameof(Get), new { artist.Id }, artist);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ArtistInput input, CancellationToken ct) =>
        await service.UpdateAsync(id, input, ct) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        await service.DeleteAsync(id, ct) switch
        {
            ArtistDeletion.Deleted => NoContent(),
            ArtistDeletion.Linked => Problem(statusCode: 409, title: "Bağlı kayıtları olan sanatçı silinemez."),
            _ => NotFound()
        };
}
