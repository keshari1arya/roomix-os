namespace RoomixOS.Domain.Laundry.Enums;

/// <summary>
/// Processing stages for laundry items
/// </summary>
public enum ProcessingStage
{
    /// <summary>
    /// Items received at laundry facility
    /// </summary>
    Received = 1,

    /// <summary>
    /// Items washed
    /// </summary>
    Washed = 2,

    /// <summary>
    /// Items dried
    /// </summary>
    Dried = 3,

    /// <summary>
    /// Items ironed
    /// </summary>
    Ironed = 4,

    /// <summary>
    /// Items folded
    /// </summary>
    Folded = 5,

    /// <summary>
    /// Quality check completed
    /// </summary>
    QualityChecked = 6,

    /// <summary>
    /// Items packaged for delivery
    /// </summary>
    Packaged = 7
}

