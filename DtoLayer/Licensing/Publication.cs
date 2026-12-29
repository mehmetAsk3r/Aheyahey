using System.ComponentModel.DataAnnotations;

namespace DtoLayer.Licensing;

public enum LicenseResult { Saved, Missing, Conflict, Invalid }
public sealed record LicenseInfo(int AssetId, string FileName, string? WorkTitle, string? Creator,
    string? LicenseName, string? SourceUrl, string? LicenseUrl, DateTimeOffset? VerifiedAt,
    DateTimeOffset? ApprovedAt, string? ReviewNote, string? Version);

public sealed class LicenseInput
{
    [Required, StringLength(200)] public string WorkTitle { get; set; } = "";
    [Required, StringLength(200)] public string Creator { get; set; } = "";
    [Required, StringLength(150)] public string LicenseName { get; set; } = "";
    [Required, StringLength(2048)] public string SourceUrl { get; set; } = "";
    [Required, StringLength(2048)] public string LicenseUrl { get; set; } = "";
    public string? Version { get; set; }
}

public sealed class ReviewInput
{
    [Required] public string Version { get; set; } = "";
    [Required] public string Decision { get; set; } = "";
    [StringLength(500)] public string? Note { get; set; }
    public bool RightsConfirmed { get; set; }
}
