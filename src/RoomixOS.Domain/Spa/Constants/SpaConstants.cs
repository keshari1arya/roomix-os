namespace RoomixOS.Domain.Spa.Constants;

/// <summary>
/// System-wide constants for Spa module.
/// These values serve as defaults when hotel-specific settings are not configured.
/// </summary>
public static class SpaConstants
{
    /// <summary>
    /// Default booking lead time in hours (fallback if hotel setting not configured).
    /// Minimum hours before appointment start time that bookings are allowed.
    /// </summary>
    public const int BookingLeadTimeHours = 2;

    /// <summary>
    /// Default cancellation window in hours (fallback if hotel setting not configured).
    /// Minimum hours before appointment start time that cancellations are allowed.
    /// </summary>
    public const int CancellationWindowHours = 24;

    /// <summary>
    /// Default slot duration in minutes for time slot generation.
    /// </summary>
    public const int DefaultSlotDurationMinutes = 60;

    /// <summary>
    /// Therapist availability slot duration in minutes for availability checks.
    /// </summary>
    public const int TherapistAvailabilitySlotMinutes = 30;

    /// <summary>
    /// Slot alignment interval in minutes. All spa appointment slots must start at intervals divisible by this value.
    /// For example, if set to 15, slots can only start at :00, :15, :30, or :45 minutes past the hour.
    /// </summary>
    public const int SlotAlignmentMinutes = 15;

    /// <summary>
    /// Maximum slot duration in minutes (3 hours).
    /// Treatments cannot exceed this duration.
    /// </summary>
    public const int MaxSlotDurationMinutes = 180;

    /// <summary>
    /// Minimum session duration in minutes.
    /// </summary>
    public const int MinSessionDurationMinutes = 60;

    /// <summary>
    /// Asset URL expiration time in minutes for presigned URLs.
    /// </summary>
    public const int AssetUrlExpirationMinutes = 240;

    /// <summary>
    /// Default maximum concurrent therapists (fallback if hotel setting not configured).
    /// </summary>
    public const int DefaultMaxTherapists = 4;

    /// <summary>
    /// Minimum allowed value for max therapists setting.
    /// </summary>
    public const int MinMaxTherapists = 1;

    /// <summary>
    /// Maximum allowed value for max therapists setting.
    /// </summary>
    public const int MaxMaxTherapists = 100;

    /// <summary>
    /// Minimum allowed booking lead time in hours.
    /// </summary>
    public const int MinBookingLeadTimeHours = 1;

    /// <summary>
    /// Maximum allowed booking lead time in hours (7 days).
    /// </summary>
    public const int MaxBookingLeadTimeHours = 168;

    /// <summary>
    /// Minimum allowed cancellation window in hours (0 = same-day cancellation allowed).
    /// </summary>
    public const int MinCancellationWindowHours = 0;

    /// <summary>
    /// Maximum allowed cancellation window in hours (7 days).
    /// </summary>
    public const int MaxCancellationWindowHours = 168;
}

