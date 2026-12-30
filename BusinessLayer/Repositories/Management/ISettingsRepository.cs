using DtoLayer.Management;

namespace BusinessLayer.Repositories.Management;

public interface ISettingsRepository
{
    Task<PanelSettings> ReadAsync(CancellationToken ct);
    Task<bool> SaveAsync(UpdateSettings input, int actor, CancellationToken ct);
    Task<AuditPage> HistoryAsync(int page, int size, bool? success, CancellationToken ct);
}
