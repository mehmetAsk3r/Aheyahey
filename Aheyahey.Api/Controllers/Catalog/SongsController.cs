using BusinessLayer.Services.Catalog;
using DtoLayer.Catalog;
using EntityLayer.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.Api.Controllers.Catalog;

[ApiController]
[Route("api/songs")]
public sealed class SongsController(ISongService songs) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<SongDto>>> List(CancellationToken cancellationToken) =>
        Ok(await songs.ListAsync(cancellationToken));

    [HttpGet("{id:int:min(1)}")]
    [Authorize]
    public async Task<ActionResult<SongDto>> Detail(int id, CancellationToken cancellationToken)
    {
        var levels = Enum.GetValues<SubscriptionLevel>()
            .Where(level => User.IsInRole(level.ToString())).ToArray();
        if (levels.Length != 1)
            return Forbid();

        var song = await songs.GetByIdAsync(id, cancellationToken);
        if (song is null)
            return NotFound();

        if (!Enum.IsDefined(typeof(SubscriptionLevel), song.RequiredLevel)
            || (int)levels[0] < song.RequiredLevel)
            return Forbid();

        return Ok(song);
    }
}
