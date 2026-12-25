using DtoLayer.Subscription;

namespace DtoLayer.Catalog;

public sealed record SongDto(
    int Id,
    string Title,
    string ArtistName,
    string AlbumTitle,
    TimeSpan Duration,
    PlanLevel RequiredLevel,
    long PlayCount);
