using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Auth.Services;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.TestHelpers.Fixtures;

namespace RoomixOS.Application.Tests.Auth.Helpers;

public abstract class AuthServiceTestBase : IClassFixture<UnitTestDatabaseFixture>
{
    protected readonly UnitTestDatabaseFixture DatabaseFixture;
    protected readonly Mock<IPasswordHashingService> PasswordHasher = new();
    protected readonly Mock<IJwtTokenService> Jwt = new();
    protected readonly Mock<ICurrentUserContext> CurrentUser = new();
    protected readonly Mock<ILogger<AuthService>> Logger = new();
    private AuthTestContext? _sharedContext;

    protected AuthServiceTestBase(UnitTestDatabaseFixture databaseFixture)
    {
        DatabaseFixture = databaseFixture;
    }

    /// <summary>
    /// Gets or creates a shared AuthTestContext instance for the test class.
    /// The same instance is reused across all tests in the class.
    /// </summary>
    protected AuthTestContext NewContext()
    {
        if (_sharedContext != null)
        {
            return _sharedContext;
        }

        var options = new DbContextOptionsBuilder<AuthTestContext>()
            .UseInMemoryDatabase(DatabaseFixture.DatabaseName)
            .Options;
        
        _sharedContext = new AuthTestContext(options);
        return _sharedContext;
    }


    protected AuthService CreateService(AuthTestContext ctx) =>
        new(ctx, ctx, CurrentUser.Object, PasswordHasher.Object, Jwt.Object, Logger.Object);

    /// <summary>
    /// Generates a unique email address for testing to avoid conflicts between tests.
    /// </summary>
    protected string GenerateUniqueEmail(string? prefix = null)
    {
        return $"{prefix ?? "test"}-{Guid.NewGuid():N}@example.com";
    }

    /// <summary>
    /// Generates a unique role name for testing to avoid conflicts.
    /// </summary>
    protected string GenerateUniqueRoleName(string? baseName = null)
    {
        return $"{baseName ?? "TestRole"}-{Guid.NewGuid():N}";
    }

    protected Role SeedRole(AuthTestContext ctx, string? name = null, bool isActive = true)
    { 
        var roleName = name ?? GenerateUniqueRoleName(RoleNames.NewUser);
        var role = new Role { Id = Guid.NewGuid(), Name = roleName, IsActive = isActive }; 
        ctx.Roles.Add(role); 
        ctx.SaveChanges(); 
        return role; 
    }

    protected User CreateUser(AuthTestContext ctx, string? email = null, bool active = true, int failedAttempts = 0, DateTime? lockedUntil = null)
    { 
        var userEmail = email ?? GenerateUniqueEmail("user");
        var user = new User { Id = Guid.NewGuid(), Email = userEmail.ToLowerInvariant(), PasswordHash = "hash", IsActive = active, FailedLoginAttempts = failedAttempts, LockedOutUntil = lockedUntil }; 
        ctx.Users.Add(user); 
        ctx.SaveChanges(); 
        return user; 
    }

    protected void AssignRole(AuthTestContext ctx, User user, Role role)
    { ctx.UserRoles.Add(new UserRole { Id = Guid.NewGuid(), UserId = user.Id, RoleId = role.Id }); ctx.SaveChanges(); }

    protected RefreshToken IssueRefresh(AuthTestContext ctx, User user, string token, DateTime? expires = null, bool revoked = false)
    { var rt = new RefreshToken { Id = Guid.NewGuid(), Token = token, UserId = user.Id, ExpiresAt = expires ?? DateTime.UtcNow.AddDays(1), IsRevoked = revoked }; ctx.RefreshTokens.Add(rt); ctx.SaveChanges(); return rt; }

    protected void MockSuccessfulLoginTokens(string access = "access-token", string refresh = "refresh-token", int minutes = 30)
    { Jwt.Setup(j => j.GenerateAccessTokenAsync(It.IsAny<User>(), It.IsAny<System.Collections.Generic.IEnumerable<Role>>())).ReturnsAsync((access, DateTime.UtcNow.AddMinutes(minutes), "jti")); Jwt.Setup(j => j.GenerateRefreshToken()).Returns(refresh); }
}
