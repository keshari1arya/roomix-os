using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Application.Common;
using RoomixOS.Application.Common.Extensions;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Auth.Entities;

namespace RoomixOS.Application.Auth.Services;

/// <summary>
/// Service for comprehensive role management operations (CRUD only - no validation logic)
/// </summary>
public class RoleManagementService : IRoleManagementService
{
    private readonly IAuthReadDbContext _authReadContext;
    private readonly IAuthWriteDbContext _authWriteContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ILogger<RoleManagementService> _logger;
    private readonly IRolePermissionCacheService? _cacheService;

    public RoleManagementService(
        IAuthReadDbContext authReadContext,
        IAuthWriteDbContext authWriteContext,
        ICurrentUserContext currentUserContext,
        ILogger<RoleManagementService> logger,
        IRolePermissionCacheService? cacheService = null)
    {
        _authReadContext = authReadContext;
        _authWriteContext = authWriteContext;
        _currentUserContext = currentUserContext;
        _logger = logger;
        _cacheService = cacheService; // Optional to avoid circular dependencies
    }


    public async Task<Result<RolesListResponse>> GetRolesAsync(GetRolesRequest request, CancellationToken cancellationToken = default)
    {
        var query = _authReadContext.Roles
            .Where(r => true);

        // Apply filters
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var searchTerm = request.Search.ToLower();
            query = query.Where(r => r.Name.ToLower().Contains(searchTerm) ||
                                   (r.Description != null && r.Description.ToLower().Contains(searchTerm)));
        }

        if (request.HotelId.HasValue)
        {
            query = query.Where(r => r.HotelId == request.HotelId.Value);
        }

        if (request.IsActive.HasValue)
        {
            query = query.Where(r => r.IsActive == request.IsActive.Value);
        }

        if (!request.IncludeSystemRoles)
        {
            query = query.Where(r => !r.IsSystemRole);
        }

        // Apply sorting
        query = request.SortBy.ToLower() switch
        {
            "name" => request.SortDirection.ToLower() == "desc"
                ? query.OrderByDescending(r => r.Name)
                : query.OrderBy(r => r.Name),
            "createdat" => request.SortDirection.ToLower() == "desc"
                ? query.OrderByDescending(r => r.CreatedAt)
                : query.OrderBy(r => r.CreatedAt),
            "isactive" => request.SortDirection.ToLower() == "desc"
                ? query.OrderByDescending(r => r.IsActive)
                : query.OrderBy(r => r.IsActive),
            _ => query.OrderBy(r => r.Name)
        };

        // Get all roles (no pagination)
        var roles = await query
            .Include(r => r.Department)
            .Select(r => new RoleSummaryResponse
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                HotelName = null, // TODO: Join with hotel table when implemented
                DepartmentId = r.DepartmentId,
                DepartmentName = r.Department != null ? r.Department.Name : null,
                DepartmentDisplayName = r.Department != null ? r.Department.DisplayName : null,
                HierarchyLevel = r.HierarchyLevel,
                Priority = r.Priority,
                IsActive = r.IsActive,
                IsSystemRole = r.IsSystemRole,
                UserCount = r.UserRoles.Count(),
                PermissionCount = r.RolePermissions.Count(),
                CreatedAt = r.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var response = new RolesListResponse
        {
            Roles = roles,
            TotalCount = roles.Count
        };

        return Result<RolesListResponse>.Success(response);
    }

