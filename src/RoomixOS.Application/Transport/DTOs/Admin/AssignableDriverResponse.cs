namespace RoomixOS.Application.Transport.DTOs.Admin;

/// <summary>
/// Response DTO for listing drivers available for assignment
/// </summary>
public sealed record AssignableDriverResponse
{
    /// <summary>
    /// User ID of the driver
    /// </summary>
    public required Guid UserId { get; init; }

    /// <summary>
    /// Full name of the driver
    /// </summary>
    public required string FullName { get; init; }

    /// <summary>
    /// Indicates if this is the current user (for "Assign to me" option)
    /// </summary>
    public required bool IsSelf { get; init; }

    /// <summary>
    /// Number of active assignments for this driver (optional)
    /// </summary>
    public int? ActiveAssignmentsCount { get; init; }
}
