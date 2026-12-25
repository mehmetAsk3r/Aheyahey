using DtoLayer.Management;

namespace BusinessLayer.Services.Management;

public interface IBannerService
{
    Task<IReadOnlyList<BannerDto>> ListAsync(CancellationToken cancellationToken);
}
