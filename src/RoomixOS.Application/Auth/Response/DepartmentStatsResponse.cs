namespace RoomixOS.Application.Auth.Response;

/// <summary>
/// Response model for department statistics
/// </summary>
public sealed record DepartmentStatsResponse
{
    /// <summary>Total departments</summary>
    public int TotalDepartments { get; init; }

    /// <summary>Active departments</summary>
    public int ActiveDepartments { get; init; }

    /// <summary>Inactive departments</summary>
    public int InactiveDepartments { get; init; }

    /// <summary>Administrative departments</summary>
    public int AdministrativeDepartments { get; init; }

    /// <summary>Operational departments</summary>
    public int OperationalDepartments { get; init; }

    /// <summary>Departments with special permissions</summary>
    public int DepartmentsWithSpecialPermissions { get; init; }

    /// <summary>Total roles</summary>
    public int TotalRoles { get; init; }

    /// <summary>Active roles</summary>
    public int ActiveRoles { get; init; }

    /// <summary>Hotel-level roles</summary>
    public int HotelLevelRoles { get; init; }

    /// <summary>Average roles per department</summary>
    public decimal AverageRolesPerDepartment { get; init; }

    /// <summary>Department with most roles</summary>
    public DepartmentSummaryResponse? MostActiveByRoles { get; init; }

    /// <summary>Department with fewest roles</summary>
    public DepartmentSummaryResponse? LeastActiveByRoles { get; init; }

    /// <summary>Statistics generation timestamp</summary>
    public DateTime GeneratedAt { get; init; } = DateTime.UtcNow;
}
