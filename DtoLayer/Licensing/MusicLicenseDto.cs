namespace DtoLayer.Licensing;

public sealed record MusicLicenseDto(
    int Id,
    string LicenseName,
    string Creator,
    DateTimeOffset VerifiedAt);
