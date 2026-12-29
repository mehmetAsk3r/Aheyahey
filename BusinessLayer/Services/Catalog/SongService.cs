using DtoLayer.Common;
using BusinessLayer.Repositories.Catalog;
using DtoLayer.Catalog;

namespace BusinessLayer.Services.Catalog;

public sealed class SongService(ISongRepository repository) : ISongService
{
    public Task<int?> AudioIdAsync(SongDto song, CancellationToken ct) =>
        repository.AudioIdAsync(song, ct);

    public Task<bool> RecordPlayAsync(SongDto song, int assetId, int userId, CancellationToken ct) =>
        repository.RecordPlayAsync(song, assetId, userId, ct);

    public Task<PageResult<SongDto>> ListAsync(PageRequest page, SongFilter filter, CancellationToken cancellationToken) =>
        repository.ListAsync(page, filter, cancellationToken);

    public Task<SongDto?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        id > 0 ? repository.GetByIdAsync(id, cancellationToken) : Task.FromResult<SongDto?>(null);
}
