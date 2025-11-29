using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Domain.Auth.Entities;

namespace RoomixOS.Application.Tests.Auth.Helpers;

public class AuthTestContext : DbContext, IAuthReadDbContext, IAuthWriteDbContext
{
    public AuthTestContext(DbContextOptions<AuthTestContext> options) : base(options) { }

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
        modelBuilder.Entity<UserRole>().HasKey(ur => ur.Id);
        modelBuilder.Entity<RefreshToken>().HasKey(rt => rt.Id);
        modelBuilder.Entity<Department>().HasKey(d => d.Id);
    }

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IDbContextTransaction>(new FakeTransaction());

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
