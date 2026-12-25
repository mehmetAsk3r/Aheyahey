using EntityLayer.Enums;

namespace EntityLayer.Entities.Subscription;

public sealed class SubscriptionHistory
{
    public long Id { get; set; }
    public required SubscriptionLevel PreviousLevel { get; set; }
    public required SubscriptionLevel NewLevel { get; set; }
    public DateTimeOffset ChangedAt { get; set; } = DateTimeOffset.UtcNow;
    public int UserId { get; set; }
}
