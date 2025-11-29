using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Restaurant.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Restaurant;

public class RestaurantOrderFeedbackConfiguration : IEntityTypeConfiguration<RestaurantOrderFeedback>
{
    public void Configure(EntityTypeBuilder<RestaurantOrderFeedback> builder)
    {
        builder.ToTable("RestaurantOrderFeedback", "restaurant");
        builder.HasKey(f => f.Id);

        builder.Property(f => f.HotelId).IsRequired();
        builder.Property(f => f.RestaurantId).IsRequired();
        builder.Property(f => f.OrderId).IsRequired();
        builder.Property(f => f.GuestId).IsRequired();
        builder.Property(f => f.OverallRating);
        builder.Property(f => f.FoodQualityRating);
        builder.Property(f => f.ServiceSpeedRating);
        builder.Property(f => f.DeliveryExperienceRating);
        builder.Property(f => f.PresentationRating);
        builder.Property(f => f.ValueForMoneyRating);
        builder.Property(f => f.ChefRating);
        builder.Property(f => f.DeliveryStaffRating);
        builder.Property(f => f.Review).HasMaxLength(2000);
        builder.Property(f => f.ComplaintDetails).HasMaxLength(2000);
        builder.Property(f => f.PhotoUrls).HasColumnType("jsonb");
        builder.Property(f => f.IsAcknowledged);
        builder.Property(f => f.IsComplaint);
        builder.Property(f => f.IsResolved);
        builder.Property(f => f.ResolvedAt);
        builder.Property(f => f.ManagementResponse).HasMaxLength(2000);
        builder.Property(f => f.RespondedAt);
        builder.Property(f => f.RespondedByStaffId);
        builder.Property(f => f.SubmittedAt).IsRequired();

        // Indexes for common queries
        builder.HasIndex(f => f.TenantId);
        builder.HasIndex(f => new { f.TenantId, f.HotelId, f.SubmittedAt });
        builder.HasIndex(f => new { f.TenantId, f.RestaurantId, f.SubmittedAt });
        builder.HasIndex(f => new { f.TenantId, f.OrderId }).IsUnique();
        builder.HasIndex(f => new { f.TenantId, f.IsComplaint, f.IsResolved });
        builder.HasIndex(f => new { f.TenantId, f.OverallRating });
        builder.HasIndex(f => new { f.TenantId, f.GuestId, f.SubmittedAt });

        // Relationship to RestaurantOrder
        builder.HasOne(f => f.Order)
            .WithOne(o => o.Feedback)
            .HasForeignKey<RestaurantOrderFeedback>(f => f.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
