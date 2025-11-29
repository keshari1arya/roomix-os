namespace RoomixOS.Domain.Housekeeping.Enums;

/// <summary>
/// Represents the type of cleaning task
/// </summary>
public enum CleaningType
{
    /// <summary>
    /// Standard daily cleaning
    /// </summary>
    Standard = 1,

    /// <summary>
    /// Deep cleaning service
    /// </summary>
    Deep = 2,

    /// <summary>
    /// Turn service (post-checkout preparation for next guest)
    /// </summary>
    Turn = 3,

    /// <summary>
    /// Checkout cleaning (immediate post-checkout)
    /// </summary>
    Checkout = 4
}

