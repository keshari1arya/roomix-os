using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Spa.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Spa;

public class SpaSettingsConfiguration : IEntityTypeConfiguration<SpaSettings>
{
    public void Configure(EntityTypeBuilder<SpaSettings> builder)
    {
        builder.ToTable("SpaSettings", "spa");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.HotelId).IsRequired();
        builder.Property(x => x.DefaultMaxTherapists).IsRequired().HasDefaultValue(4);
        builder.Property(x => x.BookingLeadTimeHours).IsRequired().HasDefaultValue(2);
        builder.Property(x => x.CancellationWindowHours).IsRequired().HasDefaultValue(24);
        builder.HasIndex(x => new { x.TenantId, x.HotelId }).IsUnique();
    }
}



