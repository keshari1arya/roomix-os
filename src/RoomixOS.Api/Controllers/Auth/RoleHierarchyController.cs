using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Api.Extensions;
using RoomixOS.Infrastructure.Authorization;

namespace RoomixOS.Api.Controllers.Auth;

/// <summary>
/// Controller for role hierarchy and management operations
/// </summary>
[ApiController]
[Route("api/role-hierarchy")]
[Authorize]
[Produces("application/json")]
public class RoleHierarchyController : ControllerBase
{
    private readonly IRoleHierarchyService _roleHierarchyService;
    private readonly IRoleManagementService _roleManagementService;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ILogger<RoleHierarchyController> _logger;

    public RoleHierarchyController(
        IRoleHierarchyService roleHierarchyService,
        IRoleManagementService roleManagementService,
        ICurrentUserContext currentUserContext,
        ILogger<RoleHierarchyController> logger)
    {
        _roleHierarchyService = roleHierarchyService;
        _roleManagementService = roleManagementService;
        _currentUserContext = currentUserContext;
        _logger = logger;
    }

    /// <summary>
    /// Get roles that the current user can manage based on hierarchy
    /// </summary>
    /// <param name="userId">User ID (defaults to current user if not provided)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of manageable roles</returns>
    [HttpGet("manageable")]
    [RequirePermission("Roles", "View")]
    [ProducesResponseType(typeof(List<RoleResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<RoleResponse>>> GetManageableRoles(
        [FromQuery] Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting manageable roles for user: {UserId}", userId ?? _currentUserContext.UserId);
        
        // Use provided userId or fall back to current user
        var targetUserId = userId ?? _currentUserContext.UserId;
        
        var result = await _roleHierarchyService.GetUserManageableRolesAsync(targetUserId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get roles within a specific department
    /// </summary>
    /// <param name="departmentId">Department ID</param>
    /// <param name="includeInactive">Include inactive roles</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of roles in the department</returns>
    [HttpGet("department/{departmentId:guid}")]
    [RequirePermission("Roles", "View")]
    [ProducesResponseType(typeof(List<RoleSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<RoleSummaryResponse>>> GetRolesByDepartment(
        Guid departmentId,
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting roles for department: {DepartmentId}, includeInactive: {IncludeInactive}",
            departmentId, includeInactive);

        var result = await _roleManagementService.GetRolesByDepartmentAsync(departmentId, includeInactive, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get hotel-level roles (roles not tied to specific departments)
    /// </summary>
    /// <param name="hotelId">Hotel ID (optional)</param>
    /// <param name="includeInactive">Include inactive roles</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of hotel-level roles</returns>
    [HttpGet("hotel-level")]
    [RequirePermission("Roles", "View")]
    [ProducesResponseType(typeof(List<RoleSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<RoleSummaryResponse>>> GetHotelLevelRoles(
        [FromQuery] Guid? hotelId = null,
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting hotel-level roles for hotel: {HotelId}, includeInactive: {IncludeInactive}",
            hotelId, includeInactive);

        var result = await _roleManagementService.GetHotelLevelRolesAsync(hotelId, includeInactive, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Check if a role can manage another role based on hierarchy
    /// </summary>
    /// <param name="managerRoleId">Manager role ID</param>
    /// <param name="targetRoleId">Target role ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Boolean indicating if manager role can manage target role</returns>
    [HttpGet("can-manage/{managerRoleId:guid}/{targetRoleId:guid}")]
    [RequirePermission("Roles", "View")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<bool>> CanRoleManageRole(
        Guid managerRoleId,
        Guid targetRoleId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Checking if role {ManagerRoleId} can manage role {TargetRoleId}", 
            managerRoleId, targetRoleId);

        var result = await _roleHierarchyService.CanManageRoleAsync(managerRoleId, targetRoleId, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Check if a user can manage a specific role based on their hierarchy level
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="targetRoleId">Target role ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Boolean indicating if user can manage the target role</returns>
    [HttpGet("user-can-manage/{userId:guid}/{targetRoleId:guid}")]
    [RequirePermission("Roles", "View")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<bool>> CanUserManageRole(
        Guid userId,
        Guid targetRoleId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Checking if user {UserId} can manage role {TargetRoleId}", 
            userId, targetRoleId);

        var result = await _roleHierarchyService.CanUserManageRoleAsync(userId, targetRoleId, cancellationToken: cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get the hierarchy level of a role
    /// </summary>
    /// <param name="roleId">Role ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Hierarchy level of the role</returns>
    [HttpGet("hierarchy-level/{roleId:guid}")]
    [RequirePermission("Roles", "View")]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<int?>> GetRoleHierarchyLevel(
        Guid roleId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting hierarchy level for role: {RoleId}", roleId);

        var hierarchyLevel = await _roleHierarchyService.GetRoleHierarchyLevelAsync(roleId, cancellationToken);
        
        if (hierarchyLevel.HasValue)
        {
            return Ok(hierarchyLevel.Value);
        }
        
        return NotFound("Role not found or hierarchy level not available");
    }

    /// <summary>
    /// Get the hierarchy level of the current user's highest role
    /// </summary>
    /// <param name="userId">User ID (defaults to current user if not provided)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>User's hierarchy level</returns>
    [HttpGet("user-hierarchy-level")]
    [RequirePermission("Roles", "View")]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<int>> GetUserHierarchyLevel(
        [FromQuery] Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        var targetUserId = userId ?? _currentUserContext.UserId;
        
        _logger.LogInformation("Getting hierarchy level for user: {UserId}", targetUserId);

        var result = await _roleHierarchyService.GetUserHierarchyLevelAsync(targetUserId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Validate a role assignment operation
    /// </summary>
    /// <param name="managerId">Manager user ID</param>
    /// <param name="targetUserId">Target user ID</param>
    /// <param name="roleId">Role ID to assign</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Boolean indicating if the assignment is valid</returns>
    [HttpPost("validate-assignment")]
    [RequirePermission("Roles", "View")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<bool>> ValidateRoleAssignment(
        [FromQuery] Guid managerId,
        [FromQuery] Guid targetUserId,
        [FromQuery] Guid roleId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Validating role assignment: Manager {ManagerId}, Target User {TargetUserId}, Role {RoleId}", 
            managerId, targetUserId, roleId);

        var result = await _roleHierarchyService.ValidateRoleAssignmentAsync(managerId, targetUserId, roleId, cancellationToken);
        return result.ToActionResult();
    }
}