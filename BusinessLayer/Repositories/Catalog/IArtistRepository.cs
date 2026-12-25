using BusinessLayer.Repositories.Common;
using DtoLayer.Catalog;
using DtoLayer.Common;
using EntityLayer.Entities.Catalog;

namespace BusinessLayer.Repositories.Catalog;

public interface IArtistRepository : IGenericRepository<Artist>
{
    Task<PageResult<ArtistSummary>> SearchAsync(string? q, PageRequest pagination, CancellationToken ct);
    Task<ArtistDetails?> DetailsAsync(int id, CancellationToken ct);
    Task<bool> HasLinksAsync(int id, CancellationToken ct);
}
