namespace RoomixOS.Application.Laundry.Response;

/// <summary>
/// Response for assignable laundry staff members
/// </summary>
public sealed class AssignableLaundryStaffResponse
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

