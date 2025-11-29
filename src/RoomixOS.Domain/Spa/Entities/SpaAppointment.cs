using RoomixOS.Domain.Common;
using RoomixOS.Domain.Spa.Enums;

namespace RoomixOS.Domain.Spa.Entities;

/// <summary>
/// Represents a booked spa appointment
/// </summary>
public class SpaAppointment : BaseTenantEntity
{
    public Guid HotelId { get; set; }

    public Guid? GuestSessionId { get; set; } // No cross-schema FK

    public Guid? RoomId { get; set; }
    public string? RoomNumber { get; set; }
    public string? GuestName { get; set; }
    public string? GuestPhone { get; set; }
    public string? GuestEmail { get; set; }
    public bool IsWalkIn { get; set; }

    public Guid TreatmentId { get; set; }
    public Guid? TherapistId { get; set; }

    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }

    /// <summary>
    /// Effective session duration in minutes (may differ from treatment default)
    /// </summary>
    public int SessionDurationMinutes { get; set; }

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

    public GenderPreference GenderPreference { get; set; } = GenderPreference.NoPreference;

    public string? CustomizationNotes { get; set; }

    public Guid CreatedByUserId { get; set; }

    /// <summary>
    /// Rating (1-5 stars) provided by guest after completion
    /// </summary>
    public int? Rating { get; set; }

    /// <summary>
    /// Text review provided by guest after completion
    /// </summary>
    public string? Review { get; set; }

    /// <summary>
    /// Timestamp when the appointment was rated
    /// </summary>
    public DateTime? RatedAt { get; set; }

    /// <summary>
    /// User ID who assigned this appointment to the therapist
    /// </summary>
    public Guid? AssignedBy { get; set; }

    /// <summary>
    /// Timestamp when the appointment was assigned to the therapist
    /// </summary>
    public DateTime? AssignedAt { get; set; }

    // Navigation (module-local only)
    public virtual SpaTreatment Treatment { get; set; } = null!;
    public virtual Therapist Therapist { get; set; } = null!;
}
