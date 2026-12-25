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
    private static readonly Expression<Func<Song, SongDto>> Project = x =>
        new(x.Id, x.Title, x.Album.Artist.Name, x.Album.Title, x.Duration, (int)x.RequiredLevel, x.PlayCount);

    public async Task<IReadOnlyList<SongDto>> ListAsync(CancellationToken cancellationToken) =>
        await Query
            .OrderBy(x => x.Title).ThenBy(x => x.Id)
            .Select(Project)
            .ToListAsync(cancellationToken);

    public Task<SongDto?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        Query
            .Where(x => x.Id == id)
            .Select(Project)
            .SingleOrDefaultAsync(cancellationToken);
}
