namespace RoomixOS.Domain.Restaurant.Enums;

/// <summary>
/// Types of changes that can occur to menu entities
/// </summary>
public enum MenuChangeType
{
    Created = 1,
    Updated = 2,
    Deleted = 3,
    PriceChanged = 4,
    AvailabilityChanged = 5,
    StockChanged = 6,
    Activated = 7,
    Deactivated = 8
}
