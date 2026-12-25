using DataAccess.Identity;
using EntityLayer.Entities.Catalog;
using EntityLayer.Entities.Library;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations.Library;

internal sealed class ListeningHistoryConfiguration : IEntityTypeConfiguration<ListeningHistory>
{
    public void Configure(EntityTypeBuilder<ListeningHistory> builder)
    {
        builder.ToTable("ListeningHistories");
        builder.HasIndex(x => new { x.UserId, x.ListenedAt });
        builder.HasOne<AppUser>()
            .WithMany(x => x.ListeningHistories)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Song)
            .WithMany(x => x.ListeningHistories)
            .HasForeignKey(x => x.SongId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
