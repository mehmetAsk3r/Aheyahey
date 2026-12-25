using DtoLayer.Management;

namespace BusinessLayer.Repositories.Management;

public interface IBannerRepository
{
    Task<IReadOnlyList<BannerDto>> ListAsync(DateTimeOffset now, CancellationToken cancellationToken);
}
