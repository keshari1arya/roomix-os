using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Domain.Auth.Extensions;

namespace RoomixOS.Application.Auth.Extensions;

public static class RoleMappingExtensions
{
    public static RoleResponse ToDto(this Role role)
    {
        return new RoleResponse
        {
            Id = role.Id,
            Name = role.Name,
            Description = role.Description,
            HotelId = role.HotelId,

            // Department Information
            DepartmentId = role.DepartmentId,
            DepartmentName = role.Department?.Name,
            DepartmentDisplayName = role.Department?.DisplayName,
            DepartmentCategory = role.Department?.Category,

            // Hierarchy Information
            HierarchyLevel = role.HierarchyLevel,
            Priority = role.Priority,
            ManageableRoleNames = [], // Will be populated by service if needed

            // Status Information
            IsActive = role.IsActive,
            IsSystemRole = role.Name.IsCriticalRole(),
            IsHotelLevelRole = role.DepartmentId == null,
            IsDepartmentRole = role.DepartmentId != null,
            IsManagerRole = role.Name.IsDepartmentManagerRole(),

            // Audit Information
            CreatedAt = role.CreatedAt,
            UpdatedAt = role.UpdatedAt,

            // Permissions
            Permissions = role.RolePermissions?.Select(rp => rp.Permission.ToDto()).ToList() ?? []
        };
    }

    public static RoleResponse ToDto(this Role role, IEnumerable<Permission> permissions)
    {
        return new RoleResponse
        {
            Id = role.Id,
            Name = role.Name,
            Description = role.Description,
            HotelId = role.HotelId,
            IsActive = role.IsActive,
            CreatedAt = role.CreatedAt,
            Permissions = permissions.Select(p => p.ToDto()).ToList()
        };
    }

    public static Role ToEntity(this CreateRoleRequest dto, Guid? hotelId = null)
    {
        return new Role
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description,
            HotelId = hotelId ?? dto.HotelId,
            DepartmentId = dto.DepartmentId,
            HierarchyLevel = dto.HierarchyLevel,
            Priority = dto.Priority,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public static void UpdateFromDto(this Role role, UpdateRoleRequest dto)
    {
        role.Name = dto.Name;
        role.Description = dto.Description;

        if (dto.DepartmentId.HasValue)
            role.DepartmentId = dto.DepartmentId;

        if (dto.HierarchyLevel.HasValue)
            role.HierarchyLevel = dto.HierarchyLevel.Value;

        if (dto.Priority.HasValue)
            role.Priority = dto.Priority.Value;


        role.IsActive = dto.IsActive;
        role.UpdatedAt = DateTime.UtcNow;
    }

    public static IEnumerable<RoleResponse> ToDto(this IEnumerable<Role> roles)
    {
        return roles.Select(role => role.ToDto());
    }
}
