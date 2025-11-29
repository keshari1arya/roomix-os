using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Restaurant.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Restaurant;

public class OrderStatusHistoryConfiguration : IEntityTypeConfiguration<OrderStatusHistory>
{
    public void Configure(EntityTypeBuilder<OrderStatusHistory> builder)
    {
        builder.ToTable("OrderStatusHistories", "restaurant");
        builder.HasKey(h => h.Id);

        builder.Property(h => h.RestaurantOrderId).IsRequired();
        builder.Property(h => h.ToStatus).IsRequired();
        builder.Property(h => h.Reason).HasMaxLength(1000);

        builder.HasIndex(h => h.TenantId);
        builder.HasIndex(h => new { h.TenantId, h.RestaurantOrderId, h.ChangedAt });

        builder.HasOne(h => h.Order)
            .WithMany(o => o.StatusHistory)
            .HasForeignKey(h => h.RestaurantOrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}



