using RoomixOS.Domain.Common;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Domain.Restaurant.Entities;

/// <summary>
/// Comprehensive event log for all restaurant-related activities
/// Enables detailed analytics, audit trails, and performance tracking
/// </summary>
public class RestaurantEvent : BaseTenantEntity
{
    // Context - identifies what the event relates to
    public Guid HotelId { get; set; }
    public Guid? RestaurantId { get; set; }
    public Guid? OrderId { get; set; }
    public Guid? MenuId { get; set; }
    public Guid? MenuItemId { get; set; }

    // Event Classification
    public RestaurantEventType EventType { get; set; }

    /// <summary>
    /// High-level category: Order, Menu, Inventory, Staff, Feedback, System
    /// </summary>
    public string EventCategory { get; set; } = string.Empty;

    /// <summary>
    /// Specific action: Created, Updated, StatusChanged, etc.
    /// </summary>
    public string EventAction { get; set; } = string.Empty;

    // Timing
    public DateTime EventTimestamp { get; set; } = DateTime.UtcNow;

    // Actor - who performed the action
    public Guid? StaffId { get; set; }
    public Guid? GuestId { get; set; }

    /// <summary>
    /// Role of the actor: Kitchen, Delivery, Guest, Manager, System
    /// </summary>
    public string? ActorRole { get; set; }

    // Event Data - flexible JSON storage for event-specific details
    /// <summary>
    /// JSON object containing event-specific data
    /// </summary>
    public string? EventData { get; set; }

    /// <summary>
    /// Previous value for change tracking (JSON or string)
    /// </summary>
    public string? PreviousValue { get; set; }

    /// <summary>
    /// New value for change tracking (JSON or string)
    /// </summary>
    public string? NewValue { get; set; }

    // Performance Metrics - calculated at event time
    /// <summary>
    /// Duration in seconds since previous milestone (for order events)
    /// </summary>
    public int? DurationSeconds { get; set; }

    /// <summary>
    /// Additional metadata as JSON for extensibility
    /// </summary>
    public string? Metadata { get; set; }

    // Optional description for human-readable logging
    public string? Description { get; set; }

    // Navigation properties (optional, may not always be loaded)
    public virtual Restaurant? Restaurant { get; set; }
    public virtual RestaurantOrder? Order { get; set; }
    public virtual Menu? Menu { get; set; }
    public virtual MenuItem? MenuItem { get; set; }
}
