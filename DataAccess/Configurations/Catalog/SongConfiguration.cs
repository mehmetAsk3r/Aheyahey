using EntityLayer.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations.Catalog;

internal sealed class SongConfiguration : IEntityTypeConfiguration<Song>
{
    public void Configure(EntityTypeBuilder<Song> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.AudioAsset).WithMany().HasForeignKey(x => x.AudioAssetId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.ToTable("Songs", table =>
        {
            table.HasCheckConstraint("CK_Songs_Duration", "[Duration] > '00:00:00'");
            table.HasCheckConstraint("CK_Songs_PlayCount", "[PlayCount] >= 0");
            table.HasCheckConstraint("CK_Songs_RequiredLevel", "[RequiredLevel] IN (1, 2, 3, 4)");
        });

        builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
        builder.Property(x => x.AudioUrl).IsRequired().HasMaxLength(1024);
        builder.Property(x => x.Duration).HasColumnType("time(7)");
        builder.Property(x => x.PlayCount).HasDefaultValue(0L);
        builder.Property(x => x.RequiredLevel).HasConversion<int>();
        builder.HasOne(x => x.Album)
            .WithMany(x => x.Songs)
            .HasForeignKey(x => x.AlbumId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
