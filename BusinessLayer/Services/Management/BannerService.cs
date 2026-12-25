using BusinessLayer.Repositories.Management;
using DtoLayer.Management;

namespace BusinessLayer.Services.Management;

public sealed class BannerService(IBannerRepository repository, TimeProvider clock) : IBannerService
{
    public Task<IReadOnlyList<BannerDto>> ListAsync(CancellationToken cancellationToken) =>
        repository.ListAsync(clock.GetUtcNow(), cancellationToken);
}
