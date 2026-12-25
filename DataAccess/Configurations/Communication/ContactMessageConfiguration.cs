using DataAccess.Identity;
using EntityLayer.Entities.Communication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations.Communication;

internal sealed class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
{
    public void Configure(EntityTypeBuilder<ContactMessage> builder)
    {
        builder.ToTable("ContactMessages", table =>
        {
            table.HasCheckConstraint("CK_ContactMessages_Handled",
                "([HandledAt] IS NULL AND [HandledById] IS NULL) OR ([HandledAt] IS NOT NULL AND [HandledById] IS NOT NULL AND [HandledAt] >= [CreatedAt])");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.SenderName).HasMaxLength(150);
        builder.Property(x => x.Email).HasMaxLength(256);
        builder.Property(x => x.Subject).HasMaxLength(200);
        builder.Property(x => x.Body).HasMaxLength(4000);
        builder.HasIndex(x => new { x.HandledAt, x.CreatedAt });
        builder.HasOne<AppUser>()
            .WithMany()
            .HasForeignKey(x => x.SenderId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AppUser>()
            .WithMany()
            .HasForeignKey(x => x.HandledById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
