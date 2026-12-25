using EntityLayer.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations.Catalog;

internal sealed class SongGenreConfiguration : IEntityTypeConfiguration<SongGenre>
{
    public void Configure(EntityTypeBuilder<SongGenre> builder)
    {
        builder.ToTable("SongGenres");
        builder.HasKey(x => new { x.SongId, x.GenreId });
        builder.HasOne(x => x.Song)
            .WithMany(x => x.SongGenres)
            .HasForeignKey(x => x.SongId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Genre)
            .WithMany(x => x.SongGenres)
            .HasForeignKey(x => x.GenreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
