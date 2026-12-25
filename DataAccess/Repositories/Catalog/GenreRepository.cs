using BusinessLayer.Repositories.Catalog;
using DataAccess.Context;
using DataAccess.Repositories.Common;
using DtoLayer.Catalog;
using DtoLayer.Common;
using EntityLayer.Entities.Catalog;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Catalog;

internal sealed class GenreRepository(AheyaheyContext context) : GenericRepository<Genre>(context), IGenreRepository
{
    public async Task<PageResult<GenreSummary>> SearchAsync(string? q, PageRequest pagination, CancellationToken ct)
    {
        var genres = Query;
        if (!string.IsNullOrWhiteSpace(q))
            genres = genres.Where(a => a.Name.Contains(q));

        var total = await genres.CountAsync(ct);
        var items = await genres.OrderBy(a => a.Name).ThenBy(a => a.Id)
            .Skip((pagination.Page - 1) * pagination.PageSize).Take(pagination.PageSize)
            .Select(a => new GenreSummary(a.Id, a.Name, a.SongGenres.Count))
            .ToListAsync(ct);
        return new(items, total, pagination.Page, pagination.PageSize);
    }

    public Task<GenreSummary?> DetailsAsync(int id, CancellationToken ct) =>
        Query.Where(g => g.Id == id)
            .Select(g => new GenreSummary(g.Id, g.Name, g.SongGenres.Count))
            .SingleOrDefaultAsync(ct);

    public Task<List<GenreChoice>> ChoicesAsync(CancellationToken ct) =>
        Query.OrderBy(g => g.Name).Select(g => new GenreChoice(g.Id, g.Name)).ToListAsync(ct);

    public Task<bool> HasLinksAsync(int id, CancellationToken ct) =>
        Query.AnyAsync(g => g.Id == id && g.SongGenres.Any(), ct);
}
