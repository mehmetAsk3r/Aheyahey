using DtoLayer.Management;

namespace BusinessLayer.Repositories.Management;

public interface IDashboardRepository
{
    Task<DashboardDto> ReadAsync(DateTimeOffset now, CancellationToken ct);
}
