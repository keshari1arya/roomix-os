using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Services;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.TestHelpers.Fixtures;

namespace RoomixOS.Application.Tests.Auth.RoleManagement;

[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class RoleManagementServiceTests
{
    private sealed class AuthDbContextStub : DbContext, IAuthReadDbContext, IAuthWriteDbContext
    {
        public AuthDbContextStub(DbContextOptions<AuthDbContextStub> options) : base(options) { }
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<UserPreference> UserPreferences { get; set; } = null!;
        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<UserRole> UserRoles { get; set; } = null!;
        public DbSet<Permission> Permissions { get; set; } = null!;
        public DbSet<RolePermission> RolePermissions { get; set; } = null!;
        public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
        public DbSet<Department> Departments { get; set; } = null!;
        IQueryable<RefreshToken> IAuthReadDbContext.RefreshTokens => RefreshTokens.AsNoTracking();
        IQueryable<User> IAuthReadDbContext.Users => Users.AsNoTracking();
        IQueryable<UserPreference> IAuthReadDbContext.UserPreferences => UserPreferences.AsNoTracking();
        IQueryable<Role> IAuthReadDbContext.Roles => Roles.AsNoTracking();
        IQueryable<UserRole> IAuthReadDbContext.UserRoles => UserRoles.AsNoTracking();
        IQueryable<Permission> IAuthReadDbContext.Permissions => Permissions.AsNoTracking();
        IQueryable<RolePermission> IAuthReadDbContext.RolePermissions => RolePermissions.AsNoTracking();
        IQueryable<Department> IAuthReadDbContext.Departments => Departments.AsNoTracking();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasKey(u => u.Id);
            modelBuilder.Entity<Role>().HasKey(r => r.Id);
            modelBuilder.Entity<Permission>().HasKey(p => p.Id);
            modelBuilder.Entity<RolePermission>().HasKey(rp => rp.Id);
            modelBuilder.Entity<UserRole>().HasKey(ur => ur.Id);
            modelBuilder.Entity<Department>().HasKey(d => d.Id);
        }
        public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default) => Task.FromResult<IDbContextTransaction>(new FakeTransaction());
        private sealed class FakeTransaction : IDbContextTransaction
        {
            public Guid TransactionId { get; } = Guid.NewGuid();
            public void Dispose() { }
            public ValueTask DisposeAsync() => ValueTask.CompletedTask;
            public void Commit() { }
            public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
            public void Rollback() { }
            public Task RollbackAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
            public IDbContextTransaction GetDbTransaction() => this;
        }
    }

    private (RoleManagementService svc, AuthDbContextStub ctx, Mock<ICurrentUserContext> cur) NewService()
    {
        var options = new DbContextOptionsBuilder<AuthDbContextStub>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var ctx = new AuthDbContextStub(options);
        ctx.Database.EnsureCreated();
        var cur = new Mock<ICurrentUserContext>();
        cur.SetupGet(c => c.UserId).Returns(Guid.NewGuid());
        cur.SetupGet(c => c.TenantId).Returns(Guid.NewGuid());
        cur.SetupGet(c => c.IsAuthenticated).Returns(true);
        var logger = new LoggerFactory().CreateLogger<RoleManagementService>();
        var roleHierarchyService = new Mock<IRoleHierarchyService>();
        var rolePermissionCacheService = new Mock<IRolePermissionCacheService>();
        var svc = new RoleManagementService(ctx, ctx, cur.Object, logger, rolePermissionCacheService.Object);
        return (svc, ctx, cur);
    }

    private static CreateRoleRequest NewCreate(string name = "RoleX") => new() { Name = name, Description = "desc" };

    [Fact]
    public async Task GetRoles_Empty_ReturnsEmptyList()
    {
        var (svc, _, _) = NewService();
        var res = await svc.GetRolesAsync(new GetRolesRequest());
        Assert.True(res.IsSuccess, res.Error);
        Assert.Empty(res.Value!.Roles);
    }

    [Fact]
    public async Task CreateRole_Success()
    {
        var (svc, ctx, _) = NewService();
        var res = await svc.CreateRoleAsync(NewCreate("Manager"));
        Assert.True(res.IsSuccess, res.Error);
        Assert.Equal("Manager", ctx.Roles.Single().Name);
    }

    [Fact]
    public async Task CreateRole_DuplicateName_Conflict()
    {
        var (svc, _, _) = NewService();
        await svc.CreateRoleAsync(NewCreate("Ops"));
        var dup = await svc.CreateRoleAsync(NewCreate("Ops"));
        Assert.False(dup.IsSuccess);
        Assert.Equal("CONFLICT", dup.ErrorCode);
    }

    [Fact]
    public async Task GetRoleById_NotFound()
    {
        var (svc, _, _) = NewService();
        var res = await svc.GetRoleByIdAsync(Guid.NewGuid());
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task UpdateRole_NotFound()
    {
        var (svc, _, _) = NewService();
        var upd = await svc.UpdateRoleAsync(Guid.NewGuid(), new UpdateRoleRequest { Name = "New" });
        Assert.False(upd.IsSuccess);
        Assert.Equal("NOT_FOUND", upd.ErrorCode);
    }

    [Fact]
    public async Task UpdateRole_Success()
    {
        var (svc, ctx, _) = NewService();
        var created = await svc.CreateRoleAsync(NewCreate("EditMe"));
        var upd = await svc.UpdateRoleAsync(created.Value!.Id, new UpdateRoleRequest { Name = "Edited" });
        Assert.True(upd.IsSuccess, upd.Error);
        Assert.Equal("Edited", ctx.Roles.Single().Name);
    }

    [Fact]
    public async Task DeleteRole_NotFound()
    {
        var (svc, _, _) = NewService();
        var del = await svc.DeleteRoleAsync(Guid.NewGuid());
        Assert.False(del.IsSuccess);
        Assert.Equal("NOT_FOUND", del.ErrorCode);
    }

    [Fact]
    public async Task DeleteRole()
    {
        var (svc, ctx, _) = NewService();
        var created = await svc.CreateRoleAsync(NewCreate("DelMe"));
        var del = await svc.DeleteRoleAsync(created.Value!.Id);
        Assert.True(del.IsSuccess, del.Error);
        Assert.Null(ctx.Roles.SingleOrDefault(r => r.Id == created.Value!.Id));
    }

    [Fact]
    public async Task AssignPermissionsToRole_AddsOnlyNew()
    {
        var (svc, ctx, _) = NewService();
        var p1 = new Permission { Id = Guid.NewGuid(), Name = "rooms.view", Resource = "rooms", Action = "view", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        var p2 = new Permission { Id = Guid.NewGuid(), Name = "rooms.edit", Resource = "rooms", Action = "edit", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        ctx.Permissions.AddRange(p1, p2); await ctx.SaveChangesAsync();
        var role = await svc.CreateRoleAsync(NewCreate("Rooms"));
        await svc.AssignPermissionsToRoleAsync(role.Value!.Id, new AssignPermissionsToRoleRequest { PermissionIds = new() { p1.Id } });
        var upd = await svc.AssignPermissionsToRoleAsync(role.Value!.Id, new AssignPermissionsToRoleRequest { PermissionIds = new() { p1.Id, p2.Id } });
        Assert.True(upd.IsSuccess, upd.Error);
        Assert.Equal(2, ctx.RolePermissions.Count());
    }

    [Fact]
    public async Task RemovePermissionsFromRole_Deletes()
    {
        var (svc, ctx, _) = NewService();
        var p = new Permission { Id = Guid.NewGuid(), Name = "rooms.export", Resource = "rooms", Action = "export", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        ctx.Permissions.Add(p); await ctx.SaveChangesAsync();
        var role = await svc.CreateRoleAsync(NewCreate("Exporter"));
        await svc.AssignPermissionsToRoleAsync(role.Value!.Id, new AssignPermissionsToRoleRequest { PermissionIds = new() { p.Id } });
        var removed = await svc.RemovePermissionsFromRoleAsync(role.Value!.Id, new List<Guid> { p.Id });
        Assert.True(removed.IsSuccess, removed.Error);
        var rp = ctx.RolePermissions.SingleOrDefault();
        Assert.Null(rp);
    }

    [Fact]
    public async Task GetRoleUsers_Empty()
    {
        var (svc, _, _) = NewService();
        var role = await svc.CreateRoleAsync(NewCreate("Userless"));
        var users = await svc.GetRoleUsersAsync(role.Value!.Id);
        Assert.True(users.IsSuccess, users.Error);
        Assert.Empty(users.Value!.Users);
    }

    [Fact]
    public async Task BulkAssignRoleToUsers_AddsOnlyMissing()
    {
        var (svc, ctx, cur) = NewService();
        var role = await svc.CreateRoleAsync(NewCreate("BulkRole"));
        var u1 = new User { Id = Guid.NewGuid(), Email = "a@b.com", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true };
        var u2 = new User { Id = Guid.NewGuid(), Email = "b@b.com", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true };
        ctx.Users.AddRange(u1, u2); await ctx.SaveChangesAsync();
        var first = await svc.BulkAssignRoleToUsersAsync(new BulkRoleAssignmentRequest { RoleId = role.Value!.Id, UserIds = new() { u1.Id, u2.Id } });
        var second = await svc.BulkAssignRoleToUsersAsync(new BulkRoleAssignmentRequest { RoleId = role.Value!.Id, UserIds = new() { u1.Id } });
        Assert.True(first.IsSuccess, first.Error);
        Assert.Equal(2, first.Value);
        Assert.Equal(0, second.Value);
    }

    [Fact]
    public async Task BulkRemoveRoleFromUsers_SoftDeletes()
    {
        var (svc, ctx, _) = NewService();
        var role = await svc.CreateRoleAsync(NewCreate("RemoveBulk"));
        var u1 = new User { Id = Guid.NewGuid(), Email = "c@b.com", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true };
        var u2 = new User { Id = Guid.NewGuid(), Email = "d@b.com", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true };
        ctx.Users.AddRange(u1, u2); await ctx.SaveChangesAsync();
        await svc.BulkAssignRoleToUsersAsync(new BulkRoleAssignmentRequest { RoleId = role.Value!.Id, UserIds = new() { u1.Id, u2.Id } });
        var removed = await svc.BulkRemoveRoleFromUsersAsync(role.Value!.Id, new List<Guid> { u1.Id, u2.Id });
        Assert.True(removed.IsSuccess, removed.Error);
        var softDeleted = ctx.UserRoles.Where(ur => ur.DeletedAt != null).Count();
        Assert.Equal(2, softDeleted);
    }

    [Fact]
    public async Task RoleNameExists_ChecksScope()
    {
        var (svc, _, _) = NewService();
        await svc.CreateRoleAsync(NewCreate("ScopeName"));
        var exists = await svc.RoleNameExistsAsync("ScopeName");
        Assert.True(exists.Value);
        var missing = await svc.RoleNameExistsAsync("Other");
        Assert.False(missing.Value);
    }

    [Fact]
    public async Task GetAvailablePermissions_ReturnsOrdered()
    {
        var (svc, ctx, _) = NewService();
        ctx.Permissions.AddRange(
            new Permission { Id = Guid.NewGuid(), Name = "b.z", Resource = "b", Action = "z", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Permission { Id = Guid.NewGuid(), Name = "a.a", Resource = "a", Action = "a", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
        await ctx.SaveChangesAsync();
        var res = await svc.GetAvailablePermissionsAsync();
        Assert.True(res.IsSuccess, res.Error);
        Assert.Equal(2, res.Value!.Count);
        Assert.Equal("a", res.Value!.First().Resource);
    }

    [Fact]
    public async Task GetPermissionsGroupedByResource_Groups()
    {
        var (svc, ctx, _) = NewService();
        ctx.Permissions.AddRange(
            new Permission { Id = Guid.NewGuid(), Name = "rooms.view", Resource = "rooms", Action = "view", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Permission { Id = Guid.NewGuid(), Name = "rooms.edit", Resource = "rooms", Action = "edit", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Permission { Id = Guid.NewGuid(), Name = "staff.view", Resource = "staff", Action = "view", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
        await ctx.SaveChangesAsync();
        var grouped = await svc.GetPermissionsGroupedByResourceAsync();
        Assert.True(grouped.IsSuccess, grouped.Error);
        Assert.Equal(2, grouped.Value!.Count); // rooms, staff
        Assert.Equal(2, grouped.Value!["rooms"].Count);
    }

    // ---------------- Additional coverage: filtering & sorting ----------------
    [Fact]
    public async Task GetRoles_SearchMatchesDescription()
    {
        var (svc, ctx, cur) = NewService();
        ctx.Roles.AddRange(
            new Role { Id = Guid.NewGuid(), Name = "Alpha", Description = "foo", CreatedAt = DateTime.UtcNow.AddMinutes(-3), UpdatedAt = DateTime.UtcNow.AddMinutes(-3), CreatedBy = cur.Object.UserId },
            new Role { Id = Guid.NewGuid(), Name = "Beta", Description = "Searchable term", CreatedAt = DateTime.UtcNow.AddMinutes(-2), UpdatedAt = DateTime.UtcNow.AddMinutes(-2), CreatedBy = cur.Object.UserId }
        );
        await ctx.SaveChangesAsync();
        var res = await svc.GetRolesAsync(new GetRolesRequest { Search = "searchable" });
        Assert.True(res.IsSuccess, res.Error);
        Assert.Single(res.Value!.Roles);
        Assert.Equal("Beta", res.Value!.Roles[0].Name);
    }

    [Fact]
    public async Task GetRoles_ExcludeSystemRoles()
    {
        var (svc, ctx, cur) = NewService();
        ctx.Roles.AddRange(
            new Role { Id = Guid.NewGuid(), Name = "User", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId },
            new Role { Id = Guid.NewGuid(), Name = "Sys", IsSystemRole = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId }
        );
        await ctx.SaveChangesAsync();
        var res = await svc.GetRolesAsync(new GetRolesRequest { IncludeSystemRoles = false });
        Assert.True(res.IsSuccess);
        Assert.Single(res.Value!.Roles);
        Assert.DoesNotContain(res.Value!.Roles, r => r.Name == "Sys");
    }

    [Fact]
    public async Task GetRoles_SortByNameAsc()
    {
        var (svc, ctx, cur) = NewService();
        ctx.Roles.AddRange(
            new Role { Id = Guid.NewGuid(), Name = "Zulu", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId },
            new Role { Id = Guid.NewGuid(), Name = "Alpha", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId }
        );
        await ctx.SaveChangesAsync();
        var res = await svc.GetRolesAsync(new GetRolesRequest());
        Assert.True(res.IsSuccess);
        Assert.Equal(new[] { "Alpha", "Zulu" }, res.Value!.Roles.Select(r => r.Name).ToArray());
    }

    [Fact]
    public async Task GetRoles_SortByCreatedAtDesc()
    {
        var (svc, ctx, cur) = NewService();
        ctx.Roles.AddRange(
            new Role { Id = Guid.NewGuid(), Name = "Old", CreatedAt = DateTime.UtcNow.AddHours(-1), UpdatedAt = DateTime.UtcNow.AddHours(-1), CreatedBy = cur.Object.UserId },
            new Role { Id = Guid.NewGuid(), Name = "New", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId }
        );
        await ctx.SaveChangesAsync();
        var res = await svc.GetRolesAsync(new GetRolesRequest { SortBy = "CreatedAt", SortDirection = "DESC" });
        Assert.True(res.IsSuccess);
        Assert.Equal("New", res.Value!.Roles.First().Name);
    }

    [Fact]
    public async Task GetRoles_SortByIsActiveDesc()
    {
        var (svc, ctx, cur) = NewService();
        ctx.Roles.AddRange(
            new Role { Id = Guid.NewGuid(), Name = "Inactive", IsActive = false, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId },
            new Role { Id = Guid.NewGuid(), Name = "Active", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId }
        );
        await ctx.SaveChangesAsync();
        var res = await svc.GetRolesAsync(new GetRolesRequest { SortBy = "IsActive", SortDirection = "DESC" });
        Assert.True(res.IsSuccess);
        Assert.Equal("Active", res.Value!.Roles.First().Name);
    }

    [Fact]
    public async Task GetRoles_FilterIsActiveFalse()
    {
        var (svc, ctx, cur) = NewService();
        ctx.Roles.AddRange(
            new Role { Id = Guid.NewGuid(), Name = "Off", IsActive = false, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId },
            new Role { Id = Guid.NewGuid(), Name = "On", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId }
        );
        await ctx.SaveChangesAsync();
        var res = await svc.GetRolesAsync(new GetRolesRequest { IsActive = false });
        Assert.True(res.IsSuccess);
        Assert.Single(res.Value!.Roles);
        Assert.Equal("Off", res.Value!.Roles[0].Name);
    }

    [Fact]
    public async Task GetRoles_FilterHotelId()
    {
        var (svc, ctx, cur) = NewService();
        var hotelA = Guid.NewGuid();
        var hotelB = Guid.NewGuid();
        ctx.Roles.AddRange(
            new Role { Id = Guid.NewGuid(), Name = "A", HotelId = hotelA, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId },
            new Role { Id = Guid.NewGuid(), Name = "B", HotelId = hotelB, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId }
        );
        await ctx.SaveChangesAsync();
        var res = await svc.GetRolesAsync(new GetRolesRequest { HotelId = hotelA });
        Assert.True(res.IsSuccess);
        Assert.Single(res.Value!.Roles);
        Assert.Equal("A", res.Value!.Roles[0].Name);
    }

    // ---------------- System role protections & conflicts ----------------
    [Fact]
    public async Task DeleteRole_SystemRole_Forbidden()
    {
        var (svc, ctx, cur) = NewService();
        var sys = new Role { Id = Guid.NewGuid(), Name = "System", IsSystemRole = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId };
        ctx.Roles.Add(sys); await ctx.SaveChangesAsync();
        var del = await svc.DeleteRoleAsync(sys.Id);
        Assert.False(del.IsSuccess);
        Assert.Equal("FORBIDDEN", del.ErrorCode);
    }

    [Fact]
    public async Task UpdateRole_SystemRole_Forbidden()
    {
        var (svc, ctx, cur) = NewService();
        var sys = new Role { Id = Guid.NewGuid(), Name = "System", IsSystemRole = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId };
        ctx.Roles.Add(sys); await ctx.SaveChangesAsync();
        var upd = await svc.UpdateRoleAsync(sys.Id, new UpdateRoleRequest { Name = "NewName" });
        Assert.False(upd.IsSuccess);
        Assert.Equal("FORBIDDEN", upd.ErrorCode);
    }

    [Fact]
    public async Task DeleteRole_AssignedUsers_Conflict()
    {
        var (svc, ctx, cur) = NewService();
        var role = new Role { Id = Guid.NewGuid(), Name = "WithUsers", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId };
        var user = new User { Id = Guid.NewGuid(), Email = "u@x.com", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true };
        ctx.Roles.Add(role); ctx.Users.Add(user); await ctx.SaveChangesAsync();
        ctx.UserRoles.Add(new UserRole { Id = Guid.NewGuid(), RoleId = role.Id, UserId = user.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId });
        await ctx.SaveChangesAsync();
        var del = await svc.DeleteRoleAsync(role.Id);
        Assert.False(del.IsSuccess);
        Assert.Equal("CONFLICT", del.ErrorCode);
    }

    [Fact]
    public async Task UpdateRole_NameConflict_Conflict()
    {
        var (svc, ctx, cur) = NewService();
        ctx.Roles.AddRange(
            new Role { Id = Guid.NewGuid(), Name = "R1", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId },
            new Role { Id = Guid.NewGuid(), Name = "R2", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId }
        );
        await ctx.SaveChangesAsync();
        var r1 = ctx.Roles.First(r => r.Name == "R1");
        var upd = await svc.UpdateRoleAsync(r1.Id, new UpdateRoleRequest { Name = "R2" });
        Assert.False(upd.IsSuccess);
        Assert.Equal("CONFLICT", upd.ErrorCode);
    }

    [Fact]
    public async Task AssignPermissions_SystemRole_Forbidden()
    {
        var (svc, ctx, cur) = NewService();
        var sys = new Role { Id = Guid.NewGuid(), Name = "System", IsSystemRole = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId };
        ctx.Roles.Add(sys); await ctx.SaveChangesAsync();
        var res = await svc.AssignPermissionsToRoleAsync(sys.Id, new AssignPermissionsToRoleRequest { PermissionIds = new() { Guid.NewGuid() } });
        Assert.False(res.IsSuccess);
        Assert.Equal("FORBIDDEN", res.ErrorCode);
    }

    [Fact]
    public async Task RemovePermissions_SystemRole_Forbidden()
    {
        var (svc, ctx, cur) = NewService();
        var sys = new Role { Id = Guid.NewGuid(), Name = "System", IsSystemRole = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId };
        ctx.Roles.Add(sys); await ctx.SaveChangesAsync();
        var res = await svc.RemovePermissionsFromRoleAsync(sys.Id, new List<Guid> { Guid.NewGuid() });
        Assert.False(res.IsSuccess);
        Assert.Equal("FORBIDDEN", res.ErrorCode);
    }

    [Fact]
    public async Task AssignPermissions_RoleNotFound()
    {
        var (svc, _, _) = NewService();
        var res = await svc.AssignPermissionsToRoleAsync(Guid.NewGuid(), new AssignPermissionsToRoleRequest { PermissionIds = new() { Guid.NewGuid() } });
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task RemovePermissions_RoleNotFound()
    {
        var (svc, _, _) = NewService();
        var res = await svc.RemovePermissionsFromRoleAsync(Guid.NewGuid(), new List<Guid> { Guid.NewGuid() });
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task GetRoleUsers_NotFound()
    {
        var (svc, _, _) = NewService();
        var res = await svc.GetRoleUsersAsync(Guid.NewGuid());
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task BulkAssign_RoleNotFound()
    {
        var (svc, _, _) = NewService();
        var res = await svc.BulkAssignRoleToUsersAsync(new BulkRoleAssignmentRequest { RoleId = Guid.NewGuid(), UserIds = new() { Guid.NewGuid() } });
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task BulkRemove_NoMatches_ReturnsZero()
    {
        var (svc, _, _) = NewService();
        var role = await svc.CreateRoleAsync(NewCreate("EmptyRemove"));
        var res = await svc.BulkRemoveRoleFromUsersAsync(role.Value!.Id, new List<Guid> { Guid.NewGuid() });
        Assert.True(res.IsSuccess, res.Error);
        Assert.Equal(0, res.Value);
    }

    [Fact]
    public async Task RoleNameExists_HotelScope()
    {
        var (svc, ctx, cur) = NewService();
        var hotelA = Guid.NewGuid();
        var hotelB = Guid.NewGuid();
        ctx.Roles.AddRange(
            new Role { Id = Guid.NewGuid(), Name = "Scoped", HotelId = hotelA, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId },
            new Role { Id = Guid.NewGuid(), Name = "Scoped", HotelId = hotelB, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId },
            new Role { Id = Guid.NewGuid(), Name = "Scoped", HotelId = null, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, CreatedBy = cur.Object.UserId }
        );
        await ctx.SaveChangesAsync();
        var existsA = await svc.RoleNameExistsAsync("Scoped", hotelId: hotelA);
        var existsB = await svc.RoleNameExistsAsync("Scoped", hotelId: hotelB);
        var existsNull = await svc.RoleNameExistsAsync("Scoped", hotelId: null);
        Assert.True(existsA.Value);
        Assert.True(existsB.Value);
        Assert.True(existsNull.Value);
    }
}
