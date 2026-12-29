using DtoLayer.Catalog;
using DtoLayer.Common;

namespace BusinessLayer.Repositories.Catalog;

public interface IDiscoveryRepository
{
    Task<PageResult<ArtistCard>> ArtistsAsync(string? q, PageRequest page, CancellationToken ct);
    Task<PageResult<AlbumCard>> AlbumsAsync(string? q, int? artistId, PageRequest page, CancellationToken ct);
    Task<PageResult<GenreChoice>> GenresAsync(string? q, PageRequest page, CancellationToken ct);
    Task<ArtworkCredit?> ArtworkAsync(int id, bool artist, CancellationToken ct);
    Task<(string Name, string? Bio)?> ArtistAsync(int id, CancellationToken ct);
    Task<(AlbumCard Album, long Milliseconds)?> AlbumAsync(int id, CancellationToken ct);
}
