using DtoLayer.Common;
using BusinessLayer.Repositories.Catalog;
using DtoLayer.Catalog;

namespace BusinessLayer.Services.Catalog;

public sealed class SongService(ISongRepository repository) : ISongService
{
    public Task<PageResult<SongDto>> ListAsync(PageRequest page, CancellationToken cancellationToken) =>
        repository.ListAsync(page, cancellationToken);

    public Task<SongDto?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        id > 0 ? repository.GetByIdAsync(id, cancellationToken) : Task.FromResult<SongDto?>(null);
}
