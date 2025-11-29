using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Restaurant.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Restaurant;

/// <summary>
/// Entity Framework configuration for Restaurant entity
/// </summary>
public class RestaurantConfiguration : IEntityTypeConfiguration<RoomixOS.Domain.Restaurant.Entities.Restaurant>
{
    public void Configure(EntityTypeBuilder<RoomixOS.Domain.Restaurant.Entities.Restaurant> builder)
    {
        builder.ToTable("Restaurants", "restaurant");

        builder.HasKey(r => r.Id);

        // Required properties
        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(r => r.Code)
            .IsRequired()
            .HasMaxLength(20);

        // Optional properties with length constraints
        builder.Property(r => r.Description)
            .HasMaxLength(1000);

        builder.Property(r => r.Location)
            .HasMaxLength(200);

        builder.Property(r => r.ContactPhone)
            .HasMaxLength(50);

        builder.Property(r => r.ContactEmail)
            .HasMaxLength(200);

        builder.Property(r => r.ImageAssetId);

        builder.Property(r => r.LogoAssetId);

        builder.Property(r => r.OperatingDays)
            .HasMaxLength(200);

        builder.Property(r => r.Metadata)
            .HasMaxLength(2000);

        // Add unique constraint for Code within Hotel+Tenant
        builder.HasIndex(r => new { r.TenantId, r.HotelId, r.Code })
            .IsUnique()
            .HasDatabaseName("IX_Restaurants_TenantId_HotelId_Code");

        // Add index for common queries
        builder.HasIndex(r => new { r.TenantId, r.HotelId, r.IsActive })
            .HasDatabaseName("IX_Restaurants_TenantId_HotelId_IsActive");

        // Configure enums to be stored as integers
        builder.Property(r => r.Type)
            .HasConversion<int>();

        builder.Property(r => r.CuisineType)
            .HasConversion<int>();

        // Configure relationships
        builder.HasMany(r => r.Menus)
            .WithOne(m => m.Restaurant)
            .HasForeignKey(m => m.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Orders)
            .WithOne(o => o.Restaurant)
            .HasForeignKey(o => o.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure default values
        builder.Property(r => r.IsActive)
            .HasDefaultValue(true);

        builder.Property(r => r.SeatingCapacity)
            .HasDefaultValue(0);

        builder.Property(r => r.DisplayOrder)
            .HasDefaultValue(0);

        builder.Property(r => r.AcceptsReservations)
            .HasDefaultValue(false);

        builder.Property(r => r.AllowsRoomService)
            .HasDefaultValue(true);
    }
}