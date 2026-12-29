using BusinessLayer.Repositories.Library;
using DataAccess.Context;
using DtoLayer.Library;
using DtoLayer.Common;
using DtoLayer.Subscription;
using EntityLayer.Entities.Library;
using DataAccess.Repositories.Catalog;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Library;

internal sealed class PlaylistRepository(AheyaheyContext context) : IPlaylistRepository
{
    private IQueryable<Playlist> Owned(int userId, int id) =>
        context.Playlists.Where(p => p.UserId == userId && p.Id == id);

    public Task<PageResult<PlaylistDto>> ListAsync(int userId, PageRequest page, CancellationToken ct)
    {
        var published = context.Songs.PublishedOnly().Select(s => s.Id);
        return context.Playlists.Where(p => p.UserId == userId)
            .OrderBy(p => p.Name).ThenBy(p => p.Id)
            .Select(p => new PlaylistDto(p.Id, p.Name, p.PlaylistSongs.Count(x => published.Contains(x.SongId))))
            .PageAsync(page, ct);
    }

    public async Task<PlaylistDetails?> GetAsync(int userId, int id, PageRequest page, CancellationToken ct)
    {
        var name = await Owned(userId, id).Select(p => p.Name).SingleOrDefaultAsync(ct);
        if (name == null) return null;
        var tracks = from link in context.PlaylistSongs
                     join s in context.Songs.PublishedOnly() on link.SongId equals s.Id
                     where link.PlaylistId == id && link.Playlist.UserId == userId
                     orderby link.Position
                     select new LibraryTrack(s.Id, s.Title, s.Album.Artist.Name, s.Album.Title,
                         s.Duration, (PlanLevel)s.RequiredLevel, null, link.Position);
        return new(id, name, await tracks.PageAsync(page, ct));
    }

    public async Task<PlaylistDto> CreateAsync(int userId, string name, CancellationToken ct)
    {
        var list = new Playlist { UserId = userId, Name = name };
        context.Playlists.Add(list);
        await context.SaveChangesAsync(ct);
        return new(list.Id, list.Name, 0);
    }

    public async Task<bool> RenameAsync(int userId, int id, string name, CancellationToken ct) =>
        await Owned(userId, id).ExecuteUpdateAsync(set => set.SetProperty(x => x.Name, name), ct) == 1;

    public async Task<bool> DeleteAsync(int userId, int id, CancellationToken ct) =>
        await Owned(userId, id).ExecuteDeleteAsync(ct) == 1;

    // Serialize competing edits to one playlist without locking other owners' lists.
    private Task<bool> LockAsync(int userId, int id, CancellationToken ct) =>
        context.Playlists.FromSqlInterpolated(
            $"SELECT * FROM [Playlists] WITH (UPDLOCK) WHERE [Id]={id} AND [UserId]={userId}")
            .AsNoTracking().AnyAsync(ct);

    public async Task<bool> AddAsync(int userId, int id, int songId, CancellationToken ct)
    {
        await using var tx = await context.Database.BeginTransactionAsync(ct);
        if (!await LockAsync(userId, id, ct) ||
            !await context.Songs.PublishedOnly().AnyAsync(s => s.Id == songId, ct)) return false;
        var links = context.PlaylistSongs.Where(x => x.PlaylistId == id);
        if (!await links.AnyAsync(x => x.SongId == songId, ct))
        {
            var last = await links.MaxAsync(x => (int?)x.Position, ct) ?? 0;
            context.PlaylistSongs.Add(new() { PlaylistId = id, SongId = songId, Position = last + 1 });
            await context.SaveChangesAsync(ct);
        }
        await tx.CommitAsync(ct);
        return true;
    }

    public async Task<bool> RemoveAsync(int userId, int id, int songId, CancellationToken ct) =>
        await EditAsync(userId, id, songId, null, ct) == true;

    public Task<bool?> ReorderAsync(int userId, int id, int[] songIds, CancellationToken ct) =>
        EditAsync(userId, id, null, songIds, ct);

    private async Task<bool?> EditAsync(int userId, int id, int? remove, int[]? order, CancellationToken ct)
    {
        await using var tx = await context.Database.BeginTransactionAsync(ct);
        if (!await LockAsync(userId, id, ct)) return null;
        var links = context.PlaylistSongs.Where(x => x.PlaylistId == id);
        if (remove.HasValue)
            await links.Where(x => x.SongId == remove.Value).ExecuteDeleteAsync(ct);

        var rows = await links.OrderBy(x => x.Position).ToListAsync(ct);
        if (order != null)
        {
            var visible = await (from link in links
                                 join song in context.Songs.PublishedOnly() on link.SongId equals song.Id
                                 select link.SongId).ToHashSetAsync(ct);
            if (order.Length != visible.Count || !visible.SetEquals(order)) return false;
            var byId = rows.ToDictionary(x => x.SongId);
            var index = 0;
            rows = rows.Select(x => visible.Contains(x.SongId) ? byId[order[index++]] : x).ToList();
        }

        // Two disjoint positive ranges preserve the unique (PlaylistId, Position) index during swaps.
        if (rows.Count > 0)
        {
            var offset = rows.Max(x => x.Position);
            foreach (var row in rows) row.Position = checked(row.Position + offset);
            await context.SaveChangesAsync(ct);
            for (var i = 0; i < rows.Count; i++) rows[i].Position = i + 1;
            await context.SaveChangesAsync(ct);
        }
        await tx.CommitAsync(ct);
        return true;
    }
}
