namespace RoomixOS.Application.Housekeeping.Responses;

public sealed class AssignableStaffResponse
{
    public Guid UserId { get; set; }
    public string? FullName { get; set; }
    public bool IsSelf { get; set; }
}


