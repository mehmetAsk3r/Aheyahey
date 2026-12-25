using EntityLayer.Entities.Library;
using EntityLayer.Entities.Subscription;
using Microsoft.AspNetCore.Identity;

namespace DataAccess.Identity;

public sealed class AppUser : IdentityUser<int>
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? ProfileImageUrl { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public bool IsActive { get; set; } = true;
    public ICollection<Playlist> Playlists { get; } = new List<Playlist>();
    public ICollection<Favorite> Favorites { get; } = new List<Favorite>();
    public ICollection<ListeningHistory> ListeningHistories { get; } = new List<ListeningHistory>();
    public ICollection<ArtistFollower> ArtistFollowers { get; } = new List<ArtistFollower>();
    public ICollection<SubscriptionHistory> SubscriptionHistories { get; } = new List<SubscriptionHistory>();
    public ICollection<RefreshToken> RefreshTokens { get; } = new List<RefreshToken>();
}
