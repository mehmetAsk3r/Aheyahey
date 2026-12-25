using BusinessLayer.Repositories.Catalog;
using DtoLayer.Catalog;

namespace BusinessLayer.Services.Catalog;

public sealed class SongService(ISongRepository repository) : ISongService
{
    public Task<IReadOnlyList<SongDto>> ListAsync(CancellationToken cancellationToken) =>
        repository.ListAsync(cancellationToken);

    public Task<SongDto?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        id > 0 ? repository.GetByIdAsync(id, cancellationToken) : Task.FromResult<SongDto?>(null);
}
