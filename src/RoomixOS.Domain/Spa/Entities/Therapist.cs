using RoomixOS.Domain.Common;
using RoomixOS.Domain.Spa.Enums;

namespace RoomixOS.Domain.Spa.Entities;

/// <summary>
/// Represents a spa therapist
/// </summary>
public class Therapist : BaseTenantEntity
{
    public Guid HotelId { get; set; }

    /// <summary>
    /// Linked Auth User (no cross-module FK)
    /// </summary>
    public Guid UserId { get; set; }

    public string? Bio { get; set; }

    /// <summary>
    /// Specializations stored as JSON array of TherapistSpecialization values
    /// </summary>
    public string? Specializations { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Indicates if this therapist works remotely like inroom massages etc.
    /// </summary>
    public bool IsRemote { get; set; } = false;

    // Navigation
    public virtual ICollection<SpaAppointment> Appointments { get; set; } = new List<SpaAppointment>();
    public virtual ICollection<TherapistSchedule> Schedules { get; set; } = new List<TherapistSchedule>();
}
