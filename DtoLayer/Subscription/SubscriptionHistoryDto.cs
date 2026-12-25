namespace DtoLayer.Subscription;

public sealed record SubscriptionHistoryDto(
    long Id,
    int PreviousLevel,
    int NewLevel,
    DateTimeOffset ChangedAt);
