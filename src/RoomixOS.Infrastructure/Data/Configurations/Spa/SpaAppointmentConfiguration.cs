using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Spa.Entities;
using RoomixOS.Domain.Spa.Enums;

namespace RoomixOS.Infrastructure.Data.Configurations.Spa;

public class SpaAppointmentConfiguration : IEntityTypeConfiguration<SpaAppointment>
{
    public void Configure(EntityTypeBuilder<SpaAppointment> builder)
    {
        builder.ToTable("SpaAppointments", "spa");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.HotelId).IsRequired();
        builder.Property(a => a.TreatmentId).IsRequired();

        builder.Property(a => a.StartUtc).IsRequired();
        builder.Property(a => a.EndUtc).IsRequired();
        builder.Property(a => a.SessionDurationMinutes).IsRequired();

        builder.Property(a => a.Status).IsRequired().HasConversion<int>();
        builder.Property(a => a.GenderPreference).IsRequired().HasConversion<int>();

        builder.Property(a => a.CustomizationNotes).HasMaxLength(200);
        builder.Property(a => a.CreatedByUserId).IsRequired();
        builder.Property(a => a.Rating);
        builder.Property(a => a.Review).HasMaxLength(500);
        builder.Property(a => a.RatedAt);
        builder.Property(a => a.AssignedBy);
        builder.Property(a => a.AssignedAt);

        // Instant booking fields
        builder.Property(a => a.RoomId);
        builder.Property(a => a.RoomNumber).HasMaxLength(25);
        builder.Property(a => a.GuestName).HasMaxLength(200);
        builder.Property(a => a.GuestPhone).HasMaxLength(50);
        builder.Property(a => a.GuestEmail).HasMaxLength(320);
        builder.Property(a => a.IsWalkIn).IsRequired();

        builder.HasIndex(a => a.TenantId);
        builder.HasIndex(a => new { a.TenantId, a.TherapistId, a.StartUtc });
        builder.HasIndex(a => new { a.TenantId, a.GuestSessionId, a.StartUtc });
        builder.HasIndex(a => new { a.TenantId, a.HotelId, a.StartUtc, a.Status });
        builder.HasIndex(a => new { a.TenantId, a.Status, a.StartUtc });
        builder.HasIndex(a => new { a.TenantId, a.RoomId, a.StartUtc });

        builder.HasOne(a => a.Treatment)
            .WithMany(t => t.Appointments)
            .HasForeignKey(a => a.TreatmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Therapist)
            .WithMany(t => t.Appointments)
            .HasForeignKey(a => a.TherapistId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
