using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Api.Extensions;
using RoomixOS.Infrastructure.Authorization;

namespace RoomixOS.Api.Controllers.Auth;

/// <summary>
/// Controller for comprehensive permission management operations
/// </summary>
[ApiController]
[Route("api/permissions")]
[Authorize]
[Produces("application/json")]
public class PermissionManagementController : ControllerBase
{
    private readonly IPermissionManagementService _permissionManagementService;
    private readonly ILogger<PermissionManagementController> _logger;

    public PermissionManagementController(
        IPermissionManagementService permissionManagementService,
        ILogger<PermissionManagementController> logger)
    {
        _permissionManagementService = permissionManagementService;
        _logger = logger;
    }

    /// <summary>
    /// Get detailed information about a specific permission
    /// </summary>
    /// <param name="id">Permission ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Permission details</returns>
    [HttpGet("{id:guid}")]
    [RequirePermission("Permissions", "View")]
    [ProducesResponseType(typeof(PermissionDetailResponse), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<PermissionDetailResponse>> GetPermission(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await _permissionManagementService.GetPermissionByIdAsync(id, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Create a new permission
    /// </summary>
    /// <param name="request">Permission creation details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created permission details</returns>
    [HttpPost]
    [RequirePermission("Permissions", "Create")]
    [ProducesResponseType(typeof(PermissionDetailResponse), 201)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<PermissionDetailResponse>> CreatePermission(
        [FromBody] CreatePermissionRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _permissionManagementService.CreatePermissionAsync(request, cancellationToken);

        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetPermission), new { id = result.Value!.Id }, result.Value);
        }

        return result.ToActionResult();
    }

    /// <summary>
    /// Update an existing permission
    /// </summary>
    /// <param name="id">Permission ID to update</param>
    /// <param name="request">Updated permission information</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated permission details</returns>
    [HttpPut("{id:guid}")]
    [RequirePermission("Permissions", "Update")]
    [ProducesResponseType(typeof(PermissionDetailResponse), 200)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<PermissionDetailResponse>> UpdatePermission(
        Guid id,
        [FromBody] UpdatePermissionRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _permissionManagementService.UpdatePermissionAsync(id, request, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Delete a permission
    /// </summary>
    /// <param name="id">Permission ID to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id:guid}")]
    [RequirePermission("Permissions", "Delete")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> DeletePermission(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await _permissionManagementService.DeletePermissionAsync(id, cancellationToken);
        return result.ToActionResult();
    }
}

