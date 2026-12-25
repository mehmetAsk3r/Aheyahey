namespace EntityLayer.Entities.Communication;

public sealed class Announcement
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Body { get; set; }
    public int CreatedById { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? PublishAt { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }
    public ICollection<Notification> Notifications { get; } = new List<Notification>();
}
