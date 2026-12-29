using System.Security.Claims;
using BusinessLayer.Services.Library;
using DtoLayer.Common;
using DtoLayer.Library;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.Api.Controllers.Library;

[ApiController, Authorize(Policy = "CanListenFree")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("api/library/playlists")]
public sealed class PlaylistsController(IPlaylistService playlists) : ControllerBase
{
    private int Owner => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public Task<PageResult<PlaylistDto>> List([FromQuery] PageRequest pagination, CancellationToken ct) =>
        playlists.ListAsync(Owner, pagination, ct);

    [HttpGet("{id:int:min(1)}")]
    public async Task<ActionResult<PlaylistDetails>> Detail(int id, [FromQuery] PageRequest pagination, CancellationToken ct) =>
        await playlists.GetAsync(Owner, id, pagination, ct) is { } result ? Ok(result) : NotFound();

    [HttpPost]
    public async Task<ActionResult<PlaylistDto>> Create(PlaylistInput input, CancellationToken ct)
    {
        var list = await playlists.CreateAsync(Owner, input.Name, ct);
        return CreatedAtAction(nameof(Detail), new { id = list.Id }, list);
    }

    [HttpPut("{id:int:min(1)}")]
    public async Task<IActionResult> Rename(int id, PlaylistInput input, CancellationToken ct) =>
        await playlists.RenameAsync(Owner, id, input.Name, ct) ? NoContent() : NotFound();

    [HttpDelete("{id:int:min(1)}")]
    public async Task<IActionResult> Delete(int id, [FromQuery] bool confirm, CancellationToken ct)
    {
        if (!confirm) return BadRequest();
        return await playlists.DeleteAsync(Owner, id, ct) ? NoContent() : NotFound();
    }

    [HttpPut("{id:int:min(1)}/songs/{songId:int:min(1)}")]
    public async Task<IActionResult> Add(int id, int songId, CancellationToken ct) =>
        await playlists.AddAsync(Owner, id, songId, ct) ? NoContent() : NotFound();

    [HttpDelete("{id:int:min(1)}/songs/{songId:int:min(1)}")]
    public async Task<IActionResult> Remove(int id, int songId, CancellationToken ct) =>
        await playlists.RemoveAsync(Owner, id, songId, ct) ? NoContent() : NotFound();

    [HttpPut("{id:int:min(1)}/order"), RequestSizeLimit(131072)]
    public async Task<IActionResult> Reorder(int id, PlaylistOrder input, CancellationToken ct) =>
        await playlists.ReorderAsync(Owner, id, input.SongIds, ct) switch
        {
            true => NoContent(),
            false => Conflict(new { message = "Liste değişti veya sıralama geçersiz. Listeyi yenileyin." }),
            null => NotFound()
        };
}
