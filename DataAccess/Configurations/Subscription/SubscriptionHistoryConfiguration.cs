using DataAccess.Identity;
using EntityLayer.Entities.Subscription;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations.Subscription;

internal sealed class SubscriptionHistoryConfiguration : IEntityTypeConfiguration<SubscriptionHistory>
{
    public void Configure(EntityTypeBuilder<SubscriptionHistory> builder)
    {
        builder.ToTable("SubscriptionHistories", table =>
        {
            table.HasCheckConstraint("CK_SubscriptionHistories_Levels", "[PreviousLevel] BETWEEN 1 AND 4 AND [NewLevel] BETWEEN 1 AND 4 AND [PreviousLevel] <> [NewLevel]");
        });
        builder.HasIndex(x => new { x.UserId, x.ChangedAt });
        builder.HasOne<AppUser>()
            .WithMany(x => x.SubscriptionHistories)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
