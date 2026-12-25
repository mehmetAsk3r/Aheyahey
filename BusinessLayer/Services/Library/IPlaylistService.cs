using DtoLayer.Library;

namespace BusinessLayer.Services.Library;

public interface IPlaylistService
{
    Task<IReadOnlyList<PlaylistDto>> ListAsync(int userId, CancellationToken cancellationToken);
}
