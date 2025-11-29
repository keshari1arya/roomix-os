using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.Spa.Entities;

/// <summary>
/// Defines working hours for a therapist per day
/// </summary>
public class TherapistSchedule : BaseTenantEntity
{
    public Guid HotelId { get; set; }
    public Guid TherapistId { get; set; }

    public DayOfWeek DayOfWeek { get; set; }

    public TimeOnly StartTimeUtc { get; set; }
    public TimeOnly EndTimeUtc { get; set; }

    /// <summary>
    /// Optional serialized breaks or blackout periods for the day (JSON)
    /// </summary>
    public string? Breaks { get; set; }

    // Navigation
    public virtual Therapist Therapist { get; set; } = null!;
}
