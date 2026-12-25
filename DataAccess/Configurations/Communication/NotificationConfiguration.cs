using DataAccess.Identity;
using EntityLayer.Entities.Communication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations.Communication;

internal sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications", table =>
        {
            table.HasCheckConstraint("CK_Notifications_ReadAt",
                "[ReadAt] IS NULL OR [ReadAt] >= [CreatedAt]");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(200);
        builder.Property(x => x.Body).HasMaxLength(4000);
        builder.HasIndex(x => new { x.RecipientId, x.ReadAt, x.CreatedAt });
        builder.HasIndex(x => new { x.AnnouncementId, x.RecipientId }).IsUnique();
        builder.HasOne<AppUser>()
            .WithMany()
            .HasForeignKey(x => x.RecipientId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Announcement)
            .WithMany(x => x.Notifications)
            .HasForeignKey(x => x.AnnouncementId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
