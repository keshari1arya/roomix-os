namespace RoomixOS.Application.Spa.Response;

/// <summary>
/// Unified DTO containing all Spa settings for a hotel.
/// </summary>
public sealed record SpaSettingsDto
{
    /// <summary>
    /// Default maximum concurrent therapists when no day-specific override exists.
    /// </summary>
    public int DefaultMaxTherapists { get; init; }

    /// <summary>
    /// Booking lead time in hours - minimum hours before appointment start time that bookings are allowed.
    /// </summary>
    public int BookingLeadTimeHours { get; init; }

    /// <summary>
    /// Cancellation window in hours - minimum hours before appointment start time that cancellations are allowed.
    /// </summary>
    public int CancellationWindowHours { get; init; }
}

