namespace RoomixOS.Application.Housekeeping.Requests;

/// <summary>
/// Request DTO for assigning staff to a housekeeping request
/// </summary>
public class AssignStaffRequest
{
    public Guid StaffUserId { get; set; }
}

