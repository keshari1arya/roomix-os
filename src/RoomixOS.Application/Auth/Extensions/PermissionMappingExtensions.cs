using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Domain.Auth.Entities;

namespace RoomixOS.Application.Auth.Extensions;

public static class PermissionMappingExtensions
{
    public static PermissionResponse ToDto(this Permission permission)
    {
        return new PermissionResponse
        {
            Id = permission.Id,
            Name = permission.Name,
            Description = permission.Description,
            Resource = permission.Resource,
            Action = permission.Action,
            CreatedAt = permission.CreatedAt
        };
    }

    public static PermissionDetailResponse ToDetailDto(this Permission permission, int roleCount = 0)
    {
        return new PermissionDetailResponse
        {
            Id = permission.Id,
            Name = permission.Name,
            Description = permission.Description,
            Resource = permission.Resource,
            Action = permission.Action,
            RoleCount = roleCount,
            CreatedAt = permission.CreatedAt,
            UpdatedAt = permission.UpdatedAt
        };
    }

    public static Permission ToEntity(this CreatePermissionRequest request, Guid currentUserId)
    {
        return new Permission
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Resource = request.Resource,
            Action = request.Action,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = currentUserId
        };
    }

    public static void UpdateFromDto(this Permission permission, UpdatePermissionRequest request, Guid currentUserId)
    {
        permission.Name = request.Name;
        permission.Description = request.Description;
        permission.Resource = request.Resource;
        permission.Action = request.Action;
        permission.UpdatedAt = DateTime.UtcNow;
        permission.UpdatedBy = currentUserId;
    }

    public static IEnumerable<PermissionResponse> ToDto(this IEnumerable<Permission> permissions)
    {
        return permissions.Select(permission => permission.ToDto());
    }
}
