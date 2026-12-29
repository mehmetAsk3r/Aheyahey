using BusinessLayer.Repositories.Catalog;
using DataAccess.Context;
using DataAccess.Repositories.Common;
using DtoLayer.Catalog;
using DtoLayer.Common;
using EntityLayer.Entities.Catalog;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Catalog;

internal sealed class AlbumRepository(AheyaheyContext context) : GenericRepository<Album>(context), IAlbumRepository
{
    public async Task<PageResult<AlbumSummary>> SearchAsync(string? q, PageRequest pagination, CancellationToken ct)
    {
        var albums = Query;
        if (!string.IsNullOrWhiteSpace(q))
            albums = albums.Where(a => a.Title.Contains(q) || a.Artist.Name.Contains(q));

        var total = await albums.CountAsync(ct);
        var items = await albums.OrderBy(a => a.Title).ThenBy(a => a.Id)
            .Skip((pagination.Page - 1) * pagination.PageSize).Take(pagination.PageSize)
            .Select(a => new AlbumSummary(a.Id, a.Title, a.Artist.Name, a.ReleaseYear, a.Songs.Count, a.CoverAssetId))
            .ToListAsync(ct);
        return new(items, total, pagination.Page, pagination.PageSize);
    }

    public Task<AlbumDetails?> DetailsAsync(int id, CancellationToken ct) =>
        Query.Where(a => a.Id == id)
            .Select(a => new AlbumDetails(a.Id, a.Title, a.ArtistId, a.ReleaseYear, a.CoverImageUrl, a.CoverAssetId,
                a.Songs.OrderBy(s => s.Title).Select(s => s.Title).ToList()))
            .SingleOrDefaultAsync(ct);

    public Task<bool> HasLinksAsync(int id, CancellationToken ct) =>
        Query.AnyAsync(a => a.Id == id && a.Songs.Any(), ct);

    private IQueryable<Artist> Artists { get; } = context.Set<Artist>().AsNoTracking();

    public Task<bool> ArtistExistsAsync(int id, CancellationToken ct) =>
        Artists.AnyAsync(a => a.Id == id, ct);

    public Task<List<ArtistChoice>> ArtistsAsync(CancellationToken ct) =>
        Artists.OrderBy(a => a.Name).ThenBy(a => a.Id).Select(a => new ArtistChoice(a.Id, a.Name)).ToListAsync(ct);
}
