using DataAccess.Identity;
using EntityLayer.Entities.Catalog;
using EntityLayer.Entities.Library;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations.Library;

internal sealed class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
{
    public void Configure(EntityTypeBuilder<Favorite> builder)
    {
        builder.ToTable("Favorites");
        builder.HasKey(x => new { x.UserId, x.SongId });
        builder.HasOne<AppUser>()
            .WithMany(x => x.Favorites)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Song)
            .WithMany(x => x.Favorites)
            .HasForeignKey(x => x.SongId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
