namespace RoomixOS.Application.Auth.Response;

/// <summary>
/// Response model for users with a specific role
/// </summary>
public sealed record RoleUsersResponse
{
    /// <summary>
    /// Role information
    /// </summary>
    public required RoleSummaryResponse Role { get; init; }

    /// <summary>
    /// List of users with this role
    /// </summary>
    public required List<UserSummaryResponse> Users { get; init; }

    /// <summary>
    /// Total number of users with this role
    /// </summary>
    public int TotalUserCount { get; init; }
}
