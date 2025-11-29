namespace RoomixOS.Application.Auth.Response;

/// <summary>
/// Response model for role lists
/// </summary>
public sealed record RolesListResponse
{
    /// <summary>
    /// List of roles
    /// </summary>
    public required List<RoleSummaryResponse> Roles { get; init; }

    /// <summary>
    /// Total number of roles returned
    /// </summary>
    public int TotalCount { get; init; }
}
