using BusinessLayer.Repositories.Common;
using DtoLayer.Catalog;
using DtoLayer.Common;
using EntityLayer.Entities.Catalog;

namespace BusinessLayer.Repositories.Catalog;

public interface IGenreRepository : IGenericRepository<Genre>
{
    Task<PageResult<GenreSummary>> SearchAsync(string? q, PageRequest pagination, CancellationToken ct);
    Task<GenreSummary?> DetailsAsync(int id, CancellationToken ct);
    Task<List<GenreChoice>> ChoicesAsync(CancellationToken ct);
    Task<bool> HasLinksAsync(int id, CancellationToken ct);
}
