using RoomixOS.Domain.Common;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Domain.Restaurant.Entities;

/// <summary>
/// Represents a restaurant order placed by a guest at a specific restaurant within a hotel
/// </summary>
public class RestaurantOrder : BaseTenantEntity
{
    public Guid HotelId { get; set; }
    public Guid RestaurantId { get; set; }
    public Guid MenuId { get; set; }

    /// <summary>
    /// Order fulfillment type (RoomService, DineIn, Takeout)
    /// </summary>
    public OrderType OrderType { get; set; }

    /// <summary>
    /// Current status of the order
    /// </summary>
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    /// <summary>
    /// Optional integer priority (0=normal). Reserve enum for future.
    /// </summary>
    public int Priority { get; set; } = 0;

    /// <summary>
    /// Total order amount (tax inclusive for MVP)
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Optional currency code. UI may derive from hotel config.
    /// </summary>
    public string CurrencyCode { get; set; } = "USD";

    /// <summary>
    /// Free-form notes provided by guest or staff
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Aggregated prep time estimate (minutes)
    /// </summary>
    public int EstimatedPrepMinutes { get; set; }

    // Milestone timestamps
    public DateTime PlacedAt { get; set; } = DateTime.UtcNow;
    public DateTime? AcceptedAt { get; set; }
    public DateTime? ReadyAt { get; set; }
    public DateTime? DeliveredAt { get; set; }

    // Enhanced lifecycle timestamps for detailed analytics
    public DateTime? KitchenReceivedAt { get; set; }
    public DateTime? PreparationStartedAt { get; set; }
    public DateTime? PreparationCompletedAt { get; set; }
    public DateTime? PickedUpAt { get; set; }
    public DateTime? OutForDeliveryAt { get; set; }
    public DateTime? RejectedAt { get; set; }
    public DateTime? CancelledAt { get; set; }

    // Performance metrics (calculated in seconds)
    /// <summary>
    /// Time from order placed to kitchen received (in seconds)
    /// </summary>
    public int? KitchenWaitTimeSeconds { get; set; }

    /// <summary>
    /// Time from preparation started to completed (in seconds)
    /// </summary>
    public int? PreparationTimeSeconds { get; set; }

    /// <summary>
    /// Time from picked up to delivered (in seconds)
    /// </summary>
    public int? DeliveryTimeSeconds { get; set; }

    /// <summary>
    /// Total time from order placed to delivered (in seconds)
    /// </summary>
    public int? TotalFulfillmentTimeSeconds { get; set; }

    // Staff tracking
    /// <summary>
    /// Kitchen staff assigned to prepare this order
    /// </summary>
    public Guid? AssignedKitchenStaffId { get; set; }

    /// <summary>
    /// Delivery staff assigned to deliver this order
    /// </summary>
    public Guid? AssignedDeliveryStaffId { get; set; }

    // Guest reference
    /// <summary>
    /// Guest who placed this order
    /// </summary>
    public Guid? GuestId { get; set; }

    // Navigation properties (module-local only)
    public virtual Restaurant Restaurant { get; set; } = null!;
    public virtual Menu Menu { get; set; } = null!;
    public virtual ICollection<RestaurantOrderItem> Items { get; set; } = new List<RestaurantOrderItem>();
    public virtual ICollection<OrderStatusHistory> StatusHistory { get; set; } = new List<OrderStatusHistory>();
    public virtual ICollection<RestaurantEvent> Events { get; set; } = new List<RestaurantEvent>();
    public virtual RestaurantOrderFeedback? Feedback { get; set; }
}



