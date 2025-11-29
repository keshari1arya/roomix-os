namespace RoomixOS.Domain.Restaurant.Enums;

/// <summary>
/// Overall lifecycle status of a restaurant order
/// Extended to support role-based delivery management
/// </summary>
public enum OrderStatus
{
    Pending = 1,
    Accepted = 2,
    Preparing = 3,
    Ready = 4,
    PickedUp = 5,        // NEW - Order picked up by delivery personnel
    OutForDelivery = 6,  // NEW - Order is being delivered to guest
    Delivered = 7,       // EXISTING - Final delivery status (moved from 4 to 6)
    Rejected = 8,        // EXISTING - Moved from 5 to 7
    Cancelled = 9        // EXISTING - Moved from 6 to 8
}



