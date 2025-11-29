using Microsoft.EntityFrameworkCore;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Application.Common.Abstractions;

namespace RoomixOS.Application.Auth.Abstractions;

/// <summary>
/// Auth module specific read-only database context interface
/// Provides IQueryable access to Auth entities for read operations
/// </summary>
public interface IAuthReadDbContext : IBaseReadDbContext
{
    IQueryable<RefreshToken> RefreshTokens { get; }
    IQueryable<User> Users { get; }
    IQueryable<UserPreference> UserPreferences { get; }
    IQueryable<Role> Roles { get; }
    IQueryable<UserRole> UserRoles { get; }
    IQueryable<Permission> Permissions { get; }
    IQueryable<RolePermission> RolePermissions { get; }
    IQueryable<Department> Departments { get; }
}
