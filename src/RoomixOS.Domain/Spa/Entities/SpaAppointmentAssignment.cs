using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.Spa.Entities;

/// <summary>
/// Tracks appointment assignment history when therapists claim appointments
/// </summary>
public class SpaAppointmentAssignment : BaseTenantEntity
{
    public Guid AppointmentId { get; set; }

    public Guid TherapistId { get; set; }

    /// <summary>
    /// User who assigned the appointment to the therapist
    /// </summary>
    public Guid AssignedByUserId { get; set; }

    /// <summary>
    /// Timestamp when the appointment was assigned
    /// </summary>
    public DateTime AssignedAt { get; set; }

    /// <summary>
    /// Timestamp when the appointment was unassigned (if applicable)
    /// </summary>
    public DateTime? UnassignedAt { get; set; }

    /// <summary>
    /// Status of the assignment (e.g., "Active", "Completed", "Cancelled")
    /// </summary>
    public string Status { get; set; } = "Active";

    // Navigation
    public virtual SpaAppointment Appointment { get; set; } = null!;
    public virtual Therapist Therapist { get; set; } = null!;
}


