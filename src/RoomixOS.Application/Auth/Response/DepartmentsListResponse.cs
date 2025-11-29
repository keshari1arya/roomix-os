namespace RoomixOS.Application.Auth.Response;

/// <summary>
/// Response model for department lists
/// </summary>
public sealed record DepartmentsListResponse
{
    /// <summary>
    /// List of departments
    /// </summary>
    public required List<DepartmentSummaryResponse> Departments { get; init; }

    /// <summary>
    /// Total number of departments returned
    /// </summary>
    public int TotalCount { get; init; }

    /// <summary>
    /// Number of administrative departments
    /// </summary>
    public int AdministrativeCount { get; init; }

    /// <summary>
    /// Number of operational departments
    /// </summary>
    public int OperationalCount { get; init; }

    /// <summary>
    /// Number of active departments
    /// </summary>
    public int ActiveCount { get; init; }
}