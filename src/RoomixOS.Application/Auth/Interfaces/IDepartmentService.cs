using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Application.Common;

namespace RoomixOS.Application.Auth.Interfaces;

/// <summary>
/// Service interface for department management operations
/// </summary>
public interface IDepartmentService
{
    /// <summary>
    /// Get list of departments with optional filtering
    /// </summary>
    /// <param name="request">Filter parameters</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of departments</returns>
    Task<Result<DepartmentsListResponse>> GetDepartmentsAsync(GetDepartmentsRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get detailed information about a specific department
    /// </summary>
    /// <param name="departmentId">Department ID</param>
    /// <param name="includeRoles">Include roles in response</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Department details with roles</returns>
    Task<Result<DepartmentResponse>> GetDepartmentByIdAsync(Guid departmentId, bool includeRoles = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get department by name
    /// </summary>
    /// <param name="departmentName">Department name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Department details</returns>
    Task<Result<DepartmentResponse>> GetDepartmentByNameAsync(string departmentName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a new department
    /// </summary>
    /// <param name="request">Department creation details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created department details</returns>
    Task<Result<DepartmentResponse>> CreateDepartmentAsync(CreateDepartmentRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Update an existing department
    /// </summary>
    /// <param name="departmentId">Department ID to update</param>
    /// <param name="request">Updated department information</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated department details</returns>
    Task<Result<DepartmentResponse>> UpdateDepartmentAsync(Guid departmentId, UpdateDepartmentRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete a department (only if no roles are assigned)
    /// </summary>
    /// <param name="departmentId">Department ID to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success flag</returns>
    Task<Result> DeleteDepartmentAsync(Guid departmentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if department name already exists
    /// </summary>
    /// <param name="name">Department name to check</param>
    /// <param name="excludeDepartmentId">Department ID to exclude from check (for updates)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if name exists</returns>
    Task<Result<bool>> DepartmentNameExistsAsync(string name, Guid? excludeDepartmentId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all active departments (simple list for dropdowns)
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of active departments</returns>
    Task<Result<List<DepartmentSummaryResponse>>> GetActiveDepartmentsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Get operational departments only
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of operational departments</returns>
    Task<Result<List<DepartmentSummaryResponse>>> GetOperationalDepartmentsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Get administrative departments only
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of administrative departments</returns>
    Task<Result<List<DepartmentSummaryResponse>>> GetAdministrativeDepartmentsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Get department statistics
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Department statistics</returns>
    Task<Result<DepartmentStatsResponse>> GetDepartmentStatsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Get roles for a specific department
    /// </summary>
    /// <param name="departmentId">Department ID</param>
    /// <param name="includeInactive">Include inactive roles</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of roles in department</returns>
    Task<Result<List<RoleSummaryResponse>>> GetDepartmentRolesAsync(Guid departmentId, bool includeInactive = false, CancellationToken cancellationToken = default);

    // ================================
    // DEPARTMENT-ROLE RELATIONSHIP MANAGEMENT
    // ================================

    /// <summary>
    /// Assign a role to a department
    /// </summary>
    /// <param name="roleId">Role ID</param>
    /// <param name="departmentId">Department ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success flag</returns>
    Task<Result> AssignRoleToDepartmentAsync(Guid roleId, Guid departmentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Remove a role from a department (make it hotel-level)
    /// </summary>
    /// <param name="roleId">Role ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success flag</returns>
    Task<Result> RemoveRoleFromDepartmentAsync(Guid roleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get department for a specific role
    /// </summary>
    /// <param name="roleId">Role ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Department information or null if hotel-level role</returns>
    Task<Result<DepartmentSummaryResponse?>> GetRoleDepartmentAsync(Guid roleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if roles belong to the same department
    /// </summary>
    /// <param name="roleId1">First role ID</param>
    /// <param name="roleId2">Second role ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if roles are in same department</returns>
    Task<Result<bool>> AreRolesInSameDepartmentAsync(Guid roleId1, Guid roleId2, CancellationToken cancellationToken = default);
}