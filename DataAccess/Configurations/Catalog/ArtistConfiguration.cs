using EntityLayer.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations.Catalog;

internal sealed class ArtistConfiguration : IEntityTypeConfiguration<Artist>
{
    public void Configure(EntityTypeBuilder<Artist> builder)
    {
        builder.HasKey(x => x.Id);
        builder.ToTable("Artists");
        builder.Property(x => x.Name).IsRequired().HasMaxLength(150);
        builder.Property(x => x.ImageUrl).HasMaxLength(1024);
        builder.Property(x => x.Bio).HasMaxLength(4000);
    }
}
