using RoomixOS.Domain.Hotels.Enums;

namespace RoomixOS.Application.Hotels.Response;

/// <summary>
/// Response DTO for hotel information
/// </summary>
public sealed record HotelResponse
{
    /// <summary>Hotel ID</summary>
    public required Guid Id { get; init; }

    /// <summary>Tenant ID that owns this hotel</summary>
    public required Guid TenantId { get; init; }

    /// <summary>Hotel name</summary>
    public required string Name { get; init; }

    /// <summary>Hotel description</summary>
    public string? Description { get; init; }

    /// <summary>Hotel code/identifier</summary>
    public required string Code { get; init; }

    /// <summary>Hotel type</summary>
    public required HotelType Type { get; init; }

    /// <summary>Hotel type as string</summary>
    public required string TypeName { get; init; }

    /// <summary>Star rating (1-5)</summary>
    public required int StarRating { get; init; }

    /// <summary>Hotel status</summary>
    public required HotelStatus Status { get; init; }

    /// <summary>Hotel status as string</summary>
    public required string StatusName { get; init; }

    /// <summary>Whether hotel is currently active</summary>
    public required bool IsActive { get; init; }

    // Address Information
    /// <summary>Full formatted address</summary>
    public required string FullAddress { get; init; }

    /// <summary>Address line 1</summary>
    public required string AddressLine1 { get; init; }

    /// <summary>Address line 2</summary>
    public string? AddressLine2 { get; init; }

    /// <summary>City</summary>
    public required string City { get; init; }

    /// <summary>State/Province</summary>
    public required string State { get; init; }

    /// <summary>Country</summary>
    public required string Country { get; init; }

    /// <summary>Postal/ZIP code</summary>
    public required string PostalCode { get; init; }

    /// <summary>Latitude</summary>
    public decimal? Latitude { get; init; }

    /// <summary>Longitude</summary>
    public decimal? Longitude { get; init; }

    // Contact Information
    /// <summary>Primary phone number</summary>
    public required string Phone { get; init; }

    /// <summary>Secondary phone number</summary>
    public string? Phone2 { get; init; }

    /// <summary>Email address</summary>
    public required string Email { get; init; }

    /// <summary>Website URL</summary>
    public string? Website { get; init; }

    // Operational Details
    /// <summary>Check-in time</summary>
    public required TimeOnly CheckInTime { get; init; }

    /// <summary>Check-in time formatted as string</summary>
    public required string CheckInTimeFormatted { get; init; }

    /// <summary>Check-out time</summary>
    public required TimeOnly CheckOutTime { get; init; }

    /// <summary>Check-out time formatted as string</summary>
    public required string CheckOutTimeFormatted { get; init; }

    /// <summary>Currency used at this hotel</summary>
    public required string Currency { get; init; }

    /// <summary>Time zone</summary>
    public required string TimeZone { get; init; }

    /// <summary>Available services as a bitmask</summary>
    public required ServiceDepartments Services { get; init; }

    /// <summary>Available services as a list of strings</summary>
    public required List<string> ServicesList { get; init; }

    // Manager Information
    /// <summary>Hotel manager name</summary>
    public string? ManagerName { get; init; }

    /// <summary>Hotel manager email</summary>
    public string? ManagerEmail { get; init; }

    /// <summary>Hotel manager phone</summary>
    public string? ManagerPhone { get; init; }

    // Statistics
    /// <summary>Total number of rooms</summary>
    public int TotalRooms { get; init; }

    /// <summary>Number of available rooms</summary>
    public int AvailableRooms { get; init; }

    /// <summary>Number of occupied rooms</summary>
    public int OccupiedRooms { get; init; }

    /// <summary>Current occupancy percentage</summary>
    public decimal OccupancyRate { get; init; }

    // Asset Information
    /// <summary>Hotel logo asset ID</summary>
    public Guid? LogoAssetId { get; init; }
    
    /// <summary>Hotel background image asset ID</summary>
    public Guid? BackgroundAssetId { get; init; }
    
    /// <summary>Hotel logo URL (presigned)</summary>
    public string? LogoUrl { get; init; }
    
    /// <summary>Hotel background image URL (presigned)</summary>
    public string? BackgroundUrl { get; init; }

    // Audit Information
    /// <summary>When the hotel was created</summary>
    public required DateTime CreatedAt { get; init; }

    /// <summary>When the hotel was last updated</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>When the hotel was activated</summary>
    public DateTime? ActivatedAt { get; init; }

    /// <summary>Who created this hotel</summary>
    public Guid? CreatedBy { get; init; }

    /// <summary>Who last updated this hotel</summary>
    public Guid? UpdatedBy { get; init; }
}
