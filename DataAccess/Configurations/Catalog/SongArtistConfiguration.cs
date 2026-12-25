using EntityLayer.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations.Catalog;

internal sealed class SongArtistConfiguration : IEntityTypeConfiguration<SongArtist>
{
    public void Configure(EntityTypeBuilder<SongArtist> builder)
    {
        builder.ToTable("SongArtists");
        builder.HasKey(x => new { x.SongId, x.ArtistId });
        builder.HasOne(x => x.Song)
            .WithMany(x => x.SongArtists)
            .HasForeignKey(x => x.SongId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Artist)
            .WithMany(x => x.SongArtists)
            .HasForeignKey(x => x.ArtistId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
