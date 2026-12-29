using DtoLayer.Common;
using DtoLayer.Catalog;

namespace BusinessLayer.Services.Catalog;

public interface ISongService
{
    Task<int?> AudioIdAsync(SongDto song, CancellationToken ct);
    Task<bool> RecordPlayAsync(SongDto song, int assetId, int userId, CancellationToken ct);
    Task<PageResult<SongDto>> ListAsync(PageRequest page, SongFilter filter, CancellationToken cancellationToken);
    Task<SongDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
}
