using BusinessLayer.Repositories.Library;
using DataAccess.Context;
using DtoLayer.Library;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Library;

internal sealed class PlaylistRepository(AheyaheyContext context) : IPlaylistRepository
{
    public async Task<IReadOnlyList<PlaylistDto>> ListAsync(int userId, CancellationToken cancellationToken) =>
        await context.Playlists.AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.Name).ThenBy(x => x.Id)
            .Select(x => new PlaylistDto(x.Id, x.Name, x.PlaylistSongs.Count))
            .ToListAsync(cancellationToken);
}
