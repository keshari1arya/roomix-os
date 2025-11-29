using RoomixOS.Domain.Common;
using RoomixOS.Domain.Hotels.Enums;

namespace RoomixOS.Domain.Hotels.Entities;

/// <summary>
/// Represents a room/suite within a hotel
/// </summary>
public class Room : BaseTenantEntity
{
    /// <summary>
    /// Reference to the hotel this room belongs to
    /// </summary>
    public Guid HotelId { get; set; }
    
    /// <summary>
    /// Room number (e.g., "101", "1A", "Presidential Suite")
    /// </summary>
    public string Number { get; set; } = string.Empty;
    
    /// <summary>
    /// Room type/category
    /// </summary>
    public RoomType Type { get; set; } = RoomType.Standard;
    
    /// <summary>
    /// Room amenities as flags (can have multiple amenities)
    /// </summary>
    public RoomAmenity AmenitiesFlags { get; set; } = RoomAmenity.None;
    
    /// <summary>
    /// Floor number where the room is located
    /// </summary>
    public int Floor { get; set; } = 1;
    
    /// <summary>
    /// Room description
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Maximum occupancy (number of guests)
    /// </summary>
    public int MaxOccupancy { get; set; } = 2;
    
    /// <summary>
    /// Number of bedrooms
    /// </summary>
    public int BedroomCount { get; set; } = 1;
    
    /// <summary>
    /// Number of bathrooms
    /// </summary>
    public int BathroomCount { get; set; } = 1;
    
    /// <summary>
    /// Room size in square meters
    /// </summary>
    public decimal? SizeSquareMeters { get; set; }
    
    /// <summary>
    /// Base room rate per night
    /// </summary>
    public decimal BaseRate { get; set; } = 0;
    
    /// <summary>
    /// Currency for the base rate
    /// </summary>
    public string Currency { get; set; } = "USD";
    
    /// <summary>
    /// Current room status
    /// </summary>
    public RoomStatus Status { get; set; } = RoomStatus.Available;
    
    /// <summary>
    /// Whether the room is currently active/bookable
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Unique QR code for this room (used for guest access)
    /// </summary>
    public string QRCode { get; set; } = string.Empty;
    
    /// <summary>
    /// Current guest PIN (if occupied)
    /// </summary>
    public string? GuestPIN { get; set; }
    
    /// <summary>
    /// PIN expiry time (for security)
    /// </summary>
    public DateTime? PINExpiresAt { get; set; }
    
    /// <summary>
    /// Room amenities/features (for additional custom amenities not in enum)
    /// </summary>
    public string CustomAmenities { get; set; } = string.Empty;
    
    /// <summary>
    /// Housekeeping priority level (1-5, where 5 is highest priority)
    /// </summary>
    public int HousekeepingPriority { get; set; } = 1;
    
    /// <summary>
    /// Whether this room requires special maintenance attention
    /// </summary>
    public bool RequiresMaintenanceAttention { get; set; } = false;
    
    /// <summary>
    /// Last maintenance date
    /// </summary>
    public DateTime? LastMaintenanceAt { get; set; }
    
    /// <summary>
    /// Special notes or instructions for this room
    /// </summary>
    public string Notes { get; set; } = string.Empty;
    
    /// <summary>
    /// Last cleaning/housekeeping date
    /// </summary>
    public DateTime? LastCleanedAt { get; set; }
    
    /// <summary>
    /// Current guest check-in date (if occupied)
    /// </summary>
    public DateTime? CurrentCheckIn { get; set; }
    
    /// <summary>
    /// Current guest check-out date (if occupied)
    /// </summary>
    public DateTime? CurrentCheckOut { get; set; }
    
    /// <summary>
    /// Navigation property to hotel
    /// </summary>
    public virtual Hotel Hotel { get; set; } = null!;
}

