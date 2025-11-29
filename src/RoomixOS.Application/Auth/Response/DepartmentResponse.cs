namespace RoomixOS.Application.Auth.Response;

/// <summary>
/// Response DTO for department information
/// </summary>
public sealed record DepartmentResponse
{
    /// <summary>Department ID</summary>
    public required Guid Id { get; init; }

    /// <summary>Department name (unique identifier)</summary>
    public required string Name { get; init; }

    /// <summary>Human-readable display name</summary>
    public required string DisplayName { get; init; }

    /// <summary>Department description</summary>
    public string? Description { get; init; }

    /// <summary>Department category</summary>
    public required string Category { get; init; }

    /// <summary>Icon name for UI</summary>
    public string? Icon { get; init; }

    /// <summary>Color code for UI</summary>
    public string? Color { get; init; }

    /// <summary>Whether department is active</summary>
    public bool IsActive { get; init; }

    /// <summary>Whether this is operational (vs administrative)</summary>
    public bool IsOperationalDepartment { get; init; }

    /// <summary>Whether requires special permissions</summary>
    public bool RequiresSpecialPermissions { get; init; }

    /// <summary>Display order for sorting</summary>
    public int DisplayOrder { get; init; }

    /// <summary>Number of roles in department</summary>
    public int RoleCount { get; init; }

    /// <summary>Number of active roles</summary>
    public int ActiveRoleCount { get; init; }

    /// <summary>Roles in this department</summary>
    public List<RoleSummaryResponse> Roles { get; init; } = [];

    /// <summary>When department was created</summary>
    public required DateTime CreatedAt { get; init; }

    /// <summary>When department was last updated</summary>
    public DateTime? UpdatedAt { get; init; }
}
