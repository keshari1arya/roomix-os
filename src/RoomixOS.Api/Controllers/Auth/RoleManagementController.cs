using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Api.Extensions;
using RoomixOS.Infrastructure.Authorization;
using System.ComponentModel.DataAnnotations;

namespace RoomixOS.Api.Controllers.Auth;

/// <summary>
/// Controller for comprehensive role management operations
/// </summary>
[ApiController]
[Route("api/roles")]
[Authorize]
[Produces("application/json")]
public class RoleManagementController : ControllerBase
{
    private readonly IRoleManagementService _roleManagementService;
    private readonly ILogger<RoleManagementController> _logger;

    public RoleManagementController(
        IRoleManagementService roleManagementService,
        ILogger<RoleManagementController> logger)
    {
        _roleManagementService = roleManagementService;
        _logger = logger;
    }

    /// <summary>
    /// Get a list of roles with optional filtering
    /// </summary>
    /// <param name="search">Search term to filter roles by name or description</param>
    /// <param name="hotelId">Filter by hotel ID</param>
    /// <param name="isActive">Filter by active status</param>
    /// <param name="includeSystemRoles">Include system roles in results</param>
    /// <param name="sortBy">Sort field (Name, CreatedAt, IsActive)</param>
    /// <param name="sortDirection">Sort direction (asc/desc)</param>
    /// <returns>List of roles</returns>
    [HttpGet]
    [RequirePermission("Roles", "View")]
    [ProducesResponseType(typeof(RolesListResponse), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<RolesListResponse>> GetRoles(
        [FromQuery] string? search = null,
        [FromQuery] Guid? hotelId = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] bool includeSystemRoles = true,
        [FromQuery] string sortBy = "Name",
        [FromQuery] string sortDirection = "asc")
    {
        var request = new GetRolesRequest
        {
            Search = search,
            HotelId = hotelId,
            IsActive = isActive,
            IncludeSystemRoles = includeSystemRoles,
            SortBy = sortBy,
            SortDirection = sortDirection
        };

        var result = await _roleManagementService.GetRolesAsync(request);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get detailed information about a specific role
    /// </summary>
    /// <param name="id">Role ID</param>
    /// <returns>Role details with permissions</returns>
    [HttpGet("{id:guid}")]
    [RequirePermission("Roles", "View")]
    [ProducesResponseType(typeof(RoleDetailResponse), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<RoleDetailResponse>> GetRole(Guid id)
    {
        var result = await _roleManagementService.GetRoleByIdAsync(id);
        return result.ToActionResult();
    }

    /// <summary>
    /// Create a new role
    /// </summary>
    /// <param name="request">Role creation details</param>
    /// <returns>Created role details</returns>
    [HttpPost]
    [RequirePermission("Roles", "Create")]
    [ProducesResponseType(typeof(RoleDetailResponse), 201)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<RoleDetailResponse>> CreateRole([FromBody] CreateRoleRequest request)
    {
        var result = await _roleManagementService.CreateRoleAsync(request);

        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetRole), new { id = result.Value!.Id }, result.Value);
        }

        return result.ToActionResult();
    }

    /// <summary>
    /// Update an existing role
    /// </summary>
    /// <param name="id">Role ID to update</param>
    /// <param name="request">Updated role information</param>
    /// <returns>Updated role details</returns>
    [HttpPut("{id:guid}")]
    [RequirePermission("Roles", "Update")]
    [ProducesResponseType(typeof(RoleDetailResponse), 200)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<RoleDetailResponse>> UpdateRole(Guid id, [FromBody] UpdateRoleRequest request)
    {
        var result = await _roleManagementService.UpdateRoleAsync(id, request);
        return result.ToActionResult();
    }

    /// <summary>
    /// Delete a role
    /// </summary>
    /// <param name="id">Role ID to delete</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id:guid}")]
    [RequirePermission("Roles", "Delete")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> DeleteRole(Guid id)
    {
        var result = await _roleManagementService.DeleteRoleAsync(id);
        return result.ToActionResult();
    }

    /// <summary>
    /// Assign permissions to a role
    /// </summary>
    /// <param name="id">Role ID</param>
    /// <param name="request">Permission assignment details</param>
    /// <returns>Updated role details</returns>
    [HttpPost("{id:guid}/permissions")]
    [RequirePermission("Roles", "ManagePermissions")]
    [ProducesResponseType(typeof(RoleDetailResponse), 200)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<RoleDetailResponse>> AssignPermissionsToRole(
        Guid id,
        [FromBody] AssignPermissionsToRoleRequest request)
    {
        var result = await _roleManagementService.AssignPermissionsToRoleAsync(id, request);
        return result.ToActionResult();
    }

    /// <summary>
    /// Remove permissions from a role
    /// </summary>
    /// <param name="id">Role ID</param>
    /// <param name="permissionIds">Permission IDs to remove</param>
    /// <returns>Updated role details</returns>
    [HttpDelete("{id:guid}/permissions")]
    [RequirePermission("Roles", "ManagePermissions")]
    [ProducesResponseType(typeof(RoleDetailResponse), 200)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<RoleDetailResponse>> RemovePermissionsFromRole(
        Guid id,
        [FromBody, Required] List<Guid> permissionIds)
    {
        var result = await _roleManagementService.RemovePermissionsFromRoleAsync(id, permissionIds);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get users with a specific role
    /// </summary>
    /// <param name="id">Role ID</param>
    /// <returns>Role and users information</returns>
    [HttpGet("{id:guid}/users")]
    [RequirePermission("Roles", "View")]
    [ProducesResponseType(typeof(RoleUsersResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<RoleUsersResponse>> GetRoleUsers(Guid id)
    {
        var result = await _roleManagementService.GetRoleUsersAsync(id);
        return result.ToActionResult();
    }

    /// <summary>
    /// Assign a role to multiple users (bulk operation)
    /// </summary>
    /// <param name="request">Bulk assignment details</param>
    /// <returns>Number of users assigned</returns>
    [HttpPost("bulk-assign")]
    [RequirePermission("Users", "ManageRoles")]
    [ProducesResponseType(typeof(BulkOperationResponse), 200)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<BulkOperationResponse>> BulkAssignRoleToUsers([FromBody] BulkRoleAssignmentRequest request)
    {
        var result = await _roleManagementService.BulkAssignRoleToUsersAsync(request);

        if (result.IsSuccess)
        {
            var response = new BulkOperationResponse
            {
                Message = $"Role assigned to {result.Value} users successfully.",
                ProcessedCount = result.Value,
                RequestedCount = request.UserIds.Count
            };
            return Ok(response);
        }
        return BadRequest(result.Error);
    }

    /// <summary>
    /// Remove a role from multiple users (bulk operation)
    /// </summary>
    /// <param name="roleId">Role ID to remove</param>
    /// <param name="userIds">User IDs to remove role from</param>
    /// <returns>Number of users updated</returns>
    [HttpDelete("{roleId:guid}/users/bulk-remove")]
    [RequirePermission("Users", "ManageRoles")]
    [ProducesResponseType(typeof(BulkOperationResponse), 200)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<BulkOperationResponse>> BulkRemoveRoleFromUsers(
        Guid roleId,
        [FromBody, Required] List<Guid> userIds)
    {
        var result = await _roleManagementService.BulkRemoveRoleFromUsersAsync(roleId, userIds);

        if (result.IsSuccess)
        {
            var response = new BulkOperationResponse
            {
                Message = $"Role removed from {result.Value} users successfully.",
                ProcessedCount = result.Value,
                RequestedCount = userIds.Count
            };
            return Ok(response);
        }

        return BadRequest(result.Error);
    }

    /// <summary>
    /// Get all permissions available for assignment
    /// </summary>
    /// <returns>List of all permissions</returns>
    [HttpGet("permissions/available")]
    [RequirePermission("Permissions", "View")]
    [ProducesResponseType(typeof(List<PermissionSummaryResponse>), 200)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<List<PermissionSummaryResponse>>> GetAvailablePermissions()
    {
        var result = await _roleManagementService.GetAvailablePermissionsAsync();
        return result.ToActionResult();
    }

    /// <summary>
    /// Get permissions grouped by resource
    /// </summary>
    /// <returns>Permissions grouped by resource</returns>
    [HttpGet("permissions/grouped")]
    [RequirePermission("Permissions", "View")]
    [ProducesResponseType(typeof(Dictionary<string, List<PermissionSummaryResponse>>), 200)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<Dictionary<string, List<PermissionSummaryResponse>>>> GetPermissionsGroupedByResource()
    {
        var result = await _roleManagementService.GetPermissionsGroupedByResourceAsync();
        return result.ToActionResult();
    }

    /// <summary>
    /// Check if a role name already exists
    /// </summary>
    /// <param name="name">Role name to check</param>
    /// <param name="excludeRoleId">Role ID to exclude from check (for updates)</param>
    /// <param name="hotelId">Hotel ID to check within (null for system-wide roles)</param>
    /// <returns>True if name exists</returns>
    [HttpGet("check-name")]
    [RequirePermission("Roles", "View")]
    [ProducesResponseType(typeof(RoleNameCheckResponse), 200)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<RoleNameCheckResponse>> CheckRoleName(
        [FromQuery, Required] string name,
        [FromQuery] Guid? excludeRoleId = null,
        [FromQuery] Guid? hotelId = null)
    {
        var result = await _roleManagementService.RoleNameExistsAsync(name, excludeRoleId, hotelId);

        if (result.IsSuccess)
        {
            var response = new RoleNameCheckResponse
            {
                Name = name,
                Exists = result.Value,
                Message = result.Value ? "Role name already exists in the specified scope." : "Role name is available."
            };
            return Ok(response);
        }

        return BadRequest(result.Error);
    }

    /// <summary>
    /// Get all roles without pagination (for client-side pagination) - Backward compatibility endpoint
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of all roles</returns>
    [HttpGet("all")]
    [RequirePermission("Roles", "View")]
    [ProducesResponseType(typeof(IEnumerable<RoleSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<RoleSummaryResponse>>> GetAllRoles(
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting all roles without pagination");

        var request = new GetRolesRequest
        {
            // No filters, get all roles
            IncludeSystemRoles = true,
            SortBy = "Name",
            SortDirection = "asc"
        };

        var result = await _roleManagementService.GetRolesAsync(request, cancellationToken);

        if (result.IsSuccess)
        {
            return Ok(result.Value!.Roles);
        }

        return BadRequest(result.Error);
    }

    /// <summary>
    /// Get role by name - Backward compatibility endpoint
    /// </summary>
    /// <param name="name">Role name</param>
    /// <param name="hotelId">Hotel ID (optional)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Role information</returns>
    [HttpGet("by-name/{name}")]
    [RequirePermission("Roles", "View")]
    [ProducesResponseType(typeof(RoleDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RoleDetailResponse>> GetRoleByName(
        string name,
        [FromQuery] Guid? hotelId = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting role by name: {RoleName}, HotelId: {HotelId}", name, hotelId);

        // Use search functionality to find role by name
        var request = new GetRolesRequest
        {
            Search = name,
            HotelId = hotelId,
            IncludeSystemRoles = true
        };

        var rolesResult = await _roleManagementService.GetRolesAsync(request, cancellationToken);

        if (!rolesResult.IsSuccess)
        {
            return BadRequest(rolesResult.Error);
        }

        // Find exact name match
        var role = rolesResult.Value!.Roles.FirstOrDefault(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (role == null)
        {
            return NotFound($"Role with name '{name}' not found");
        }

        // Get detailed role information
        var detailResult = await _roleManagementService.GetRoleByIdAsync(role.Id, cancellationToken);
        return detailResult.ToActionResult();
    }

    /// <summary>
    /// Assign single permission to role - Backward compatibility endpoint
    /// </summary>
    /// <param name="id">Role ID</param>
    /// <param name="permissionId">Permission ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success response</returns>
    [HttpPost("{id:guid}/permissions/{permissionId:guid}")]
    [RequirePermission("Roles", "ManagePermissions")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> AssignPermission(
        Guid id,
        Guid permissionId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Assigning permission {PermissionId} to role {RoleId}", permissionId, id);

        var request = new AssignPermissionsToRoleRequest
        {
            PermissionIds = new List<Guid> { permissionId }
        };

        var result = await _roleManagementService.AssignPermissionsToRoleAsync(id, request, cancellationToken);

        if (result.IsSuccess)
        {
            return NoContent();
        }

        return BadRequest(result.Error);
    }

    /// <summary>
    /// Remove single permission from role - Backward compatibility endpoint
    /// </summary>
    /// <param name="id">Role ID</param>
    /// <param name="permissionId">Permission ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success response</returns>
    [HttpDelete("{id:guid}/permissions/{permissionId:guid}")]
    [RequirePermission("Roles", "ManagePermissions")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> RemovePermission(
        Guid id,
        Guid permissionId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Removing permission {PermissionId} from role {RoleId}", permissionId, id);

        var permissionIds = new List<Guid> { permissionId };
        var result = await _roleManagementService.RemovePermissionsFromRoleAsync(id, permissionIds, cancellationToken);

        if (result.IsSuccess)
        {
            return NoContent();
        }

        return BadRequest(result.Error);
    }

    /// <summary>
    /// Get role's permissions - Backward compatibility endpoint
    /// </summary>
    /// <param name="id">Role ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of role's permissions</returns>
    [HttpGet("{id:guid}/permissions")]
    [RequirePermission("Roles", "View")]
    [ProducesResponseType(typeof(IEnumerable<PermissionSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<PermissionSummaryResponse>>> GetRolePermissions(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting permissions for role: {RoleId}", id);

        var result = await _roleManagementService.GetRoleByIdAsync(id, cancellationToken);

        if (result.IsSuccess)
        {
            return Ok(result.Value!.Permissions);
        }

        return BadRequest(result.Error);
    }

    /// <summary>
    /// Get all available permissions - Backward compatibility endpoint
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of all permissions</returns>
    [HttpGet("permissions")]
    [RequirePermission("Permissions", "View")]
    [ProducesResponseType(typeof(IEnumerable<PermissionSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<PermissionSummaryResponse>>> GetAllPermissions(
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting all available permissions");

        var result = await _roleManagementService.GetAvailablePermissionsAsync(cancellationToken);

        if (result.IsSuccess)
        {
            return Ok(result.Value!);
        }

        return BadRequest(result.Error);
    }

}
