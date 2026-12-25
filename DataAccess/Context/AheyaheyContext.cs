using EntityLayer.Entities.Media;
using DataAccess.Identity;
using EntityLayer.Entities.Catalog;
using EntityLayer.Entities.Communication;
using EntityLayer.Entities.Library;
using EntityLayer.Entities.Licensing;
using EntityLayer.Entities.Management;
using EntityLayer.Entities.Subscription;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Context;

public sealed class AheyaheyContext(DbContextOptions<AheyaheyContext> options)
    : IdentityDbContext<AppUser, AppRole, int>(options)
{
    public DbSet<MediaAsset> MediaAssets => Set<MediaAsset>();
    public DbSet<Artist> Artists => Set<Artist>();
    public DbSet<Album> Albums => Set<Album>();
    public DbSet<Song> Songs => Set<Song>();

    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<SongGenre> SongGenres => Set<SongGenre>();
    public DbSet<SongArtist> SongArtists => Set<SongArtist>();
    public DbSet<Playlist> Playlists => Set<Playlist>();
    public DbSet<PlaylistSong> PlaylistSongs => Set<PlaylistSong>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<ListeningHistory> ListeningHistories => Set<ListeningHistory>();
    public DbSet<ArtistFollower> ArtistFollowers => Set<ArtistFollower>();
    public DbSet<SubscriptionHistory> SubscriptionHistories => Set<SubscriptionHistory>();
    public DbSet<MusicLicense> MusicLicenses => Set<MusicLicense>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Banner> Banners => Set<Banner>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Keep composite Identity keys within the SQL Server clustered index limit.
        builder.Entity<IdentityUserLogin<int>>(login =>
        {
            login.Property(x => x.LoginProvider).HasMaxLength(128);
            login.Property(x => x.ProviderKey).HasMaxLength(128);
        });
        builder.Entity<IdentityUserToken<int>>(token =>
        {
            token.Property(x => x.LoginProvider).HasMaxLength(128);
            token.Property(x => x.Name).HasMaxLength(128);
        });

        builder.ApplyConfigurationsFromAssembly(typeof(AheyaheyContext).Assembly);
    }
}
