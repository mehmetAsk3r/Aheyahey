using DataAccess.Identity;
using EntityLayer.Entities.Media;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations.Media;

internal sealed class MediaAssetConfiguration : IEntityTypeConfiguration<MediaAsset>
{
    public void Configure(EntityTypeBuilder<MediaAsset> builder)
    {
        builder.ToTable("MediaAssets", table =>
        {
            table.HasCheckConstraint("CK_MediaAssets_Size",
                "[FileSize] > 0 AND (([MediaType] = 1 AND [FileSize] <= 104857600) OR ([MediaType] = 2 AND [FileSize] <= 5242880))");
            table.HasCheckConstraint("CK_MediaAssets_Duration", "[Duration] IS NULL OR [Duration] > '00:00:00'");
            table.HasCheckConstraint("CK_MediaAssets_Bitrate", "[Bitrate] IS NULL OR [Bitrate] > 0");
        });
        builder.Property(x => x.OriginalFileName).HasMaxLength(255);
        builder.Property(x => x.StoredFileName).HasMaxLength(255);
        builder.Property(x => x.StorageKey).HasMaxLength(450);
        builder.Property(x => x.ContentType).HasMaxLength(128);
        builder.HasIndex(x => x.StorageKey).IsUnique();
        builder.HasOne<AppUser>().WithMany().HasForeignKey(x => x.UploadedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}