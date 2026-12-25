namespace EntityLayer.Entities.Communication;

public sealed class Notification
{
    public long Id { get; set; }
    public int RecipientId { get; set; }
    public int? AnnouncementId { get; set; }
    public required string Title { get; set; }
    public required string Body { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ReadAt { get; set; }
    public Announcement? Announcement { get; set; }
}
