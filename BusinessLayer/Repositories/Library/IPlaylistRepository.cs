using DtoLayer.Library;

namespace BusinessLayer.Repositories.Library;

public interface IPlaylistRepository
{
    Task<IReadOnlyList<PlaylistDto>> ListAsync(int userId, CancellationToken cancellationToken);
}
