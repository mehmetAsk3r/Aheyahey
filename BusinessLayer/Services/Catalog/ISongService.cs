using DtoLayer.Common;
using DtoLayer.Catalog;

namespace BusinessLayer.Services.Catalog;

public interface ISongService
{
    Task<PageResult<SongDto>> ListAsync(PageRequest page, CancellationToken cancellationToken);
    Task<SongDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
}
