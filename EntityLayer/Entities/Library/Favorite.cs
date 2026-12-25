using EntityLayer.Entities.Catalog;

namespace EntityLayer.Entities.Library;

public sealed class Favorite
{
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int UserId { get; set; }
    public int SongId { get; set; }
    public Song Song { get; set; } = null!;
}
