using EntityLayer.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations.Catalog;

internal sealed class AlbumConfiguration : IEntityTypeConfiguration<Album>
{
    public void Configure(EntityTypeBuilder<Album> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.CoverAsset).WithMany().HasForeignKey(x => x.CoverAssetId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.ToTable("Albums", table =>
            table.HasCheckConstraint("CK_Albums_ReleaseYear", "[ReleaseYear] BETWEEN 1 AND 9999"));
        builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
        builder.Property(x => x.CoverImageUrl).HasMaxLength(1024);
        builder.HasOne(x => x.Artist)
            .WithMany(x => x.Albums)
            .HasForeignKey(x => x.ArtistId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
