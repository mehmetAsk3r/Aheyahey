using BusinessLayer.Repositories.Library;
using DtoLayer.Library;

namespace BusinessLayer.Services.Library;

public sealed class PlaylistService(IPlaylistRepository repository) : IPlaylistService
{
    public Task<IReadOnlyList<PlaylistDto>> ListAsync(int userId, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(userId);
        return repository.ListAsync(userId, cancellationToken);
    }
}
