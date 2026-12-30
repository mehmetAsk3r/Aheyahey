using BusinessLayer.Repositories.Management;
using DtoLayer.Management;

namespace BusinessLayer.Services.Management;

public sealed class SettingsService(ISettingsRepository repository)
{
    public Task<PanelSettings> ReadAsync(CancellationToken ct) => repository.ReadAsync(ct);

    public Task<bool> SaveAsync(UpdateSettings input, int actor, CancellationToken ct)
    {
        if (!input.IsValid() || actor <= 0) throw new ArgumentException();
        return repository.SaveAsync(input, actor, ct);
    }

    public async Task<AuditPage> HistoryAsync(int page, bool? success, CancellationToken ct)
    {
        var settings = await ReadAsync(ct);
        return await repository.HistoryAsync(page, settings.PageSize, success, ct);
    }
}
