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
    public int SongId { get; set; }
    public Song Song { get; set; } = null!;
}
