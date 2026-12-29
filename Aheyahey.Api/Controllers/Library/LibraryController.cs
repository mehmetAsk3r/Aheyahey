using System.Security.Claims;
using BusinessLayer.Services.Library;
using DtoLayer.Common;
using DtoLayer.Library;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.Api.Controllers.Library;

[ApiController, Authorize(Policy = "CanListenFree")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("api/library")]
public sealed class LibraryController(ILibraryService library) : ControllerBase
{
    // JWT validation requires a numeric NameIdentifier and an active session.
    private int Owner => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("favorites")]
    public Task<PageResult<LibraryTrack>> Favorites([FromQuery] PageRequest pagination, CancellationToken ct) =>
        library.FavoritesAsync(Owner, pagination, ct);

    [HttpPut("favorites/{songId:int:min(1)}")]
    public async Task<IActionResult> Favorite(int songId, CancellationToken ct) =>
        await library.AddFavoriteAsync(Owner, songId, ct) ? NoContent() : NotFound();

    [HttpDelete("favorites/{songId:int:min(1)}")]
    public async Task<IActionResult> Unfavorite(int songId, CancellationToken ct)
    {
        await library.RemoveFavoriteAsync(Owner, songId, ct);
        return NoContent();
    }

    [HttpGet("history")]
    public Task<PageResult<LibraryTrack>> History([FromQuery] PageRequest pagination, CancellationToken ct) =>
        library.HistoryAsync(Owner, pagination, ct);

    [HttpDelete("history")]
    public async Task<IActionResult> ClearHistory([FromQuery] bool confirm, CancellationToken ct)
    {
        if (!confirm) return BadRequest();
        await library.ClearHistoryAsync(Owner, ct);
        return NoContent();
    }
}
