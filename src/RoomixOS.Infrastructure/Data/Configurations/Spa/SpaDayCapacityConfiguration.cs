using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Spa.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Spa;

public sealed class SpaDayCapacityConfiguration : IEntityTypeConfiguration<SpaDayCapacity>
{
    public void Configure(EntityTypeBuilder<SpaDayCapacity> builder)
    {
        builder.ToTable("SpaDayCapacities", "spa");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.HotelId).IsRequired();
        builder.Property(x => x.Date).IsRequired();
        builder.Property(x => x.MaxTherapists).IsRequired();
        builder.HasIndex(x => new { x.TenantId, x.HotelId, x.Date }).IsUnique();
    }
}


