namespace RoomixOS.Domain.Laundry.Enums;

/// <summary>
/// Status of a laundry request through the processing pipeline
/// </summary>
public enum LaundryRequestStatus
{
    /// <summary>
    /// Request created and pending scheduling
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Pickup scheduled
    /// </summary>
    Scheduled = 2,

    /// <summary>
    /// Items picked up from room
    /// </summary>
    PickedUp = 3,

    /// <summary>
    /// Items in processing (wash/dry/iron)
    /// </summary>
    InProgress = 4,

    /// <summary>
    /// Processing complete, ready for delivery
    /// </summary>
    ReadyForDelivery = 5,

    /// <summary>
    /// Out for delivery to room
    /// </summary>
    OutForDelivery = 6,

    /// <summary>
    /// Delivered to guest
    /// </summary>
    Delivered = 7,

    /// <summary>
    /// Request cancelled
    /// </summary>
    Cancelled = 8
}

