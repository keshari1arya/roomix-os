namespace RoomixOS.Domain.Restaurant.Enums;

/// <summary>
/// Comprehensive event types for restaurant analytics and audit logging
/// </summary>
public enum RestaurantEventType
{
    // Order Lifecycle (100-199)
    OrderPlaced = 100,
    OrderAccepted = 101,
    OrderRejected = 102,
    PreparationStarted = 103,
    PreparationCompleted = 104,
    OrderReady = 105,
    OrderPickedUp = 106,
    OrderOutForDelivery = 107,
    OrderDelivered = 108,
    OrderCancelled = 109,

    // Menu Management (200-299)
    MenuCreated = 200,
    MenuUpdated = 201,
    MenuActivated = 202,
    MenuDeactivated = 203,
    MenuDeleted = 204,
    MenuItemAdded = 210,
    MenuItemUpdated = 211,
    MenuItemPriceChanged = 212,
    MenuItemRemoved = 213,
    MenuItemOutOfStock = 214,
    MenuItemRestocked = 215,
    MenuItemAvailabilityChanged = 216,

    // Inventory (300-399)
    StockAdjusted = 300,
    LowStockAlert = 301,
    StockConsumed = 302,
    StockRestored = 303,
    StockWasted = 304,
    OutOfStockAlert = 305,

    // Staff Actions (400-499)
    StaffAssigned = 400,
    StaffUnassigned = 401,
    KitchenStaffAction = 402,
    DeliveryStaffAction = 403,

    // Guest Feedback (500-599)
    FeedbackSubmitted = 500,
    RatingGiven = 501,
    ComplaintLogged = 502,
    ReviewUpdated = 503,

    // System & Performance (600-699)
    PeakHourDetected = 600,
    DelayDetected = 601,
    SLABreached = 602,
    HighDemandAlert = 603,

    // Restaurant Management (700-799)
    RestaurantCreated = 700,
    RestaurantUpdated = 701,
    RestaurantActivated = 702,
    RestaurantDeactivated = 703,
    RestaurantDeleted = 704
}
