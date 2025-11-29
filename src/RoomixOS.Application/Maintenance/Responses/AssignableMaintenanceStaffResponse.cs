namespace RoomixOS.Application.Maintenance.Responses;

/// <summary>
/// Response for assignable maintenance staff members
/// </summary>
public sealed class AssignableMaintenanceStaffResponse
{
    /// <summary>
    /// User ID of the staff member
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Full name of the staff member
    /// </summary>
    public string? FullName { get; set; }

    /// <summary>
    /// Whether this is the current user (for self-assignment)
    /// </summary>
    public bool IsSelf { get; set; }
}

