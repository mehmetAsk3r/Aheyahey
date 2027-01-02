using BusinessLayer.Services.Catalog;
using BusinessLayer.Services.Media;
using Aheyahey.Api.Security;
using DtoLayer.Catalog;
using Aheyahey.Api.Authorization;
using DtoLayer.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.Api.Controllers.Catalog;

[ApiController]
[Route("api/songs")]
public sealed class SongsController(ISongService songs, IAuthorizationService authorization,
    MediaService media, PlaybackSessions sessions) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<ActionResult<IReadOnlyList<SongDto>>> List(
        [FromQuery] PageRequest pagination, [FromQuery] SongFilter filter, CancellationToken cancellationToken)
    {
        var result = await songs.ListAsync(pagination, filter, cancellationToken);
        await authorization.MarkPlayableAsync(User, result.Items);
        Response.Headers["X-Listener-Authenticated"] = User.Identity?.IsAuthenticated == true ? "1" : "0";
        Response.Headers["X-Total-Count"] = result.TotalCount.ToString();
        Response.Headers["X-Total-Pages"] = result.TotalPages.ToString();
        Response.Headers["X-Page"] = result.Page.ToString();
        Response.Headers["X-Page-Size"] = result.PageSize.ToString();
        return Ok(result.Items);
    }

    [HttpPost("{id:int:min(1)}/playback"), Authorize]
    public Task<IActionResult> Begin(int id, CancellationToken ct) =>
        PlaybackAsync(id, null, Operation.Begin, ct);

    [HttpGet("{id:int:min(1)}/stream"), Authorize]
    public Task<IActionResult> Audio(int id, [FromQuery] Guid? playbackId, CancellationToken ct) =>
        PlaybackAsync(id, playbackId, Operation.Stream, ct);

    [HttpPost("{id:int:min(1)}/play/{playbackId:guid}"), Authorize]
    public Task<IActionResult> Play(int id, Guid playbackId, CancellationToken ct) =>
        PlaybackAsync(id, playbackId, Operation.Count, ct);

    private enum Operation { Begin, Stream, Count }

    private async Task<IActionResult> PlaybackAsync(int id, Guid? playbackId, Operation operation, CancellationToken ct)
    {
        Response.Headers.CacheControl = "private, no-store";
        Response.Headers.XContentTypeOptions = "nosniff";
        Response.Headers["Cross-Origin-Resource-Policy"] = "same-origin";
        if (!TokenService.TryGetSession(User, out var user, out var session)) return Unauthorized();
        var song = await songs.GetByIdAsync(id, ct);
        if (song is null) return NotFound();
        if (!(await authorization.AuthorizeAsync(User, song, ListenRequirement.TrackPolicy)).Succeeded)
            return Forbid();

        if (await songs.AudioIdAsync(song, ct) is not int asset ||
            await media.PreviewAsync(asset, ct) is not { } file ||
            !file.Mime.StartsWith("audio/", StringComparison.Ordinal)) return NotFound();

        if (operation == Operation.Begin)
            return Ok(new { playbackId = sessions.Begin(user, session, id, asset) });

        var receipt = sessions.Find(user, session, id, asset, playbackId.GetValueOrDefault());
        if (playbackId.HasValue && receipt is null) return NotFound();
        if (operation == Operation.Stream)
        {
            if (receipt != null)
            {
                Response.OnStarting(() =>
                {
                    if (Response.StatusCode is 200 or 206 && Response.ContentLength > 0 && !ct.IsCancellationRequested)
                        receipt.Started = true;
                    return Task.CompletedTask;
                });
            }
            return PhysicalFile(file.Path, file.Mime, enableRangeProcessing: true);
        }

        if (receipt is null || !receipt.Started) return Conflict();
        await receipt.Gate.WaitAsync(ct);
        try
        {
            if (receipt.Counted) return NoContent();
            if (!await songs.RecordPlayAsync(song, asset, user, ct)) return NotFound();
            receipt.Counted = true;
            return NoContent();
        }
        finally { receipt.Gate.Release(); }
    }

    [HttpGet("access"), Authorize]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<ActionResult<SongAccessDto>> Access([FromQuery] int? songId, CancellationToken ct)
    {
        var levels = Enum.GetValues<DtoLayer.Subscription.PlanLevel>()
            .Where(level => User.IsInRole(level.ToString())).ToArray();
        DtoLayer.Subscription.PlanLevel? current = levels.Length == 1 ? levels[0] : null;
        if (songId is null) return Ok(new SongAccessDto(current, null, null, false));
        if (songId <= 0) return BadRequest();
        var song = await songs.GetByIdAsync(songId.Value, ct);
        if (song is null) return NotFound();
        var access = await authorization.AuthorizeAsync(User, song, ListenRequirement.TrackPolicy);
        return Ok(new SongAccessDto(current, song.Title, song.RequiredLevel, access.Succeeded));
    }

    [HttpGet("{id:int:min(1)}")]
    [Authorize]
    public async Task<ActionResult<SongDto>> Detail(int id, CancellationToken cancellationToken)
    {
        var song = await songs.GetByIdAsync(id, cancellationToken);
        if (song is null)
            return NotFound();

        var access = await authorization.AuthorizeAsync(User, song, ListenRequirement.TrackPolicy);
        if (!access.Succeeded) return Forbid();
        song.CanPlay = true;
        return Ok(song);
    }
}