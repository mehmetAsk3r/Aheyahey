using EntityLayer.Entities.Media;
namespace EntityLayer.Entities.Management;

public sealed class Banner
{
    public int Id { get; set; }
    public int? ImageAssetId { get; set; }
    public MediaAsset? ImageAsset { get; set; }
    public required string ImageUrl { get; set; }
    public required string AltText { get; set; }
    public string? TargetPath { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public int CreatedById { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? StartsAt { get; set; }
    public DateTimeOffset? EndsAt { get; set; }
}
