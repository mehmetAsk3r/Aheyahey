using DtoLayer.Catalog;

namespace BusinessLayer.Repositories.Catalog;

public interface ISongRepository
{
    Task<IReadOnlyList<SongDto>> ListAsync(CancellationToken cancellationToken);
    Task<SongDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
}
