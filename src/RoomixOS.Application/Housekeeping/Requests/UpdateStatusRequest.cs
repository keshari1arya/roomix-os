using RoomixOS.Domain.Housekeeping.Enums;

namespace RoomixOS.Application.Housekeeping.Requests;

/// <summary>
/// Request DTO for updating housekeeping request status
/// </summary>
public class UpdateStatusRequest
{
    public RequestStatus NewStatus { get; set; }
}

