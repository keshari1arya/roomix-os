using RoomixOS.Domain.Auth.Entities;

namespace RoomixOS.Domain.Auth.Services;

/// <summary>
/// Service interface for managing department operations
/// Provides methods for department CRUD and relationship management
/// </summary>
public interface IDepartmentService
{
    /// <summary>
    /// Gets all active departments
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of active departments</returns>
    Task<IEnumerable<Department>> GetAllActiveDepartmentsAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets a department by ID
    /// </summary>
    /// <param name="departmentId">Department ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Department if found, null otherwise</returns>
    Task<Department?> GetDepartmentByIdAsync(Guid departmentId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets a department by name
    /// </summary>
    /// <param name="departmentName">Department name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Department if found, null otherwise</returns>
    Task<Department?> GetDepartmentByNameAsync(string departmentName, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets all roles belonging to a specific department
    /// </summary>
    /// <param name="departmentId">Department ID</param>
    /// <param name="includeInactive">Whether to include inactive roles</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of roles in the department</returns>
    Task<IEnumerable<Role>> GetDepartmentRolesAsync(Guid departmentId, bool includeInactive = false, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets the department for a specific role
    /// </summary>
    /// <param name="roleId">Role ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Department if role belongs to a department, null for hotel-level roles</returns>
    Task<Department?> GetRoleDepartmentAsync(Guid roleId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Checks if two roles belong to the same department
    /// </summary>
    /// <param name="roleId1">First role ID</param>
    /// <param name="roleId2">Second role ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if roles belong to same department, false otherwise</returns>
    Task<bool> AreRolesInSameDepartmentAsync(Guid roleId1, Guid roleId2, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Checks if a role belongs to a specific department
    /// </summary>
    /// <param name="roleId">Role ID</param>
    /// <param name="departmentId">Department ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if role belongs to the department, false otherwise</returns>
    Task<bool> IsRoleInDepartmentAsync(Guid roleId, Guid departmentId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Checks if a role is a hotel-level role (not assigned to any department)
    /// </summary>
    /// <param name="roleId">Role ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if role is hotel-level, false if departmental</returns>
    Task<bool> IsHotelLevelRoleAsync(Guid roleId, CancellationToken cancellationToken = default);
}