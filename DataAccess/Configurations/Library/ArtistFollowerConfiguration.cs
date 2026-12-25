using DataAccess.Identity;
using EntityLayer.Entities.Catalog;
using EntityLayer.Entities.Library;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations.Library;

internal sealed class ArtistFollowerConfiguration : IEntityTypeConfiguration<ArtistFollower>
{
    public void Configure(EntityTypeBuilder<ArtistFollower> builder)
    {
        builder.ToTable("ArtistFollowers");
        builder.HasKey(x => new { x.UserId, x.ArtistId });
        builder.HasOne<AppUser>()
            .WithMany(x => x.ArtistFollowers)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Artist)
            .WithMany(x => x.ArtistFollowers)
            .HasForeignKey(x => x.ArtistId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
