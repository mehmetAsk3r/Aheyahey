using EntityLayer.Enums;

namespace EntityLayer.Entities.Media;

public sealed class MediaAsset
{
    public EntityLayer.Entities.Licensing.MusicLicense? License { get; set; }
    public int Id { get; set; }
    public required string OriginalFileName { get; set; }
    public required string StoredFileName { get; set; }
    public required string StorageKey { get; set; }
    public required string ContentType { get; set; }
    public long FileSize { get; set; }
    public MediaType MediaType { get; set; }
    public TimeSpan? Duration { get; set; }
    public int? Bitrate { get; set; }
    public int UploadedById { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}