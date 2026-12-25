using BusinessLayer.Repositories.Common;
using DtoLayer.Catalog;
using DtoLayer.Common;
using EntityLayer.Entities.Catalog;

namespace BusinessLayer.Repositories.Catalog;

public interface IAlbumRepository : IGenericRepository<Album>
{
    Task<PageResult<AlbumSummary>> SearchAsync(string? q, PageRequest pagination, CancellationToken ct);
    Task<AlbumDetails?> DetailsAsync(int id, CancellationToken ct);
    Task<bool> ArtistExistsAsync(int id, CancellationToken ct);
    Task<List<ArtistChoice>> ArtistsAsync(CancellationToken ct);
    Task<bool> HasLinksAsync(int id, CancellationToken ct);
}
