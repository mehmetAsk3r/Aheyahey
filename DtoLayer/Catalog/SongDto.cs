namespace DtoLayer.Catalog;

public sealed record SongDto(
    int Id,
    string Title,
    string ArtistName,
    string AlbumTitle,
    TimeSpan Duration,
    int RequiredLevel,
    long PlayCount);
