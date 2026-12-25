namespace EntityLayer.Entities.Communication;

public sealed class ContactMessage
{
    public long Id { get; set; }
    public int? SenderId { get; set; }
    public required string SenderName { get; set; }
    public required string Email { get; set; }
    public required string Subject { get; set; }
    public required string Body { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int? HandledById { get; set; }
    public DateTimeOffset? HandledAt { get; set; }
}
