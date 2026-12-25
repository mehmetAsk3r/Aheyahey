using DataAccess.Identity;
using EntityLayer.Entities.Management;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations.Management;

internal sealed class BannerConfiguration : IEntityTypeConfiguration<Banner>
{
    public void Configure(EntityTypeBuilder<Banner> builder)
    {
        builder.ToTable("Banners", table =>
        {
            table.HasCheckConstraint("CK_Banners_DisplayOrder",
                "[DisplayOrder] >= 0");
            table.HasCheckConstraint("CK_Banners_Window",
                "[EndsAt] IS NULL OR [StartsAt] IS NULL OR [EndsAt] > [StartsAt]");
        });
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.ImageAsset).WithMany().HasForeignKey(x => x.ImageAssetId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.ImageUrl).HasMaxLength(1024);
        builder.Property(x => x.AltText).HasMaxLength(250);
        builder.Property(x => x.TargetPath).HasMaxLength(512);
        builder.HasIndex(x => new { x.IsActive, x.DisplayOrder });
        builder.HasOne<AppUser>()
            .WithMany()
            .HasForeignKey(x => x.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
