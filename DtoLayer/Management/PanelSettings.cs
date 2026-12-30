namespace DtoLayer.Management;

public sealed record PanelSettings(int RecentCount, int PageSize, DateTimeOffset? UpdatedAt, int? UpdatedById);
public sealed record UpdateSettings(int RecentCount, int PageSize, DateTimeOffset? ExpectedAt)
{
    public bool IsValid() => RecentCount is 3 or 5 or 10 && PageSize is 10 or 20 or 50;
}

public sealed record AuditItem(long Id, DateTimeOffset At, int? ActorId, string Action, bool Succeeded);
public sealed record AuditPage(List<AuditItem> Items, int Page, int TotalPages, bool? Success);
