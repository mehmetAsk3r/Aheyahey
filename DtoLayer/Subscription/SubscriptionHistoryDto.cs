namespace DtoLayer.Subscription;

public sealed record SubscriptionHistoryDto(
    long Id,
    PlanLevel PreviousLevel,
    PlanLevel NewLevel,
    DateTimeOffset ChangedAt);
