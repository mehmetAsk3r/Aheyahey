using EntityLayer.Entities.Media;
using EntityLayer.Entities.Library;

namespace EntityLayer.Entities.Catalog;

public sealed class Artist
{
    public int Id { get; set; }
    public int? ImageAssetId { get; set; }
    public MediaAsset? ImageAsset { get; set; }
    public required string Name { get; set; }
    public string? ImageUrl { get; set; }
    public string? Bio { get; set; }
    public ICollection<Album> Albums { get; } = new List<Album>();
    public ICollection<SongArtist> SongArtists { get; } = new List<SongArtist>();
    public ICollection<ArtistFollower> ArtistFollowers { get; } = new List<ArtistFollower>();
}
