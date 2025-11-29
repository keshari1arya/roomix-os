using System.Linq;
using RoomixOS.Application.Common.Abstractions;
using RoomixOS.Domain.Spa.Entities;

namespace RoomixOS.Application.Spa.Abstractions;

/// <summary>
/// Read-only database context interface for the Spa module
/// </summary>
public interface ISpaReadDbContext : IBaseReadDbContext
{
    IQueryable<SpaTreatment> SpaTreatments { get; }
    IQueryable<Therapist> Therapists { get; }
    IQueryable<SpaAppointment> SpaAppointments { get; }
    IQueryable<TherapistSchedule> TherapistSchedules { get; }
    IQueryable<SpaTreatmentVariant> SpaTreatmentVariants { get; }
    IQueryable<SpaAppointmentAssignment> SpaAppointmentAssignments { get; }
    IQueryable<SpaSettings> SpaSettings { get; }
    IQueryable<SpaDayCapacity> SpaDayCapacities { get; }
}