    public async Task<Result<RoleDetailResponse>> GetRoleByIdAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        var role = await _authReadContext.Roles
            .Include(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .Include(r => r.UserRoles)
            .Where(r => r.Id == roleId)
            .Select(r => new RoleDetailResponse
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                HotelId = r.HotelId,
                HotelName = null, // TODO: Join with hotel table when implemented
                IsActive = r.IsActive,
                IsSystemRole = r.IsSystemRole,
                UserCount = r.UserRoles.Count(),
                Permissions = r.RolePermissions
                    .Select(rp => new PermissionSummaryResponse
                    {
                        Id = rp.Permission.Id,
                        Name = rp.Permission.Name,
                        Description = rp.Permission.Description,
                        Resource = rp.Permission.Resource,
                        Action = rp.Permission.Action
                    }).ToList(),
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (role == null)
        {
            return Result<RoleDetailResponse>.NotFound("Role not found");
        }

        return Result<RoleDetailResponse>.Success(role);
    }

    public async Task<Result<RoleDetailResponse>> CreateRoleAsync(CreateRoleRequest request, CancellationToken cancellationToken = default)
    {
        // Check if role name already exists
        var nameExistsResult = await RoleNameExistsAsync(request.Name, null, request.HotelId, cancellationToken);
        if (nameExistsResult.IsSuccess && nameExistsResult.Value)
        {
            return Result<RoleDetailResponse>.Conflict($"Role with name '{request.Name}' already exists in the specified scope.");
        }

        // Create new role
        var role = new Role
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            HotelId = request.HotelId,
            IsActive = request.IsActive,
            IsSystemRole = false,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _currentUserContext.UserId
        };

        await _authWriteContext.Roles.AddAsync(role, cancellationToken);

        // Assign permissions if provided
        if (request.PermissionIds.Any())
        {
            var validPermissions = await _authReadContext.Permissions
                .Where(p => request.PermissionIds.Contains(p.Id))
                .Select(p => p.Id)
                .ToListAsync(cancellationToken);

            foreach (var permissionId in validPermissions)
            {
                var rolePermission = new RolePermission
                {
                    Id = Guid.NewGuid(),
                    RoleId = role.Id,
                    PermissionId = permissionId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = _currentUserContext.UserId
                };

                await _authWriteContext.RolePermissions.AddAsync(rolePermission, cancellationToken);
            }
        }

        await _authWriteContext.SaveChangesAsync(cancellationToken);

        // Invalidate cache for newly created role if permissions were assigned
        if (request.PermissionIds.Any())
        {
            await InvalidateRoleCacheAsync(role.Name);
        }

        _logger.LogInformation("Role {RoleName} created successfully with ID {RoleId}", request.Name, role.Id);

        // Return the created role details
        var roleResult = await GetRoleByIdAsync(role.Id, cancellationToken);
        if (!roleResult.IsSuccess)
        {
            return Result<RoleDetailResponse>.Failure("Failed to retrieve created role");
        }

        return roleResult;
    }

    public async Task<Result<RoleDetailResponse>> UpdateRoleAsync(Guid roleId, UpdateRoleRequest request, CancellationToken cancellationToken = default)
    {
        var role = await _authWriteContext.Roles
            .FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

        if (role == null)
        {
            return Result<RoleDetailResponse>.NotFound("Role not found");
        }

        // Prevent updating system roles
        if (role.IsSystemRole)
        {
            return Result<RoleDetailResponse>.Forbidden("System roles cannot be modified");
        }

        // Check if new name conflicts with existing roles
        if (role.Name != request.Name)
        {
            var nameExistsResult = await RoleNameExistsAsync(request.Name, roleId, role.HotelId, cancellationToken);
            if (nameExistsResult.IsSuccess && nameExistsResult.Value)
            {
                return Result<RoleDetailResponse>.Conflict($"Role with name '{request.Name}' already exists in the specified scope.");
            }
        }

        // Update role properties
        role.Name = request.Name;
        role.Description = request.Description;
        role.IsActive = request.IsActive;
        role.UpdatedAt = DateTime.UtcNow;
        role.UpdatedBy = _currentUserContext.UserId;

        await _authWriteContext.SaveChangesAsync(cancellationToken);

        // Invalidate cache if role name changed (cache uses role name as key)
        var oldRoleName = role.Name;
        if (oldRoleName != request.Name)
        {
            await InvalidateRoleCacheAsync(oldRoleName);
            await InvalidateRoleCacheAsync(request.Name);
        }

        _logger.LogInformation("Role {RoleId} updated successfully", roleId);

        return await GetRoleByIdAsync(roleId, cancellationToken);
    }

    public async Task<Result> DeleteRoleAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        var role = await _authWriteContext.Roles
            .Include(r => r.UserRoles)
            .FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

        if (role == null)
        {
            return Result.NotFound("Role not found");
        }

        // Prevent deleting system roles
        if (role.IsSystemRole)
        {
            return Result.Forbidden("System roles cannot be deleted");
        }

