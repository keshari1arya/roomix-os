using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Common.Abstractions;
using RoomixOS.Domain.Spa.Entities;

namespace RoomixOS.Application.Spa.Abstractions;

/// <summary>
/// Write database context interface for the Spa module
/// </summary>
public interface ISpaWriteDbContext : IBaseWriteDbContext
{
    DbSet<SpaTreatment> SpaTreatments { get; }
    DbSet<Therapist> Therapists { get; }
    DbSet<SpaAppointment> SpaAppointments { get; }
    DbSet<TherapistSchedule> TherapistSchedules { get; }
    DbSet<SpaTreatmentVariant> SpaTreatmentVariants { get; }
    DbSet<SpaAppointmentAssignment> SpaAppointmentAssignments { get; }
    DbSet<SpaSettings> SpaSettings { get; }
    DbSet<SpaDayCapacity> SpaDayCapacities { get; }
}
