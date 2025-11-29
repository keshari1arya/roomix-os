using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Application.GuestExperience.Response;

/// <summary>
/// Response containing guest login session information
/// </summary>
public class GuestLoginSessionResponse
{
    public Guid Id { get; set; }
    public Guid GuestId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime LastAccessedAt { get; set; }
    public SessionStatus Status { get; set; }
    public string? DeviceType { get; set; }
    public int ServiceRequestCount { get; set; }
    public bool IsActive { get; set; }
    public bool IsTerminated { get; set; }
    public string? TerminationReason { get; set; }
}
