using System.ComponentModel.DataAnnotations;

namespace RoomixOS.Application.Hotels.Request;

/// <summary>
/// Represents a bulk QR code operation request.
/// </summary>
public class BulkQRCodeRequest
{
    /// <summary>
    /// Optional list of room IDs to target. When null or empty, the operation applies to all rooms in the hotel.
    /// </summary>
    public IReadOnlyCollection<Guid>? RoomIds { get; init; }

    /// <summary>
    /// Optional reason for regeneration/revocation operations.
    /// </summary>
    [MaxLength(500)]
    public string? Reason { get; init; }
}

