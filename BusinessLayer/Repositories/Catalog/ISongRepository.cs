using DtoLayer.Common;
using BusinessLayer.Repositories.Common;
using DtoLayer.Catalog;
using EntityLayer.Entities.Catalog;

namespace BusinessLayer.Repositories.Catalog;

public interface ISongRepository : IGenericRepository<Song>
{
    Task<PageResult<SongDto>> ListAsync(PageRequest page, CancellationToken cancellationToken);
    Task<SongDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
}
