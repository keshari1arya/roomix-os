namespace RoomixOS.Application.Auth.Response;

/// <summary>
/// Response model for permission lists
/// </summary>
public sealed record PermissionsListResponse
{
    /// <summary>
    /// List of permissions
    /// </summary>
    public required List<PermissionSummaryResponse> Permissions { get; init; }

    /// <summary>
    /// Total number of permissions matching the filter
    /// </summary>
    public int TotalCount { get; init; }

    /// <summary>
    /// Current page number
    /// </summary>
    public int Page { get; init; }

    /// <summary>
    /// Page size
    /// </summary>
    public int PageSize { get; init; }

    /// <summary>
    /// Total number of pages
    /// </summary>
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

