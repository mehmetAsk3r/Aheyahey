using BusinessLayer.Repositories.Catalog;
using DtoLayer.Catalog;
using DtoLayer.Common;

namespace BusinessLayer.Services.Catalog;

public sealed class DiscoveryService(IDiscoveryRepository repository, ISongService songs)
{
    public Task<PageResult<ArtistCard>> ArtistsAsync(string? q, PageRequest page, CancellationToken ct) =>
        repository.ArtistsAsync(q?.Trim(), page, ct);

    public Task<PageResult<AlbumCard>> AlbumsAsync(string? q, int? artistId, PageRequest page, CancellationToken ct) =>
        repository.AlbumsAsync(q?.Trim(), artistId, page, ct);

    public Task<PageResult<GenreChoice>> GenresAsync(string? q, PageRequest page, CancellationToken ct) =>
        repository.GenresAsync(q?.Trim(), page, ct);

    public Task<ArtworkCredit?> ArtworkAsync(int id, bool artist, CancellationToken ct) =>
        repository.ArtworkAsync(id, artist, ct);

    public async Task<ArtistProfile?> ArtistAsync(int id, PageRequest page, CancellationToken ct)
    {
        if (await repository.ArtistAsync(id, ct) is not { } artist) return null;
        var albums = await repository.AlbumsAsync(null, id, page, ct);
        var popular = await songs.ListAsync(new PageRequest { PageSize = 10 },
            new SongFilter { ArtistId = id, Sort = SongSort.Popular }, ct);
        return new(id, artist.Name, artist.Bio, await ArtworkAsync(id, true, ct), albums, popular.Items);
    }

    public async Task<AlbumProfile?> AlbumAsync(int id, PageRequest page, CancellationToken ct)
    {
        if (await repository.AlbumAsync(id, ct) is not { } result) return null;
        var tracks = await songs.ListAsync(page, new SongFilter { AlbumId = id }, ct);
        return new(result.Album, await ArtworkAsync(id, false, ct),
            TimeSpan.FromMilliseconds(result.Milliseconds), tracks);
    }
}
