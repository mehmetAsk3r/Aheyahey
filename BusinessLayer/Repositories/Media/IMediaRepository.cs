using BusinessLayer.Repositories.Common;
using DtoLayer.Media;
using EntityLayer.Entities.Media;

namespace BusinessLayer.Repositories.Media;

public interface IMediaRepository : IGenericRepository<MediaAsset>
{
    Task<List<MediaItem>> ListAsync(CancellationToken ct);
    Task<bool> IsImageAsync(int id, CancellationToken ct);
}
