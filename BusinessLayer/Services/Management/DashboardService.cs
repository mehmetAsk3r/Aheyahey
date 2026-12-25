using BusinessLayer.Repositories.Management;
using DtoLayer.Management;

namespace BusinessLayer.Services.Management;

public sealed class DashboardService(IDashboardRepository repository, TimeProvider clock)
{
    public Task<DashboardDto> GetAsync(CancellationToken ct) => repository.ReadAsync(clock.GetUtcNow(), ct);
}
