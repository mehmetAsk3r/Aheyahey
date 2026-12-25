using EntityLayer.Entities.Media;
using EntityLayer.Entities.Library;
using EntityLayer.Entities.Licensing;
using EntityLayer.Enums;

namespace EntityLayer.Entities.Catalog;

public sealed class Song
{
    public int Id { get; set; }
    public int? AudioAssetId { get; set; }
    public MediaAsset? AudioAsset { get; set; }
    public required string Title { get; set; }
    public TimeSpan Duration { get; set; }
    // Relative storage key for protected media.
    public required string AudioUrl { get; set; }
    public long PlayCount { get; set; }
    public required SubscriptionLevel RequiredLevel { get; set; }
    public int AlbumId { get; set; }
    public Album Album { get; set; } = null!;
    public ICollection<SongGenre> SongGenres { get; } = new List<SongGenre>();
    public ICollection<SongArtist> SongArtists { get; } = new List<SongArtist>();
    public ICollection<PlaylistSong> PlaylistSongs { get; } = new List<PlaylistSong>();
    public ICollection<Favorite> Favorites { get; } = new List<Favorite>();
    public ICollection<ListeningHistory> ListeningHistories { get; } = new List<ListeningHistory>();
    public ICollection<MusicLicense> MusicLicenses { get; } = new List<MusicLicense>();
}
