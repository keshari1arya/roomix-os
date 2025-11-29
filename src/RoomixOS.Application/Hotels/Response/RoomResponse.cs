using RoomixOS.Domain.Hotels.Enums;
using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Application.Hotels.Response;

public class RoomResponse
{
    public Guid Id { get; set; }
    public Guid HotelId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public int Floor { get; set; }
    public RoomType Type { get; set; }
    public RoomStatus Status { get; set; }
    public decimal BaseRate { get; set; }
    public int MaxOccupancy { get; set; }
    public int Size { get; set; } // Room size in square feet/meters
    public string Description { get; set; } = string.Empty;
    public List<RoomAmenity> Amenities { get; set; } = new();
    public bool IsSmokingAllowed { get; set; }
    public bool HasBalcony { get; set; }
    public bool HasView { get; set; }
    public string? SpecialInstructions { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsActive { get; set; }
    
    // Hotel information
    public string HotelName { get; set; } = string.Empty;
    public string HotelCode { get; set; } = string.Empty;
    
    // QR Code Status (optional - null if no QR code exists)
    public QRCodeStatus? QRCodeStatus { get; set; }
    public DateTime? QRCodeGeneratedAt { get; set; }
}

