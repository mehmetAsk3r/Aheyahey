using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using DtoLayer.Common;
using DtoLayer.Subscription;

namespace DtoLayer.Catalog;

public enum SongSort { Title, Artist, Album, Popular, Newest }

public sealed class SongFilter
{
    [MaxLength(150)] public string? Q { get; init; }
    [MaxLength(150)] public string? Title { get; init; }
    [MaxLength(150)] public string? Artist { get; init; }
    [MaxLength(150)] public string? Album { get; init; }
    [MaxLength(150)] public string? Genre { get; init; }
    [Range(1, int.MaxValue)] public int? ArtistId { get; init; }
    [Range(1, int.MaxValue)] public int? AlbumId { get; init; }
    [Range(1, int.MaxValue)] public int? GenreId { get; init; }
    public PlanLevel? Plan { get; init; }
    public SongSort Sort { get; init; }
}

public sealed record ArtistCard(int Id, string Name);
public sealed record AlbumCard(int Id, string Title, int ArtistId, string ArtistName, int ReleaseYear);
public sealed record ArtworkCredit([property: JsonIgnore] int AssetId, string Creator, string LicenseName,
    string SourceUrl, string LicenseUrl, string Url);
public sealed record ArtistProfile(int Id, string Name, string? Bio, ArtworkCredit? Photo,
    PageResult<AlbumCard> Albums, IReadOnlyList<SongDto> PopularSongs);
public sealed record AlbumProfile(AlbumCard Album, ArtworkCredit? Cover, TimeSpan TotalDuration,
    PageResult<SongDto> Songs);
