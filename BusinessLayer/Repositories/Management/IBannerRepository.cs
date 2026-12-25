using BusinessLayer.Repositories.Common;
using DtoLayer.Management;
using EntityLayer.Entities.Management;

namespace BusinessLayer.Repositories.Management;

public interface IBannerRepository : IGenericRepository<Banner>
{
    Task<IReadOnlyList<BannerDto>> ListAsync(DateTimeOffset now, CancellationToken cancellationToken);
}
