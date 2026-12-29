using System.ComponentModel.DataAnnotations;
using Aheyahey.Api.Authorization;
using BusinessLayer.Services.Catalog;
using BusinessLayer.Services.Media;
using DtoLayer.Catalog;
using DtoLayer.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aheyahey.Api.Controllers.Catalog;

[ApiController, AllowAnonymous, Route("api")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class DiscoveryController(DiscoveryService catalog, MediaService media,
    IAuthorizationService authorization) : ControllerBase
{
    [HttpGet("artists")]
    public Task<PageResult<ArtistCard>> Artists([FromQuery] PageRequest pagination,
        [FromQuery, MaxLength(150)] string? q, CancellationToken ct) =>
        catalog.ArtistsAsync(q, pagination, ct);

    [HttpGet("albums")]
    public Task<PageResult<AlbumCard>> Albums([FromQuery] PageRequest pagination,
        [FromQuery, MaxLength(150)] string? q, [FromQuery, Range(1, int.MaxValue)] int? artistId,
        CancellationToken ct) => catalog.AlbumsAsync(q, artistId, pagination, ct);

    [HttpGet("genres")]
    public Task<PageResult<GenreChoice>> Genres([FromQuery] PageRequest pagination,
        [FromQuery, MaxLength(150)] string? q, CancellationToken ct) =>
        catalog.GenresAsync(q, pagination, ct);

    [HttpGet("artists/{id:int:min(1)}")]
    public async Task<ActionResult<ArtistProfile>> Artist(int id, [FromQuery] PageRequest pagination, CancellationToken ct)
    {
        var artist = await catalog.ArtistAsync(id, pagination, ct);
        if (artist == null) return NotFound();
        await authorization.MarkPlayableAsync(User, artist.PopularSongs);
        return Ok(artist);
    }

    [HttpGet("albums/{id:int:min(1)}")]
    public async Task<ActionResult<AlbumProfile>> Album(int id, [FromQuery] PageRequest pagination, CancellationToken ct)
    {
        var album = await catalog.AlbumAsync(id, pagination, ct);
        if (album == null) return NotFound();
        await authorization.MarkPlayableAsync(User, album.Songs.Items);
        return Ok(album);
    }

    [HttpGet("artists/{id:int:min(1)}/photo")]
    public Task<IActionResult> Photo(int id, CancellationToken ct) => Artwork(id, true, ct);

    [HttpGet("albums/{id:int:min(1)}/cover")]
    public Task<IActionResult> Cover(int id, CancellationToken ct) => Artwork(id, false, ct);

    private async Task<IActionResult> Artwork(int id, bool artist, CancellationToken ct)
    {
        if (await catalog.ArtworkAsync(id, artist, ct) is not { } credit ||
            await media.PreviewAsync(credit.AssetId, ct) is not { } image ||
            !image.Mime.StartsWith("image/", StringComparison.Ordinal)) return NotFound();
        Response.Headers["Cross-Origin-Resource-Policy"] = "same-site";
        return PhysicalFile(image.Path, image.Mime);
    }
}
