using DtoLayer.Common;
using DtoLayer.Library;

namespace BusinessLayer.Repositories.Library;

public interface IPlaylistRepository
{
    Task<PageResult<PlaylistDto>> ListAsync(int userId, PageRequest page, CancellationToken ct);
    Task<PlaylistDetails?> GetAsync(int userId, int id, PageRequest page, CancellationToken ct);
    Task<PlaylistDto> CreateAsync(int userId, string name, CancellationToken ct);
    Task<bool> RenameAsync(int userId, int id, string name, CancellationToken ct);
    Task<bool> DeleteAsync(int userId, int id, CancellationToken ct);
    Task<bool> AddAsync(int userId, int id, int songId, CancellationToken ct);
    Task<bool> RemoveAsync(int userId, int id, int songId, CancellationToken ct);
    Task<bool?> ReorderAsync(int userId, int id, int[] songIds, CancellationToken ct);
}
