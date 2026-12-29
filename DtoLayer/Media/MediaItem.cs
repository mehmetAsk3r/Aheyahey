namespace DtoLayer.Media;

public sealed record MediaOption(int Id, string Name);

public sealed record MediaItem(int Id, string Name, string ContentType, long Size, TimeSpan? Duration,
    int? Bitrate, DateTimeOffset CreatedAt, string Status = "Lisans eksik")
{
    public const long MaxRequest = 101 * 1024 * 1024;
    public const long MaxAudio = 100 * 1024 * 1024;
    public const long MaxImage = 5 * 1024 * 1024;

    public static bool IsValidUpload(string? name, long length)
    {
        if (length <= 0 || string.IsNullOrWhiteSpace(name) || name.Length > 255 ||
            name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
            name.Any(c => char.IsControl(c) || c is '/' or '\\' or ':' or '"'))
            return false;

        return Path.GetExtension(name).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" or ".png" or ".webp" => length <= MaxImage,
            ".mp3" or ".flac" or ".aac" or ".m4a" => length <= MaxAudio,
            _ => false
        };
    }
}
