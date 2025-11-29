using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Hotels.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Hotels;

public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("Rooms", "hotels");
        builder.HasKey(r => r.Id);
        
        builder.Property(r => r.Number).IsRequired();
        builder.Property(r => r.Type).IsRequired();
        
        builder.HasIndex(r => r.HotelId);
        
        // Configure relationship with Hotel
        builder.HasOne(r => r.Hotel)
            .WithMany(h => h.Rooms)
            .HasForeignKey(r => r.HotelId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
