using DtoLayer.Subscription;
using DtoLayer.Common;
using System.Linq.Expressions;
using EntityLayer.Entities.Catalog;
using BusinessLayer.Repositories.Catalog;
using DataAccess.Context;
using DataAccess.Repositories.Common;
using DtoLayer.Catalog;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Catalog;

internal sealed class SongRepository(AheyaheyContext context)
    : GenericRepository<Song>(context), ISongRepository
{
    private IQueryable<Song> Published => Query.PublishedOnly();

    private IQueryable<Song> AtLevel(SongDto song)
    {
        var level = (EntityLayer.Enums.SubscriptionLevel)song.RequiredLevel;
        return Published.Where(x => x.Id == song.Id && x.RequiredLevel == level);
    }

    public Task<int?> AudioIdAsync(SongDto song, CancellationToken ct) =>
        AtLevel(song).Select(x => x.AudioAssetId).SingleOrDefaultAsync(ct);

    public async Task<bool> RecordPlayAsync(SongDto song, int assetId, int userId, CancellationToken ct)
    {
        await using var tx = await Context.Database.BeginTransactionAsync(ct);
        var changed = await AtLevel(song).Where(x => x.AudioAssetId == assetId)
            .ExecuteUpdateAsync(set => set.SetProperty(x => x.PlayCount, x => x.PlayCount + 1), ct);
        if (changed != 1) return false;

        Context.Set<EntityLayer.Entities.Library.ListeningHistory>().Add(new()
        {
            UserId = userId, SongId = song.Id, ListenedAt = DateTimeOffset.UtcNow
        });
        await Context.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return true;
    }

    private static readonly Expression<Func<Song, SongDto>> Project = x =>
        new(x.Id, x.Title, x.Album.Artist.Name, x.Album.Title, x.Duration, (PlanLevel)x.RequiredLevel, x.PlayCount)
        { ArtistId = x.Album.ArtistId, AlbumId = x.AlbumId };

    public async Task<PageResult<SongDto>> ListAsync(PageRequest page, SongFilter filter, CancellationToken cancellationToken)
    {
        var query = Published.Apply(filter);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderForCatalog(filter.Sort)
            .Skip(checked((page.Page - 1) * page.PageSize)).Take(page.PageSize)
            .Select(Project)
            .ToListAsync(cancellationToken);
        return new(items, total, page.Page, page.PageSize);
    }

    public Task<SongDto?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        Published
            .Where(x => x.Id == id)
            .Select(Project)
            .SingleOrDefaultAsync(cancellationToken);
}
