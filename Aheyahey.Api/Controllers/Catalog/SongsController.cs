using BusinessLayer.Services.Catalog;
using DtoLayer.Catalog;
using Aheyahey.Api.Authorization;
using DtoLayer.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.Api.Controllers.Catalog;

[ApiController]
[Route("api/songs")]
public sealed class SongsController(ISongService songs, IAuthorizationService authorization) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<SongDto>>> List(
        [FromQuery] PageRequest pagination, CancellationToken cancellationToken)
    {
        var result = await songs.ListAsync(pagination, cancellationToken);
        Response.Headers["X-Total-Count"] = result.TotalCount.ToString();
        Response.Headers["X-Total-Pages"] = result.TotalPages.ToString();
        Response.Headers["X-Page"] = result.Page.ToString();
        Response.Headers["X-Page-Size"] = result.PageSize.ToString();
        return Ok(result.Items);
    }

    [HttpGet("{id:int:min(1)}")]
    [Authorize]
    public async Task<ActionResult<SongDto>> Detail(int id, CancellationToken cancellationToken)
    {
        var song = await songs.GetByIdAsync(id, cancellationToken);
        if (song is null)
            return NotFound();

        var access = await authorization.AuthorizeAsync(User, song, ListenRequirement.TrackPolicy);
        return access.Succeeded ? Ok(song) : Forbid();
    }
}