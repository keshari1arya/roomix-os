using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Domain.Auth.Entities;

namespace RoomixOS.Application.Auth.Extensions;

/// <summary>
/// Extension methods for mapping between Department entities and DTOs
/// </summary>
public static class DepartmentMappingExtensions
{
    /// <summary>
    /// Converts Department entity to DepartmentResponse DTO
    /// </summary>
    public static DepartmentResponse ToResponse(this Department department, int roleCount = 0, int activeRoleCount = 0, List<RoleSummaryResponse>? roles = null)
    {
        return new DepartmentResponse
        {
            Id = department.Id,
            Name = department.Name,
            DisplayName = department.DisplayName,
            Description = department.Description,
            Category = department.Category,
            Icon = department.Icon,
            Color = department.Color,
            IsActive = department.IsActive,
            IsOperationalDepartment = department.IsOperationalDepartment,
            RequiresSpecialPermissions = department.RequiresSpecialPermissions,
            DisplayOrder = department.DisplayOrder,
            RoleCount = roleCount,
            ActiveRoleCount = activeRoleCount,
            Roles = roles ?? [],
            CreatedAt = department.CreatedAt,
            UpdatedAt = department.UpdatedAt
        };
    }

    /// <summary>
    /// Converts Department entity to DepartmentSummaryResponse DTO
    /// </summary>
    public static DepartmentSummaryResponse ToSummaryResponse(this Department department, int roleCount = 0, int activeRoleCount = 0)
    {
        return new DepartmentSummaryResponse
        {
            Id = department.Id,
            Name = department.Name,
            DisplayName = department.DisplayName,
            Category = department.Category,
            Icon = department.Icon,
            Color = department.Color,
            IsActive = department.IsActive,
            IsOperationalDepartment = department.IsOperationalDepartment,
            DisplayOrder = department.DisplayOrder,
            RoleCount = roleCount,
            ActiveRoleCount = activeRoleCount,
            CreatedAt = department.CreatedAt
        };
    }

    /// <summary>
    /// Converts CreateDepartmentRequest to Department entity
    /// </summary>
    public static Department ToEntity(this CreateDepartmentRequest request)
    {
        return new Department
        {
            Name = request.Name,
            DisplayName = request.DisplayName,
            Description = request.Description,
            Category = request.Category,
            Icon = request.Icon,
            Color = request.Color,
            IsActive = request.IsActive,
            IsOperationalDepartment = request.IsOperationalDepartment,
            RequiresSpecialPermissions = request.RequiresSpecialPermissions,
            DisplayOrder = request.DisplayOrder,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Updates Department entity from UpdateDepartmentRequest
    /// </summary>
    public static void UpdateFromRequest(this Department department, UpdateDepartmentRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.DisplayName))
            department.DisplayName = request.DisplayName;

        if (request.Description is not null)
            department.Description = request.Description;

        if (!string.IsNullOrWhiteSpace(request.Category))
            department.Category = request.Category;

        if (request.Icon is not null)
            department.Icon = request.Icon;

        if (request.Color is not null)
            department.Color = request.Color;

        if (request.IsOperationalDepartment.HasValue)
            department.IsOperationalDepartment = request.IsOperationalDepartment.Value;

        if (request.RequiresSpecialPermissions.HasValue)
            department.RequiresSpecialPermissions = request.RequiresSpecialPermissions.Value;

        if (request.DisplayOrder.HasValue)
            department.DisplayOrder = request.DisplayOrder.Value;

        if (request.IsActive.HasValue)
            department.IsActive = request.IsActive.Value;

        department.UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Converts list of Department entities to DepartmentSummaryResponse list
    /// </summary>
    public static IEnumerable<DepartmentSummaryResponse> ToSummaryResponseList(this IEnumerable<Department> departments)
    {
        return departments.Select(d => d.ToSummaryResponse());
    }

    /// <summary>
    /// Converts list of Department entities to DepartmentResponse list
    /// </summary>
    public static IEnumerable<DepartmentResponse> ToResponseList(this IEnumerable<Department> departments)
    {
        return departments.Select(d => d.ToResponse());
    }

    /// <summary>
    /// Creates a DepartmentsListResponse from departments with metadata
    /// </summary>
    public static DepartmentsListResponse ToListResponse(this IEnumerable<Department> departments)
    {
        var departmentList = departments.ToList();
        var summaryResponses = departmentList.ToSummaryResponseList().ToList();

        return new DepartmentsListResponse
        {
            Departments = summaryResponses,
            TotalCount = summaryResponses.Count,
            AdministrativeCount = summaryResponses.Count(d => d.Category.Equals("Administrative", StringComparison.OrdinalIgnoreCase)),
            OperationalCount = summaryResponses.Count(d => d.Category.Equals("Operational", StringComparison.OrdinalIgnoreCase)),
            ActiveCount = summaryResponses.Count(d => d.IsActive)
        };
    }
}