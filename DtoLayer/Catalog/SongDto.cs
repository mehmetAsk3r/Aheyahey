using DtoLayer.Subscription;

namespace DtoLayer.Catalog;

public sealed record SongDto(
    int Id,
    string Title,
    string ArtistName,
    string AlbumTitle,
    TimeSpan Duration,
    PlanLevel RequiredLevel,
    long PlayCount)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public int? PreviewId { get; init; }
    public int ArtistId { get; init; }
    public int AlbumId { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public bool? CanPlay { get; set; }
}
