using BusinessLayer.Repositories.Management;
using DataAccess.Context;
using DtoLayer.Management;
using EntityLayer.Entities.Management;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Management;

internal sealed class SettingsRepository(AheyaheyContext db) : ISettingsRepository
{
    private const string Key = "AdminBO.Display";

    public async Task<PanelSettings> ReadAsync(CancellationToken ct)
    {
        var row = await db.SystemSettings.AsNoTracking().SingleOrDefaultAsync(x => x.Key == Key, ct);
        if (row is null) return new(5, 20, null, null);
        var parts = row.Value.Split(':');
        if (parts.Length == 2 && int.TryParse(parts[0], out var count) && int.TryParse(parts[1], out var size)
            && new UpdateSettings(count, size, null).IsValid())
            return new(count, size, row.UpdatedAt, row.UpdatedById);
        return new(5, 20, row.UpdatedAt, row.UpdatedById);
    }

    public async Task<bool> SaveAsync(UpdateSettings input, int actor, CancellationToken ct)
    {
        var value = $"{input.RecentCount}:{input.PageSize}";
        var now = DateTimeOffset.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        if (input.ExpectedAt is { } expected)
        {
            if (now <= expected) return false;
            var changed = await db.SystemSettings.Where(x => x.Key == Key && x.UpdatedAt == expected)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Value, value)
                    .SetProperty(x => x.UpdatedById, actor).SetProperty(x => x.UpdatedAt, now), ct);
            if (changed != 1) return false;
        }
        else
        {
            db.SystemSettings.Add(new SystemSetting { Key = Key, Value = value, UpdatedById = actor, UpdatedAt = now });
        }
        db.AuditLogs.Add(new AuditLog { ActorId = actor, Action = "Settings.Update", ResourceType = nameof(SystemSetting),
            ResourceId = Key, Succeeded = true, OccurredAt = now });
        try
        {
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return true;
        }
        catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return false;
        }
    }

    public async Task<AuditPage> HistoryAsync(int page, int size, bool? success, CancellationToken ct)
    {
        var query = db.AuditLogs.AsNoTracking();
        if (success.HasValue) query = query.Where(x => x.Succeeded == success.Value);
        var total = await query.CountAsync(ct);
        var rows = await query.OrderByDescending(x => x.OccurredAt).ThenByDescending(x => x.Id)
            .Skip((page - 1) * size).Take(size)
            .Select(x => new { x.Id, x.OccurredAt, x.ActorId, x.Action, x.Succeeded }).ToListAsync(ct);
        return new(rows.Select(x => new AuditItem(x.Id, x.OccurredAt, x.ActorId, Label(x.Action), x.Succeeded)).ToList(),
            page, (int)Math.Ceiling(total / (double)size), success);
    }

    internal static string Label(string action) => action switch
    {
        "Security.FactorEnabled" => "İki faktörlü giriş etkinleştirildi",
        "Security.FactorFailed" => "İkinci faktör doğrulanamadı",
        "Security.RecoveryUsed" => "Kurtarma koduyla giriş",
        "Contact.Handle" => "İletişim mesajı işleme alındı",
        "Announcement.Save" => "Duyuru kaydı",
        "Banner.Save" => "Banner kaydı",
        "Notification.Send" => "Bildirim gönderimi",
        "Settings.Update" => "Panel ayarları güncellendi",
        "Subscription.Change" => "Paket değişikliği",
        "License.save" => "Lisans kaydı",
        "License.approve" => "Yayın onayı",
        "License.reject" => "Yayın reddi",
        "License.withdraw" => "Yayından kaldırma",
        "Security.LockedOut" => "Hesap kilitlendi",
        "Security.LoginFailed" => "Giriş denemesi",
        _ => "Diğer işlem"
    };
}
