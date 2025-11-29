using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Application.Hotels.Response;

/// <summary>
/// Response for hotel guest information
/// </summary>
public class HotelGuestResponse
{
    /// <summary>
    /// Guest ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Guest's first name
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Guest's last name
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Guest's email address
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Guest's phone number
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Hotel ID
    /// </summary>
    public Guid HotelId { get; set; }

    /// <summary>
    /// Room ID
    /// </summary>
    public Guid RoomId { get; set; }

    /// <summary>
    /// Room number
    /// </summary>
    public string RoomNumber { get; set; } = string.Empty;

    /// <summary>
    /// Check-in date
    /// </summary>
    public DateTime CheckInDate { get; set; }

    /// <summary>
    /// Check-out date
    /// </summary>
    public DateTime CheckOutDate { get; set; }

    /// <summary>
    /// Number of guests
    /// </summary>
    public int GuestCount { get; set; }

    /// <summary>
    /// Special preferences
    /// </summary>
    public string? SpecialPreferences { get; set; }

    /// <summary>
    /// Special requests
    /// </summary>
    public string? SpecialRequests { get; set; }

    /// <summary>
    /// Guest status
    /// </summary>
    public GuestStatus Status { get; set; }

    /// <summary>
    /// Whether the guest is checked in
    /// </summary>
    public bool IsCheckedIn { get; set; }

    /// <summary>
    /// Check-in PIN code
    /// </summary>
    public string CheckinPin { get; set; } = string.Empty;

    /// <summary>
    /// When the guest was created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// When the guest was last updated
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}
