using RoomixOS.Domain.Common;
using RoomixOS.Domain.Hotels.Enums;

namespace RoomixOS.Domain.Hotels.Entities;

/// <summary>
/// Represents an individual hotel/property within a hotel group
/// </summary>
public class Hotel : BaseTenantEntity
{
    /// <summary>
    /// Reference to the hotel group/chain this hotel belongs to
    /// </summary>
    public new required Guid TenantId { get; set; }

    /// <summary>
    /// Hotel name (e.g., "Grand Hotel San Francisco")
    /// </summary>
    public required string Name { get; set; } = string.Empty;

    /// <summary>
    /// Hotel description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Hotel code/identifier (unique within tenant, e.g., "GHSF")
    /// </summary>
    public required string Code { get; set; } = string.Empty;

    /// <summary>
    /// Hotel type (Hotel, Resort, Motel, etc.)
    /// </summary>
    public required HotelType Type { get; set; }

    /// <summary>
    /// Hotel star rating (1-5)
    /// </summary>
    public required int StarRating { get; set; } = 3;

    /// <summary>
    /// Hotel status (Active, Inactive, Maintenance, etc.)
    /// </summary>
    public required HotelStatus Status { get; set; } = HotelStatus.Draft;

    /// <summary>
    /// Whether the hotel is currently operational
    /// </summary>
    public required bool IsActive { get; set; } = false;

    // Address Information
    /// <summary>
    /// Hotel address line 1
    /// </summary>
    public required string AddressLine1 { get; set; } = string.Empty;

    /// <summary>
    /// Hotel address line 2 (optional)
    /// </summary>
    public string? AddressLine2 { get; set; }

    /// <summary>
    /// City where hotel is located
    /// </summary>
    public required string City { get; set; } = string.Empty;

    /// <summary>
    /// State/Province where hotel is located
    /// </summary>
    public required string State { get; set; } = string.Empty;

    /// <summary>
    /// Country where hotel is located
    /// </summary>
    public required string Country { get; set; } = string.Empty;

    /// <summary>
    /// Postal/ZIP code
    /// </summary>
    public required string PostalCode { get; set; } = string.Empty;

    /// <summary>
    /// Latitude for GPS coordinates
    /// </summary>
    public decimal? Latitude { get; set; }

    /// <summary>
    /// Longitude for GPS coordinates
    /// </summary>
    public decimal? Longitude { get; set; }

    // Contact Information
    /// <summary>
    /// Hotel primary phone number
    /// </summary>
    public required string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Hotel secondary phone number
    /// </summary>
    public string? Phone2 { get; set; }

    /// <summary>
    /// Hotel email address
    /// </summary>
    public required string Email { get; set; } = string.Empty;

    /// <summary>
    /// Hotel website URL
    /// </summary>
    public string? Website { get; set; }

    // Operational Details
    /// <summary>
    /// Check-in time
    /// </summary>
    public required TimeOnly CheckInTime { get; set; } = new TimeOnly(12, 0); // 12:00 PM / noon

    /// <summary>
    /// Check-out time
    /// </summary>
    public required TimeOnly CheckOutTime { get; set; } = new TimeOnly(11, 0); // 11:00 AM

    /// <summary>
    /// Primary currency used by the hotel
    /// </summary>
    public required string Currency { get; set; } = "USD";

    /// <summary>
    /// Time zone identifier (e.g., "America/New_York")
    /// </summary>
    public required string TimeZone { get; set; } = string.Empty;

    /// <summary>
    /// Available service departments (bitmask)
    /// </summary>
    public required ServiceDepartments Services { get; set; } = ServiceDepartments.Restaurant;

    // Manager Information
    /// <summary>
    /// Hotel manager name
    /// </summary>
    public string? ManagerName { get; set; }

    /// <summary>
    /// Hotel manager email
    /// </summary>
    public string? ManagerEmail { get; set; }

    /// <summary>
    /// Hotel manager phone
    /// </summary>
    public string? ManagerPhone { get; set; }

    // Audit Information
    /// <summary>
    /// Hotel activation date
    /// </summary>
    public DateTime? ActivatedAt { get; set; }

    // Image Asset References
    /// <summary>
    /// Hotel logo asset ID (references Assets table)
    /// </summary>
    public Guid? LogoAssetId { get; set; }

    /// <summary>
    /// Hotel background image asset ID for guest check-in interface
    /// </summary>
    public Guid? BackgroundAssetId { get; set; }

    // Navigation Properties
    /// <summary>
    /// Collection of rooms in this hotel
    /// </summary>
    public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
}
