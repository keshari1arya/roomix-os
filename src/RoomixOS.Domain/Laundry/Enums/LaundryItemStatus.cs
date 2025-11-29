namespace RoomixOS.Domain.Laundry.Enums;

/// <summary>
/// Status of individual laundry items through processing
/// </summary>
public enum LaundryItemStatus
{
    /// <summary>
    /// Item pending processing
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Item received at laundry facility
    /// </summary>
    Received = 2,

    /// <summary>
    /// Item in wash cycle
    /// </summary>
    InWash = 3,

    /// <summary>
    /// Item in dry cycle
    /// </summary>
    InDry = 4,

    /// <summary>
    /// Item being ironed
    /// </summary>
    InIron = 5,

    /// <summary>
    /// Item folded and ready
    /// </summary>
    Folded = 6,

    /// <summary>
    /// Item quality checked
    /// </summary>
    QualityChecked = 7,

    /// <summary>
    /// Item packaged for delivery
    /// </summary>
    Packaged = 8,

    /// <summary>
    /// Item delivered to guest
    /// </summary>
    Delivered = 9,

    /// <summary>
    /// Item lost during processing
    /// </summary>
    Lost = 10,

    /// <summary>
    /// Item damaged during processing
    /// </summary>
    Damaged = 11
}

