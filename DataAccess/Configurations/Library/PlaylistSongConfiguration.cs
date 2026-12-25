using EntityLayer.Entities.Catalog;
using EntityLayer.Entities.Library;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations.Library;

internal sealed class PlaylistSongConfiguration : IEntityTypeConfiguration<PlaylistSong>
{
    public void Configure(EntityTypeBuilder<PlaylistSong> builder)
    {
        builder.ToTable("PlaylistSongs", table =>
        {
            table.HasCheckConstraint("CK_PlaylistSongs_Position", "[Position] > 0");
        });
        builder.HasKey(x => new { x.PlaylistId, x.SongId });
        builder.HasIndex(x => new { x.PlaylistId, x.Position }).IsUnique();
        builder.HasOne(x => x.Playlist)
            .WithMany(x => x.PlaylistSongs)
            .HasForeignKey(x => x.PlaylistId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Song)
            .WithMany(x => x.PlaylistSongs)
            .HasForeignKey(x => x.SongId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