        // Check if role is assigned to users
        if (role.UserRoles.Any())
        {
            return Result.Conflict("Cannot delete role that is assigned to users. Remove all user assignments first.");
        }

        // Also soft delete role permissions
        var rolePermissions = await _authWriteContext.RolePermissions
            .Where(rp => rp.RoleId == roleId)
            .ToListAsync(cancellationToken);

        _authWriteContext.RolePermissions.RemoveRange(rolePermissions);

        _authWriteContext.Roles.Remove(role);

        await _authWriteContext.SaveChangesAsync(cancellationToken);

        // Invalidate cache for deleted role
        await InvalidateRoleCacheAsync(role.Name);

        _logger.LogInformation("Role {RoleId} deleted successfully", roleId);

        return Result.NoContent();
    }

    public async Task<Result<RoleDetailResponse>> AssignPermissionsToRoleAsync(Guid roleId, AssignPermissionsToRoleRequest request, CancellationToken cancellationToken = default)
    {
        var role = await _authWriteContext.Roles
            .FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

        if (role == null)
        {
            return Result<RoleDetailResponse>.NotFound("Role not found");
        }

        // Prevent modifying system roles
        if (role.IsSystemRole && _currentUserContext.HasRole(RoleNames.SystemAdministrator) == false)
        {
            return Result<RoleDetailResponse>.Forbidden("System role permissions cannot be modified");
        }

        // Get valid permissions
        var validPermissions = await _authReadContext.Permissions
            .Where(p => request.PermissionIds.Contains(p.Id))
            .Select(p => p.Id)
            .ToListAsync(cancellationToken);

        // Get existing role permissions
        var existingRolePermissions = await _authWriteContext.RolePermissions
            .Where(rp => rp.RoleId == roleId)
            .Select(rp => rp.PermissionId)
            .ToListAsync(cancellationToken);

        // Add new permissions
        var newPermissions = validPermissions.Except(existingRolePermissions);
        foreach (var permissionId in newPermissions)
        {
            var rolePermission = new RolePermission
            {
                Id = Guid.NewGuid(),
                RoleId = roleId,
                PermissionId = permissionId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = _currentUserContext.UserId
            };

            await _authWriteContext.RolePermissions.AddAsync(rolePermission, cancellationToken);
        }

        await _authWriteContext.SaveChangesAsync(cancellationToken);

        // Invalidate cache for role with new permissions
        await InvalidateRoleCacheAsync(role.Name);

        _logger.LogInformation("Assigned {Count} permissions to role {RoleId}", newPermissions.Count(), roleId);

        return await GetRoleByIdAsync(roleId, cancellationToken);
    }

    public async Task<Result<RoleDetailResponse>> RemovePermissionsFromRoleAsync(Guid roleId, List<Guid> permissionIds, CancellationToken cancellationToken = default)
    {
        var role = await _authReadContext.Roles
            .FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

        if (role == null)
        {
            return Result<RoleDetailResponse>.NotFound("Role not found");
        }

        // Prevent modifying system roles
        if (role.IsSystemRole)
        {
            return Result<RoleDetailResponse>.Forbidden("System role permissions cannot be modified");
        }

        // Remove permissions
        var rolePermissions = await _authWriteContext.RolePermissions
            .Where(rp => rp.RoleId == roleId && permissionIds.Contains(rp.PermissionId))
            .ToListAsync(cancellationToken);

        foreach (var rp in rolePermissions)
        {
            // Permanent delete: role-permission links don't need recovery or audit.
            _authWriteContext.RolePermissions.Remove(rp);
        }

        await _authWriteContext.SaveChangesAsync(cancellationToken);

        // Invalidate cache for role with removed permissions
        await InvalidateRoleCacheAsync(role.Name);

        _logger.LogInformation("Removed {Count} permissions from role {RoleId}", rolePermissions.Count, roleId);

        return await GetRoleByIdAsync(roleId, cancellationToken);
    }

    public async Task<Result<RoleUsersResponse>> GetRoleUsersAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        var role = await _authReadContext.Roles
            .Include(r => r.Department)
            .Where(r => r.Id == roleId)
            .Select(r => new RoleSummaryResponse
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                HotelName = null, // TODO: Join with hotel when implemented
                DepartmentId = r.DepartmentId,
                DepartmentName = r.Department != null ? r.Department.Name : null,
                DepartmentDisplayName = r.Department != null ? r.Department.DisplayName : null,
                HierarchyLevel = r.HierarchyLevel,
                Priority = r.Priority,
                IsActive = r.IsActive,
                IsSystemRole = r.IsSystemRole,
                UserCount = r.UserRoles.Count(),
                PermissionCount = r.RolePermissions.Count(),
                CreatedAt = r.CreatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (role == null)
        {
            return Result<RoleUsersResponse>.NotFound("Role not found");
        }

        var users = await _authReadContext.UserRoles
            .Include(ur => ur.User)
            .Where(ur => ur.RoleId == roleId)
            .Select(ur => new UserSummaryResponse
            {
                Id = ur.User.Id,
                Email = ur.User.Email,
                FirstName = ur.User.FirstName,
                LastName = ur.User.LastName,
                IsActive = ur.User.IsActive,
                AssignedAt = ur.AssignedAt
            })
            .ToListAsync(cancellationToken);

        var response = new RoleUsersResponse
        {
            Role = role,
            Users = users,
            TotalUserCount = users.Count
        };

        return Result<RoleUsersResponse>.Success(response);
    }

    public async Task<Result<int>> BulkAssignRoleToUsersAsync(BulkRoleAssignmentRequest request, CancellationToken cancellationToken = default)
    {
        // Verify role exists
        var roleExists = await _authReadContext.Roles
            .AnyAsync(r => r.Id == request.RoleId, cancellationToken);

        if (!roleExists)
        {
            return Result<int>.NotFound("Role not found");
        }

        // Get valid users
        var validUsers = await _authReadContext.Users
            .Where(u => request.UserIds.Contains(u.Id))
            .Select(u => u.Id)
            .ToListAsync(cancellationToken);

        // Get existing assignments
        var existingAssignments = await _authReadContext.UserRoles
            .Where(ur => ur.RoleId == request.RoleId && validUsers.Contains(ur.UserId))
            .Select(ur => ur.UserId)
            .ToListAsync(cancellationToken);

        // Create new assignments
        var newAssignments = validUsers.Except(existingAssignments);
        var assignmentCount = 0;

        foreach (var userId in newAssignments)
        {
            var userRole = new UserRole
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                RoleId = request.RoleId,
                AssignedAt = DateTime.UtcNow,
                AssignedByUserId = _currentUserContext.UserId,
                TenantId = _currentUserContext.TenantId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = _currentUserContext.UserId
            };

            await _authWriteContext.UserRoles.AddAsync(userRole, cancellationToken);
            assignmentCount++;
        }

        await _authWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Bulk assigned role {RoleId} to {Count} users", request.RoleId, assignmentCount);

        return Result<int>.Success(assignmentCount);
    }

    public async Task<Result<int>> BulkRemoveRoleFromUsersAsync(Guid roleId, List<Guid> userIds, CancellationToken cancellationToken = default)
    {
        var userRoles = await _authWriteContext.UserRoles
            .Where(ur => ur.RoleId == roleId && userIds.Contains(ur.UserId))
            .ToListAsync(cancellationToken);

        foreach (var ur in userRoles)
        {
            ur.SoftDelete(_currentUserContext.UserId);
        }

        await _authWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Bulk removed role {RoleId} from {Count} users", roleId, userRoles.Count);

        return Result<int>.Success(userRoles.Count);
    }

    public async Task<Result<bool>> RoleNameExistsAsync(string name, Guid? excludeRoleId = null, Guid? hotelId = null, CancellationToken cancellationToken = default)
    {
        var query = _authReadContext.Roles
            .Where(r => r.Name.ToLower() == name.ToLower());

        if (excludeRoleId.HasValue)
        {
            query = query.Where(r => r.Id != excludeRoleId.Value);
        }

        // Check within the same scope (hotel-specific or system-wide)
        query = query.Where(r => r.HotelId == hotelId);

        var exists = await query.AnyAsync(cancellationToken);
        return Result<bool>.Success(exists);
    }

    public async Task<Result<List<PermissionSummaryResponse>>> GetAvailablePermissionsAsync(CancellationToken cancellationToken = default)
    {
        var permissions = await _authReadContext.Permissions
            .Where(p => true)
            .Select(p => new PermissionSummaryResponse
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Resource = p.Resource,
                Action = p.Action
            })
            .OrderBy(p => p.Resource)
            .ThenBy(p => p.Action)
            .ToListAsync(cancellationToken);

        return Result<List<PermissionSummaryResponse>>.Success(permissions);
    }

    public async Task<Result<Dictionary<string, List<PermissionSummaryResponse>>>> GetPermissionsGroupedByResourceAsync(CancellationToken cancellationToken = default)
    {
        var permissionsResult = await GetAvailablePermissionsAsync(cancellationToken);
        if (!permissionsResult.IsSuccess || permissionsResult.Value == null)
        {
            return Result<Dictionary<string, List<PermissionSummaryResponse>>>.Failure("Failed to retrieve permissions");
        }

        var groupedPermissions = permissionsResult.Value
            .GroupBy(p => p.Resource)
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(p => p.Action).ToList()
            );

        return Result<Dictionary<string, List<PermissionSummaryResponse>>>.Success(groupedPermissions);
    }


    public async Task<Result<List<RoleSummaryResponse>>> GetRolesByDepartmentAsync(Guid departmentId, bool includeInactive = false, CancellationToken cancellationToken = default)
    {
        var query = _authReadContext.Roles
            .Where(r => r.DepartmentId == departmentId);

        if (!includeInactive)
        {
            query = query.Where(r => r.IsActive);
        }

        var roles = await query
            .Include(r => r.Department)
            .Select(r => new RoleSummaryResponse
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                HotelName = null,
                DepartmentId = r.DepartmentId,
                DepartmentName = r.Department != null ? r.Department.Name : null,
                DepartmentDisplayName = r.Department != null ? r.Department.DisplayName : null,
                HierarchyLevel = r.HierarchyLevel,
                Priority = r.Priority,
                IsActive = r.IsActive,
                IsSystemRole = r.IsSystemRole,
                UserCount = r.UserRoles.Count(),
                PermissionCount = r.RolePermissions.Count(),
                CreatedAt = r.CreatedAt
            })
            .OrderBy(r => r.Name)
            .ToListAsync(cancellationToken);

        return Result<List<RoleSummaryResponse>>.Success(roles);
    }

    public async Task<Result<List<RoleSummaryResponse>>> GetHotelLevelRolesAsync(Guid? hotelId = null, bool includeInactive = false, CancellationToken cancellationToken = default)
    {
        var query = _authReadContext.Roles
            .Where(r => r.DepartmentId == null); // Hotel-level roles have null department

        if (hotelId.HasValue)
        {
            query = query.Where(r => r.HotelId == hotelId.Value);
        }

        if (!includeInactive)
        {
            query = query.Where(r => r.IsActive);
        }

        var roles = await query
            .Include(r => r.Department)
            .Select(r => new RoleSummaryResponse
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                HotelName = null,
                DepartmentId = r.DepartmentId,
                DepartmentName = r.Department != null ? r.Department.Name : null,
                DepartmentDisplayName = r.Department != null ? r.Department.DisplayName : null,
                HierarchyLevel = r.HierarchyLevel,
                Priority = r.Priority,
                IsActive = r.IsActive,
                IsSystemRole = r.IsSystemRole,
                UserCount = r.UserRoles.Count(),
                PermissionCount = r.RolePermissions.Count(),
                CreatedAt = r.CreatedAt
            })
            .OrderBy(r => r.HierarchyLevel)
            .ThenBy(r => r.Name)
            .ToListAsync(cancellationToken);

        return Result<List<RoleSummaryResponse>>.Success(roles);
    }

    /// <summary>
    /// Invalidates the cache for a specific role
    /// </summary>
    private async Task InvalidateRoleCacheAsync(string roleName)
    {
        if (_cacheService != null)
        {
            await _cacheService.InvalidateRolePermissionsAsync(roleName);
            _logger.LogDebug("Invalidated cache for role: {RoleName}", roleName);
        }
    }
}
