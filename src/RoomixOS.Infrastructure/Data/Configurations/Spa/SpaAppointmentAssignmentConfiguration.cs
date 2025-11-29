using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Spa.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Spa;

public class SpaAppointmentAssignmentConfiguration : IEntityTypeConfiguration<SpaAppointmentAssignment>
{
    public void Configure(EntityTypeBuilder<SpaAppointmentAssignment> builder)
    {
        builder.ToTable("SpaAppointmentAssignments", "spa");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.AppointmentId).IsRequired();
        builder.Property(a => a.TherapistId).IsRequired();
        builder.Property(a => a.AssignedByUserId).IsRequired();
        builder.Property(a => a.AssignedAt).IsRequired();
        builder.Property(a => a.UnassignedAt);
        builder.Property(a => a.Status).IsRequired().HasMaxLength(50).HasDefaultValue("Active");

        builder.HasIndex(a => a.TenantId);
        builder.HasIndex(a => new { a.TenantId, a.AppointmentId });
        builder.HasIndex(a => new { a.TenantId, a.TherapistId });
        builder.HasIndex(a => new { a.TenantId, a.AppointmentId, a.TherapistId });

        builder.HasOne(a => a.Appointment)
            .WithMany()
            .HasForeignKey(a => a.AppointmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Therapist)
            .WithMany()
            .HasForeignKey(a => a.TherapistId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}


