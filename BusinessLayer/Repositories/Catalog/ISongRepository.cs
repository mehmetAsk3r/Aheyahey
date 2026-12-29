using DtoLayer.Common;
using BusinessLayer.Repositories.Common;
using DtoLayer.Catalog;
using EntityLayer.Entities.Catalog;

namespace BusinessLayer.Repositories.Catalog;

public interface ISongRepository : IGenericRepository<Song>
{
    Task<int?> AudioIdAsync(SongDto song, CancellationToken ct);
    Task<bool> RecordPlayAsync(SongDto song, int assetId, int userId, CancellationToken ct);
    Task<PageResult<SongDto>> ListAsync(PageRequest page, SongFilter filter, CancellationToken cancellationToken);
    Task<SongDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
}
