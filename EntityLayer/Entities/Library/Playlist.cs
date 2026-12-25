namespace EntityLayer.Entities.Library;

public sealed class Playlist
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int UserId { get; set; }
    public ICollection<PlaylistSong> PlaylistSongs { get; } = new List<PlaylistSong>();
}
