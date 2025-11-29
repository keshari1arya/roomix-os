namespace RoomixOS.Domain.Laundry.Enums;

/// <summary>
/// Express service options for laundry
/// </summary>
public enum LaundryExpressOption
{
    /// <summary>
    /// Standard service (next day or later)
    /// </summary>
    Standard = 1,

    /// <summary>
    /// Two-hour express service (available 6 AM - 10 PM only)
    /// </summary>
    TwoHour = 2,

    /// <summary>
    /// Same-day service
    /// </summary>
    SameDay = 3,

    /// <summary>
    /// Next-day service
    /// </summary>
    NextDay = 4
}

