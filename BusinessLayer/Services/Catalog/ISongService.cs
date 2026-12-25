using DtoLayer.Catalog;

namespace BusinessLayer.Services.Catalog;

public interface ISongService
{
    Task<IReadOnlyList<SongDto>> ListAsync(CancellationToken cancellationToken);
    Task<SongDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
}
