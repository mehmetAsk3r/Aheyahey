using EntityLayer.Entities.Catalog;

namespace EntityLayer.Entities.Library;

public sealed class ArtistFollower
{
    public DateTimeOffset FollowedAt { get; set; } = DateTimeOffset.UtcNow;
    public int UserId { get; set; }
    public int ArtistId { get; set; }
    public Artist Artist { get; set; } = null!;
}
