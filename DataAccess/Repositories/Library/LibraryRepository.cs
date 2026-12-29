using BusinessLayer.Repositories.Library;
using DataAccess.Context;
using DataAccess.Repositories.Catalog;
using DtoLayer.Common;
using DtoLayer.Library;
using DtoLayer.Subscription;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Library;

internal static class LibraryPages
{
    internal static async Task<PageResult<T>> PageAsync<T>(this IQueryable<T> query, PageRequest page, CancellationToken ct)
    {
        var count = await query.CountAsync(ct);
        var items = await query.Skip(checked((page.Page - 1) * page.PageSize)).Take(page.PageSize).ToListAsync(ct);
        return new(items, count, page.Page, page.PageSize);
    }
}

internal sealed class LibraryRepository(AheyaheyContext db) : ILibraryRepository
{
    public Task<PageResult<LibraryTrack>> FavoritesAsync(int userId, PageRequest page, CancellationToken ct) =>
        (from f in db.Favorites
         join s in db.Songs.PublishedOnly() on f.SongId equals s.Id
         where f.UserId == userId
         orderby f.CreatedAt descending, f.SongId descending
         select new LibraryTrack(s.Id, s.Title, s.Album.Artist.Name, s.Album.Title, s.Duration,
             (PlanLevel)s.RequiredLevel, f.CreatedAt, null)).PageAsync(page, ct);

    public async Task<bool> AddFavoriteAsync(int userId, int songId, CancellationToken ct)
    {
        if (!await db.Songs.PublishedOnly().AnyAsync(s => s.Id == songId, ct)) return false;
        if (await db.Favorites.AnyAsync(f => f.UserId == userId && f.SongId == songId, ct)) return true;
        var entry = db.Favorites.Add(new() { UserId = userId, SongId = songId });
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            // Another request inserted the same composite key first.
            entry.State = EntityState.Detached;
        }
        return true;
    }

    public Task RemoveFavoriteAsync(int userId, int songId, CancellationToken ct) =>
        db.Favorites.Where(f => f.UserId == userId && f.SongId == songId).ExecuteDeleteAsync(ct);

    public Task<PageResult<LibraryTrack>> HistoryAsync(int userId, PageRequest page, CancellationToken ct) =>
        (from h in db.ListeningHistories
         join s in db.Songs.PublishedOnly() on h.SongId equals s.Id
         where h.UserId == userId
         orderby h.ListenedAt descending, h.Id descending
         select new LibraryTrack(s.Id, s.Title, s.Album.Artist.Name, s.Album.Title, s.Duration,
             (PlanLevel)s.RequiredLevel, h.ListenedAt, null)).PageAsync(page, ct);

    public Task ClearHistoryAsync(int userId, CancellationToken ct) =>
        db.ListeningHistories.Where(h => h.UserId == userId).ExecuteDeleteAsync(ct);
}
