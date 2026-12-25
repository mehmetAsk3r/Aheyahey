namespace DtoLayer.Management;

public sealed record BannerDto(
    int Id,
    string ImageUrl,
    string AltText,
    string? TargetPath);
