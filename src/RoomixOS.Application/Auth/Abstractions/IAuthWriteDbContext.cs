using Microsoft.EntityFrameworkCore;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Application.Common.Abstractions;

namespace RoomixOS.Application.Auth.Abstractions;

/// <summary>
/// Auth module specific write database context interface
/// Provides DbSet access to Auth entities for write operations
/// </summary>
public interface IAuthWriteDbContext : IBaseWriteDbContext
{
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<User> Users { get; }
    DbSet<UserPreference> UserPreferences { get; }
    DbSet<Role> Roles { get; }
    DbSet<UserRole> UserRoles { get; }
    DbSet<Permission> Permissions { get; }
    DbSet<RolePermission> RolePermissions { get; }
    DbSet<Department> Departments { get; }
}
