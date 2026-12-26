namespace DtoLayer.Media;

public sealed record MediaOption(int Id, string Name);

public sealed record MediaItem(int Id, string Name, string ContentType, long Size, TimeSpan? Duration,
    int? Bitrate, DateTimeOffset CreatedAt)
{
    public const long MaxRequest = 101 * 1024 * 1024;
    public const long MaxAudio = 100 * 1024 * 1024;
    public const long MaxImage = 5 * 1024 * 1024;
}
