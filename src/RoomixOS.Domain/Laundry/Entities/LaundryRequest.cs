using RoomixOS.Domain.Common;
using RoomixOS.Domain.Laundry.Enums;

namespace RoomixOS.Domain.Laundry.Entities;

/// <summary>
/// Base entity for laundry service requests
/// </summary>
public class LaundryRequest : BaseTenantEntity
{
    public Guid HotelId { get; set; }
    public Guid RoomId { get; set; }

    /// <summary>
    /// User ID who created the request (guest)
    /// </summary>
    public Guid? RequestedBy { get; set; }

    /// <summary>
    /// Type of laundry service requested
    /// </summary>
    public LaundryServiceType ServiceType { get; set; }

    /// <summary>
    /// Express service option selected
    /// </summary>
    public LaundryExpressOption ExpressOption { get; set; }

    /// <summary>
    /// Current status of the request
    /// </summary>
    public LaundryRequestStatus Status { get; set; } = LaundryRequestStatus.Pending;

    /// <summary>
    /// Scheduled pickup time (2-hour window)
    /// </summary>
    public DateTime? PickupScheduledFor { get; set; }

    /// <summary>
    /// Scheduled delivery time (2-hour window)
    /// </summary>
    public DateTime? DeliveryScheduledFor { get; set; }

    /// <summary>
    /// When items were actually picked up
    /// </summary>
    public DateTime? PickupCompletedAt { get; set; }

    /// <summary>
    /// When items were actually delivered
    /// </summary>
    public DateTime? DeliveryCompletedAt { get; set; }

    /// <summary>
    /// Staff member assigned to handle this request
    /// </summary>
    public Guid? AssignedToUserId { get; set; }

    /// <summary>
    /// Special care instructions for delicate items
    /// </summary>
    public string? SpecialCareInstructions { get; set; }

    /// <summary>
    /// Total number of items in this request
    /// </summary>
    public int TotalItems { get; set; }

    /// <summary>
    /// Total declared value of all items (for compensation purposes)
    /// </summary>
    public decimal DeclaredValue { get; set; }

    /// <summary>
    /// Guest signature for delivery confirmation (base64 image or text)
    /// </summary>
    public string? GuestSignature { get; set; }

    /// <summary>
    /// When guest signed for delivery
    /// </summary>
    public DateTime? GuestSignatureAt { get; set; }

    /// <summary>
    /// General notes for the request
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Navigation property for laundry items
    /// </summary>
    public virtual ICollection<LaundryItem> Items { get; set; } = new List<LaundryItem>();

    /// <summary>
    /// Navigation property for processing logs
    /// </summary>
    public virtual ICollection<LaundryProcessingLog> ProcessingLogs { get; set; } = new List<LaundryProcessingLog>();
}

