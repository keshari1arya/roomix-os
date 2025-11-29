using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Notifications.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Notifications;

public class NotificationTemplateConfiguration : IEntityTypeConfiguration<NotificationTemplate>
{
    public void Configure(EntityTypeBuilder<NotificationTemplate> builder)
    {
        builder.ToTable("NotificationTemplates", "notifications");
        builder.HasKey(nt => nt.Id);
        
        builder.Property(nt => nt.Name).IsRequired();
        builder.Property(nt => nt.Subject).IsRequired();
        builder.Property(nt => nt.Body).IsRequired();
        builder.Property(nt => nt.Type).IsRequired();
    }
}
