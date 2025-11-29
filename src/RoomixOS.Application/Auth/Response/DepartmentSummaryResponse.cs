namespace RoomixOS.Application.Auth.Response;

/// <summary>
/// Response model for department summary (used in lists)
/// </summary>
public sealed record DepartmentSummaryResponse
{
    /// <summary>Department ID</summary>
    public required Guid Id { get; init; }

    /// <summary>Department name</summary>
    public required string Name { get; init; }

    /// <summary>Display name</summary>
    public required string DisplayName { get; init; }

    /// <summary>Department category</summary>
    public required string Category { get; init; }

    /// <summary>Icon name</summary>
    public string? Icon { get; init; }

    /// <summary>Color code</summary>
    public string? Color { get; init; }

    /// <summary>Whether active</summary>
    public bool IsActive { get; init; }

    /// <summary>Whether operational</summary>
    public bool IsOperationalDepartment { get; init; }

    /// <summary>Display order</summary>
    public int DisplayOrder { get; init; }

    /// <summary>Role count</summary>
    public int RoleCount { get; init; }

    /// <summary>Active role count</summary>
    public int ActiveRoleCount { get; init; }

    /// <summary>Creation date</summary>
    public required DateTime CreatedAt { get; init; }
}
