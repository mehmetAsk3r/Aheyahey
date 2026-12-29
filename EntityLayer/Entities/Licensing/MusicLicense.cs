using EntityLayer.Entities.Catalog;

namespace EntityLayer.Entities.Licensing;

public sealed class MusicLicense
{
    public int Id { get; set; }
    public required string LicenseName { get; set; }
    public required string Creator { get; set; }
    public required string SourceUrl { get; set; }
    public required string LicenseUrl { get; set; }
    public DateTimeOffset VerifiedAt { get; set; }
    public int? SongId { get; set; }
    public Song? Song { get; set; }
    public int? MediaAssetId { get; set; }
    public string? WorkTitle { get; set; }
    public DateTimeOffset? ApprovedAt { get; set; }
    public int? ApprovedById { get; set; }
    public string? ReviewNote { get; set; }
    public byte[] Version { get; set; } = [];
}
