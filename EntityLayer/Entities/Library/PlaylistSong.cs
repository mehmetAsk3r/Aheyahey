using EntityLayer.Entities.Catalog;

namespace EntityLayer.Entities.Library;

public sealed class PlaylistSong
{
    public int Position { get; set; }
    public int PlaylistId { get; set; }
    public Playlist Playlist { get; set; } = null!;
    public int SongId { get; set; }
    public Song Song { get; set; } = null!;
}
