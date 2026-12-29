using EntityLayer.Entities.Catalog;
using EntityLayer.Entities.Licensing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations.Licensing;

internal sealed class MusicLicenseConfiguration : IEntityTypeConfiguration<MusicLicense>
{
    public void Configure(EntityTypeBuilder<MusicLicense> builder)
    {
        builder.ToTable("MusicLicenses");
        builder.Property(x => x.LicenseName).HasMaxLength(150);
        builder.Property(x => x.Creator).HasMaxLength(200);
        builder.Property(x => x.SourceUrl).HasMaxLength(2048);
        builder.Property(x => x.LicenseUrl).HasMaxLength(2048);
        builder.Property(x => x.WorkTitle).HasMaxLength(200);
        builder.Property(x => x.ReviewNote).HasMaxLength(500);
        builder.Property(x => x.Version).IsRowVersion();
        builder.HasOne<EntityLayer.Entities.Media.MediaAsset>().WithOne(x => x.License)
            .HasForeignKey<MusicLicense>(x => x.MediaAssetId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<DataAccess.Identity.AppUser>().WithMany()
            .HasForeignKey(x => x.ApprovedById).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Song)
            .WithMany(x => x.MusicLicenses)
            .HasForeignKey(x => x.SongId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
