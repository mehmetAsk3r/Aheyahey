namespace DtoLayer.Subscription;

public sealed record MemberDto(int Id, string FullName, string Email, PlanLevel? Plan, string? AdminRole,
    DateTimeOffset RegisteredAt, bool IsActive);
public sealed record PlanUpdate(PlanLevel Expected, PlanLevel Target);
public sealed record PlanEvent(string UserName, PlanLevel From, PlanLevel To, DateTimeOffset At, string? ChangedBy);
