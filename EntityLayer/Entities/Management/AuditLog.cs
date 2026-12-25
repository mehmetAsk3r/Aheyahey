namespace EntityLayer.Entities.Management;

public sealed class AuditLog
{
    public long Id { get; set; }
    public int? ActorId { get; set; }
    public required string Action { get; set; }
    public required string ResourceType { get; set; }
    public string? ResourceId { get; set; }
    public bool Succeeded { get; set; }
    public DateTimeOffset OccurredAt { get; set; } = DateTimeOffset.UtcNow;
}
