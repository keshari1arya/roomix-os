using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Notifications.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Notifications;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications", "notifications");
        builder.HasKey(n => n.Id);
        
        builder.Property(n => n.Title).IsRequired();
        builder.Property(n => n.Message).IsRequired();
        builder.Property(n => n.Type).IsRequired();
        builder.Property(n => n.RecipientRole).HasMaxLength(150);
        builder.Property(n => n.MetadataJson).HasColumnType("text");

        builder.HasIndex(n => new { n.TenantId, n.HotelId, n.IsRead });
        builder.HasIndex(n => new { n.TenantId, n.RecipientUserId, n.IsRead });
    }
}
