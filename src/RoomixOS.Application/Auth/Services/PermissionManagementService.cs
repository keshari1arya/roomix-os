using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Application.Common;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Auth.Entities;

namespace RoomixOS.Application.Auth.Services;

/// <summary>
/// Service for comprehensive permission management operations (CRUD only - no validation logic)
/// </summary>
public class PermissionManagementService : IPermissionManagementService
{
    private readonly IAuthReadDbContext _authReadContext;
    private readonly IAuthWriteDbContext _authWriteContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ILogger<PermissionManagementService> _logger;

    public PermissionManagementService(
        IAuthReadDbContext authReadContext,
        IAuthWriteDbContext authWriteContext,
        ICurrentUserContext currentUserContext,
        ILogger<PermissionManagementService> logger)
    {
        _authReadContext = authReadContext;
        _authWriteContext = authWriteContext;
        _currentUserContext = currentUserContext;
        _logger = logger;
    }

    public async Task<Result<PermissionDetailResponse>> GetPermissionByIdAsync(Guid permissionId, CancellationToken cancellationToken = default)
    {
        var permission = await _authReadContext.Permissions
            .Include(p => p.RolePermissions)
            .Where(p => p.Id == permissionId)
            .Select(p => new PermissionDetailResponse
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Resource = p.Resource,
                Action = p.Action,
                RoleCount = p.RolePermissions.Count(),
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (permission == null)
        {
            return Result<PermissionDetailResponse>.NotFound("Permission not found");
        }

        return Result<PermissionDetailResponse>.Success(permission);
    }

    public async Task<Result<PermissionDetailResponse>> CreatePermissionAsync(CreatePermissionRequest request, CancellationToken cancellationToken = default)
    {
        // Check if permission name already exists
        var nameExistsResult = await PermissionNameExistsAsync(request.Name, null, cancellationToken);
        if (nameExistsResult.IsSuccess && nameExistsResult.Value)
        {
            return Result<PermissionDetailResponse>.Conflict($"Permission with name '{request.Name}' already exists.");
        }

        // Check if resource.action combination already exists
        var resourceActionExistsResult = await PermissionResourceActionExistsAsync(request.Resource, request.Action, null, cancellationToken);
        if (resourceActionExistsResult.IsSuccess && resourceActionExistsResult.Value)
        {
            return Result<PermissionDetailResponse>.Conflict($"Permission with resource '{request.Resource}' and action '{request.Action}' already exists.");
        }

        // Create new permission
        var permission = new Permission
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Resource = request.Resource,
            Action = request.Action,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _currentUserContext.UserId
        };

        await _authWriteContext.Permissions.AddAsync(permission, cancellationToken);
        await _authWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Permission {PermissionName} created successfully with ID {PermissionId}", request.Name, permission.Id);

        // Return the created permission details
        var permissionResult = await GetPermissionByIdAsync(permission.Id, cancellationToken);
        if (!permissionResult.IsSuccess)
        {
            return Result<PermissionDetailResponse>.Failure("Failed to retrieve created permission");
        }

        return permissionResult;
    }

    public async Task<Result<PermissionDetailResponse>> UpdatePermissionAsync(Guid permissionId, UpdatePermissionRequest request, CancellationToken cancellationToken = default)
    {
        var permission = await _authWriteContext.Permissions
            .FirstOrDefaultAsync(p => p.Id == permissionId, cancellationToken);

        if (permission == null)
        {
            return Result<PermissionDetailResponse>.NotFound("Permission not found");
        }

        // Check if new name conflicts with existing permissions
        if (permission.Name != request.Name)
        {
            var nameExistsResult = await PermissionNameExistsAsync(request.Name, permissionId, cancellationToken);
            if (nameExistsResult.IsSuccess && nameExistsResult.Value)
            {
                return Result<PermissionDetailResponse>.Conflict($"Permission with name '{request.Name}' already exists.");
            }
        }

        // Check if new resource.action combination conflicts with existing permissions
        if (permission.Resource != request.Resource || permission.Action != request.Action)
        {
            var resourceActionExistsResult = await PermissionResourceActionExistsAsync(request.Resource, request.Action, permissionId, cancellationToken);
            if (resourceActionExistsResult.IsSuccess && resourceActionExistsResult.Value)
            {
                return Result<PermissionDetailResponse>.Conflict($"Permission with resource '{request.Resource}' and action '{request.Action}' already exists.");
            }
        }

        // Update permission properties
        permission.Name = request.Name;
        permission.Description = request.Description;
        permission.Resource = request.Resource;
        permission.Action = request.Action;
        permission.UpdatedAt = DateTime.UtcNow;
        permission.UpdatedBy = _currentUserContext.UserId;

        await _authWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Permission {PermissionId} updated successfully", permissionId);

        return await GetPermissionByIdAsync(permissionId, cancellationToken);
    }

    public async Task<Result> DeletePermissionAsync(Guid permissionId, CancellationToken cancellationToken = default)
    {
        // Only System Administrator can delete permissions permanently
        if (!_currentUserContext.HasRole(RoleNames.SystemAdministrator))
        {
            _logger.LogWarning("User {UserId} attempted to delete permission {PermissionId} but is not a System Administrator", 
                _currentUserContext.UserId, permissionId);
            return Result.Forbidden("Only System Administrators can delete permissions.");
        }

        var permission = await _authWriteContext.Permissions
            .Include(p => p.RolePermissions)
            .FirstOrDefaultAsync(p => p.Id == permissionId, cancellationToken);

        if (permission == null)
        {
            return Result.NotFound("Permission not found");
        }

        // Check if permission is assigned to roles
        if (permission.RolePermissions.Any())
        {
            return Result.Conflict("Cannot delete permission that is assigned to roles. Remove all role assignments first.");
        }

        // Hard delete - permanently remove from database
        _authWriteContext.Permissions.Remove(permission);
        await _authWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Permission {PermissionId} permanently deleted by System Administrator {UserId}", 
            permissionId, _currentUserContext.UserId);

        return Result.NoContent();
    }

    public async Task<Result<bool>> PermissionNameExistsAsync(string name, Guid? excludePermissionId = null, CancellationToken cancellationToken = default)
    {
        var query = _authReadContext.Permissions
            .Where(p => p.Name.ToLower() == name.ToLower());

        if (excludePermissionId.HasValue)
        {
            query = query.Where(p => p.Id != excludePermissionId.Value);
        }

        var exists = await query.AnyAsync(cancellationToken);
        return Result<bool>.Success(exists);
    }

    public async Task<Result<bool>> PermissionResourceActionExistsAsync(string resource, string action, Guid? excludePermissionId = null, CancellationToken cancellationToken = default)
    {
        var query = _authReadContext.Permissions
            .Where(p => p.Resource.ToLower() == resource.ToLower() && p.Action.ToLower() == action.ToLower());

        if (excludePermissionId.HasValue)
        {
            query = query.Where(p => p.Id != excludePermissionId.Value);
        }

        var exists = await query.AnyAsync(cancellationToken);
        return Result<bool>.Success(exists);
    }
}

