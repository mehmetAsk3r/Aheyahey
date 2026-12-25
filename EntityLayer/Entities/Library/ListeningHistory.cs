using EntityLayer.Entities.Catalog;

namespace EntityLayer.Entities.Library;

public sealed class ListeningHistory
{
    public long Id { get; set; }
    public DateTimeOffset ListenedAt { get; set; } = DateTimeOffset.UtcNow;
    public int UserId { get; set; }
    public int SongId { get; set; }
    public Song Song { get; set; } = null!;
}
