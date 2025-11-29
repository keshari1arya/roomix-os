using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Spa.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Spa;

public class TherapistScheduleConfiguration : IEntityTypeConfiguration<TherapistSchedule>
{
    public void Configure(EntityTypeBuilder<TherapistSchedule> builder)
    {
        builder.ToTable("TherapistSchedules", "spa");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.HotelId).IsRequired();
        builder.Property(s => s.TherapistId).IsRequired();
        builder.Property(s => s.DayOfWeek).IsRequired();
        builder.Property(s => s.StartTimeUtc).IsRequired();
        builder.Property(s => s.EndTimeUtc).IsRequired();
        builder.Property(s => s.Breaks).HasMaxLength(2000);

        builder.HasIndex(s => s.TenantId);
        builder.HasIndex(s => new { s.TenantId, s.TherapistId, s.DayOfWeek }).IsUnique();

        builder.HasOne(s => s.Therapist)
            .WithMany(t => t.Schedules)
            .HasForeignKey(s => s.TherapistId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
