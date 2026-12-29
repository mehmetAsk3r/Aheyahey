using BusinessLayer.Repositories.Library;
using DtoLayer.Library;
using DtoLayer.Common;

namespace BusinessLayer.Services.Library;

public sealed class PlaylistService(IPlaylistRepository repository) : IPlaylistService
{
    public Task<PageResult<PlaylistDto>> ListAsync(int userId, PageRequest page, CancellationToken ct) =>
        repository.ListAsync(userId, page, ct);

    public Task<PlaylistDetails?> GetAsync(int userId, int id, PageRequest page, CancellationToken ct) =>
        repository.GetAsync(userId, id, page, ct);

    public Task<PlaylistDto> CreateAsync(int userId, string name, CancellationToken ct) =>
        repository.CreateAsync(userId, name.Trim(), ct);

    public Task<bool> RenameAsync(int userId, int id, string name, CancellationToken ct) =>
        repository.RenameAsync(userId, id, name.Trim(), ct);

    public Task<bool> DeleteAsync(int userId, int id, CancellationToken ct) =>
        repository.DeleteAsync(userId, id, ct);

    public Task<bool> AddAsync(int userId, int id, int songId, CancellationToken ct) =>
        repository.AddAsync(userId, id, songId, ct);

    public Task<bool> RemoveAsync(int userId, int id, int songId, CancellationToken ct) =>
        repository.RemoveAsync(userId, id, songId, ct);

    public Task<bool?> ReorderAsync(int userId, int id, int[] songIds, CancellationToken ct) =>
        songIds.Any(x => x <= 0) || songIds.Distinct().Count() != songIds.Length
            ? Task.FromResult<bool?>(false)
            : repository.ReorderAsync(userId, id, songIds, ct);
}
