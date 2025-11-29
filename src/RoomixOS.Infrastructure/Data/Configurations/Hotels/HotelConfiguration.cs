using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Hotels.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Hotels;

public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.ToTable("Hotels", "hotels");
        builder.HasKey(h => h.Id);
        
        builder.Property(h => h.Name).IsRequired().HasMaxLength(200);
        builder.Property(h => h.Code).IsRequired().HasMaxLength(20);
        builder.Property(h => h.AddressLine1).IsRequired().HasMaxLength(200);
        builder.Property(h => h.AddressLine2).HasMaxLength(200);
        builder.Property(h => h.City).IsRequired().HasMaxLength(100);
        builder.Property(h => h.State).IsRequired().HasMaxLength(100);
        builder.Property(h => h.Country).IsRequired().HasMaxLength(100);
        builder.Property(h => h.PostalCode).IsRequired().HasMaxLength(20);
        builder.Property(h => h.Phone).IsRequired().HasMaxLength(20);
        builder.Property(h => h.Phone2).HasMaxLength(20);
        builder.Property(h => h.Email).IsRequired().HasMaxLength(255);
        builder.Property(h => h.Website).HasMaxLength(500);
        builder.Property(h => h.Currency).IsRequired().HasMaxLength(3);
        builder.Property(h => h.TimeZone).IsRequired().HasMaxLength(50);
        builder.Property(h => h.ManagerName).HasMaxLength(200);
        builder.Property(h => h.ManagerEmail).HasMaxLength(255);
        builder.Property(h => h.ManagerPhone).HasMaxLength(20);
        
        builder.HasIndex(h => h.TenantId);
        builder.HasIndex(h => new { h.TenantId, h.Code }).IsUnique();
        
        // Configure relationship with Rooms
        builder.HasMany(h => h.Rooms)
            .WithOne(r => r.Hotel)
            .HasForeignKey(r => r.HotelId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
