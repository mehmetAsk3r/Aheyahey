using BusinessLayer.Repositories.Catalog;
using DataAccess.Context;
using DtoLayer.Catalog;
using DtoLayer.Common;
using DtoLayer.Subscription;
using EntityLayer.Entities.Catalog;
using EntityLayer.Entities.Media;
using EntityLayer.Enums;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Catalog;

internal sealed class SongAdminRepository(AheyaheyContext db) : ISongAdminRepository
{
    private IQueryable<Song> Songs => db.Set<Song>().AsNoTracking();

    public async Task<PageResult<SongDto>> SearchAsync(PageRequest pagination, string? q, int? albumId,
        PlanLevel? plan, CancellationToken ct)
    {
        var query = Songs;
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(s => s.Title.Contains(q) || s.Album.Title.Contains(q) ||
                s.Album.Artist.Name.Contains(q) || s.SongArtists.Any(a => a.Artist.Name.Contains(q)));
        if (albumId.HasValue) query = query.Where(s => s.AlbumId == albumId);
        if (plan.HasValue) query = query.Where(s => s.RequiredLevel == (SubscriptionLevel)plan.Value);
        var count = await query.CountAsync(ct);
        var rows = await query.OrderBy(s => s.Title).ThenBy(s => s.Id)
            .Skip((pagination.Page - 1) * pagination.PageSize).Take(pagination.PageSize)
            .Select(s => new SongDto(s.Id, s.Title, s.Album.Artist.Name, s.Album.Title,
                s.Duration, (PlanLevel)s.RequiredLevel, s.PlayCount) { PreviewId = s.AudioAssetId, ArtistId = s.Album.ArtistId, AlbumId = s.AlbumId }).ToListAsync(ct);
        return new(rows, count, pagination.Page, pagination.PageSize);
    }

    public Task<List<AlbumChoice>> AlbumsAsync(CancellationToken ct) =>
        db.Set<Album>().OrderBy(a => a.Title).ThenBy(a => a.Id)
            .Select(a => new AlbumChoice(a.Id, a.Title + " · " + a.Artist.Name)).ToListAsync(ct);

    public Task<SongDetails?> DetailsAsync(int id, CancellationToken ct) =>
        Songs.Where(s => s.Id == id).AsSplitQuery()
            .Select(s => new SongDetails(s.Id, s.Title, s.AlbumId, s.AudioAssetId, s.Duration,
                (PlanLevel)s.RequiredLevel, s.SongGenres.Select(g => g.GenreId).ToList(),
                s.SongArtists.Select(a => a.ArtistId).ToList())).SingleOrDefaultAsync(ct);

    public async Task<string?> ResolveAudioAsync(SongInput input, CancellationToken ct)
    {
        var owner = await db.Set<Album>().Where(a => a.Id == input.AlbumId)
            .Select(a => (int?)a.ArtistId).SingleOrDefaultAsync(ct);
        if (owner == null || input.FeaturedArtistIds.Contains(owner.Value)) return null;
        if (await db.Set<Genre>().CountAsync(g => input.GenreIds.Contains(g.Id), ct) != input.GenreIds.Count ||
            await db.Set<Artist>().CountAsync(a => input.FeaturedArtistIds.Contains(a.Id), ct) != input.FeaturedArtistIds.Count)
            return null;
        return await db.Set<MediaAsset>().Where(m => m.Id == input.AudioAssetId && m.MediaType == MediaType.Audio)
            .Select(m => m.StorageKey).SingleOrDefaultAsync(ct);
    }

    public Task<Song?> LoadAsync(int id, CancellationToken ct) =>
        db.Set<Song>().Include(s => s.SongGenres).Include(s => s.SongArtists).AsSplitQuery()
            .SingleOrDefaultAsync(s => s.Id == id, ct);

    public Task<bool> IsReferencedAsync(int id, CancellationToken ct) =>
        Songs.AnyAsync(s => s.Id == id && (s.Favorites.Any() || s.PlaylistSongs.Any() ||
            s.ListeningHistories.Any() || s.MusicLicenses.Any()), ct);

    public async Task SaveAsync(Song song, bool delete, CancellationToken ct)
    {
        if (delete)
        {
            db.RemoveRange(song.SongArtists);
            db.RemoveRange(song.SongGenres);
            db.Remove(song);
        }
        else if (song.Id == 0) db.Add(song);
        else
        {
            db.RemoveRange(db.Set<SongGenre>().Local.Where(g => g.SongId == song.Id && !song.SongGenres.Contains(g)).ToList());
            db.RemoveRange(db.Set<SongArtist>().Local.Where(a => a.SongId == song.Id && !song.SongArtists.Contains(a)).ToList());
        }
        await db.SaveChangesAsync(ct);
    }
}
