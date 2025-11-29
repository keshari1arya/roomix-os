using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Spa.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Spa;

public class TherapistConfiguration : IEntityTypeConfiguration<Therapist>
{
    public void Configure(EntityTypeBuilder<Therapist> builder)
    {
        builder.ToTable("Therapists", "spa");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.HotelId).IsRequired();
        builder.Property(t => t.UserId).IsRequired();
        builder.HasIndex(t => new { t.TenantId, t.UserId }).IsUnique();
        builder.Property(t => t.Bio).HasMaxLength(2000);
        builder.Property(t => t.Specializations).HasMaxLength(1000);
        builder.Property(t => t.IsActive).HasDefaultValue(true);
        builder.Property(t => t.IsRemote).HasDefaultValue(false);

        builder.HasIndex(t => t.TenantId);
        builder.HasIndex(t => new { t.TenantId, t.HotelId });
        builder.HasIndex(t => new { t.TenantId, t.UserId, t.IsActive });
    }
}
