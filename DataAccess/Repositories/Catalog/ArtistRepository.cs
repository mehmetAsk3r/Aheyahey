using BusinessLayer.Repositories.Catalog;
using DataAccess.Context;
using DataAccess.Repositories.Common;
using DtoLayer.Catalog;
using DtoLayer.Common;
using EntityLayer.Entities.Catalog;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Catalog;

internal sealed class ArtistRepository(AheyaheyContext context) : GenericRepository<Artist>(context), IArtistRepository
{
    public async Task<PageResult<ArtistSummary>> SearchAsync(string? q, PageRequest pagination, CancellationToken ct)
    {
        var artists = Query;
        if (!string.IsNullOrWhiteSpace(q))
            artists = artists.Where(a => a.Name.Contains(q));

        var total = await artists.CountAsync(ct);
        var items = await artists.OrderBy(a => a.Name).ThenBy(a => a.Id)
            .Skip((pagination.Page - 1) * pagination.PageSize).Take(pagination.PageSize)
            .Select(a => new ArtistSummary(a.Id, a.Name, a.Albums.Count,
                a.Albums.SelectMany(b => b.Songs).Count() +
                a.SongArtists.Count(link => link.Song.Album.ArtistId != a.Id), a.ArtistFollowers.Count, a.ImageAssetId))
            .ToListAsync(ct);
        return new(items, total, pagination.Page, pagination.PageSize);
    }

    public Task<ArtistDetails?> DetailsAsync(int id, CancellationToken ct) =>
        Query.Where(a => a.Id == id)
            .Select(a => new ArtistDetails(a.Id, a.Name, a.Bio, a.ImageUrl, a.ImageAssetId,
                a.Albums.OrderByDescending(b => b.ReleaseYear).ThenBy(b => b.Title)
                    .Select(b => new ArtistAlbum(b.Id, b.Title, b.ReleaseYear)).ToList()))
            .SingleOrDefaultAsync(ct);

    public Task<bool> HasLinksAsync(int id, CancellationToken ct) =>
        Query.AnyAsync(a => a.Id == id &&
            (a.Albums.Any() || a.SongArtists.Any() || a.ArtistFollowers.Any()), ct);
}
