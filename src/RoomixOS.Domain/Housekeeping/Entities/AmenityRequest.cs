using RoomixOS.Domain.Common;
using RoomixOS.Domain.Housekeeping.Enums;

namespace RoomixOS.Domain.Housekeeping.Entities;

/// <summary>
/// Amenity restocking request with specific item tracking
/// This tracks items guests request for their room (towels, toiletries, bedding, etc.)
/// Staff see requested items and mark them as delivered
/// </summary>
public class AmenityRequest : BaseTenantEntity
{

    /// <summary>
    /// Reference to the base housekeeping request
    /// </summary>
    public Guid HousekeepingRequestId { get; set; }
    public HousekeepingRequest? HousekeepingRequest { get; set; }

    public Guid RoomId { get; set; }

    /// <summary>
    /// Specific items requested by guest (comma-separated values)
    /// Examples: "Bath Towel, Pool Towel, Shampoo, Toilet Paper"
    /// Items can be selected from predefined chips or entered as custom text
    /// </summary>
    public string RequestedItems { get; set; } = string.Empty;

    /// <summary>
    /// Items actually delivered by staff (comma-separated values)
    /// </summary>
    public string? DeliveredItems { get; set; }

    /// <summary>
    /// Special instructions or notes
    /// </summary>
    public string? Notes { get; set; }
}

