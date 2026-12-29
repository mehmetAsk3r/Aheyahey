using BusinessLayer.Repositories.Catalog;
using DataAccess.Context;
using DtoLayer.Catalog;
using DtoLayer.Common;
using EntityLayer.Entities.Catalog;
using EntityLayer.Enums;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Catalog;

internal sealed class DiscoveryRepository(AheyaheyContext db) : IDiscoveryRepository
{
    private IQueryable<Song> Published => db.Songs.AsNoTracking().PublishedOnly();
    private IQueryable<Album> Albums => db.Albums.Where(a => Published.Any(s => s.AlbumId == a.Id));
    private IQueryable<Artist> Artists => db.Artists.Where(a => Published.Any(s =>
        s.Album.ArtistId == a.Id || s.SongArtists.Any(link => link.ArtistId == a.Id)));

    private static async Task<PageResult<T>> PageAsync<T>(IQueryable<T> query, PageRequest page, CancellationToken ct)
    {
        var count = await query.CountAsync(ct);
        var items = await query.Skip(checked((page.Page - 1) * page.PageSize)).Take(page.PageSize).ToListAsync(ct);
        return new(items, count, page.Page, page.PageSize);
    }

    public Task<PageResult<ArtistCard>> ArtistsAsync(string? q, PageRequest page, CancellationToken ct)
    {
        var query = Artists;
        if (!string.IsNullOrEmpty(q)) query = query.Where(a => a.Name.Contains(q));
        return PageAsync(query.OrderBy(a => a.Name).ThenBy(a => a.Id)
            .Select(a => new ArtistCard(a.Id, a.Name)), page, ct);
    }

    public Task<PageResult<AlbumCard>> AlbumsAsync(string? q, int? artistId, PageRequest page, CancellationToken ct)
    {
        var query = Albums;
        if (!string.IsNullOrEmpty(q)) query = query.Where(a => a.Title.Contains(q));
        if (artistId is int id)
            query = query.Where(a => a.ArtistId == id || Published.Any(s =>
                s.AlbumId == a.Id && s.SongArtists.Any(link => link.ArtistId == id)));
        return PageAsync(query.OrderByDescending(a => a.ReleaseYear).ThenBy(a => a.Title).ThenBy(a => a.Id)
            .Select(a => new AlbumCard(a.Id, a.Title, a.ArtistId, a.Artist.Name, a.ReleaseYear)), page, ct);
    }

    public Task<PageResult<GenreChoice>> GenresAsync(string? q, PageRequest page, CancellationToken ct)
    {
        var query = db.Genres.Where(g => Published.Any(s => s.SongGenres.Any(link => link.GenreId == g.Id)));
        if (!string.IsNullOrEmpty(q)) query = query.Where(g => g.Name.Contains(q));
        return PageAsync(query.OrderBy(g => g.Name).ThenBy(g => g.Id)
            .Select(g => new GenreChoice(g.Id, g.Name)), page, ct);
    }

    public async Task<(string Name, string? Bio)?> ArtistAsync(int id, CancellationToken ct)
    {
        var row = await Artists.Where(a => a.Id == id).Select(a => new { a.Name, a.Bio }).SingleOrDefaultAsync(ct);
        return row == null ? null : (row.Name, row.Bio);
    }

    public async Task<(AlbumCard Album, long Milliseconds)?> AlbumAsync(int id, CancellationToken ct)
    {
        var album = await Albums.Where(a => a.Id == id)
            .Select(a => new AlbumCard(a.Id, a.Title, a.ArtistId, a.Artist.Name, a.ReleaseYear))
            .SingleOrDefaultAsync(ct);
        if (album == null) return null;
        var ms = await Published.Where(s => s.AlbumId == id)
            .SumAsync(s => (long)EF.Functions.DateDiffMillisecond(TimeSpan.Zero, s.Duration), ct);
        return (album, ms);
    }

    public Task<ArtworkCredit?> ArtworkAsync(int id, bool artist, CancellationToken ct)
    {
        var assets = artist ? Artists.Where(a => a.Id == id).Select(a => a.ImageAssetId)
                            : Albums.Where(a => a.Id == id).Select(a => a.CoverAssetId);
        var url = artist ? $"/api/artists/{id}/photo" : $"/api/albums/{id}/cover";
        return db.MediaAssets.Where(m => assets.Contains(m.Id) && m.MediaType == MediaType.Image &&
                m.License != null && m.License.ApprovedAt != null && m.License.ApprovedById != null)
            .Select(m => new ArtworkCredit(m.Id, m.License!.Creator, m.License.LicenseName,
                m.License.SourceUrl, m.License.LicenseUrl, url)).SingleOrDefaultAsync(ct);
    }
}
