using System;
using System.Linq;
using System.Threading.Tasks;
using Moq;
using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Application.Auth.Services;
using RoomixOS.Application.Tests.Auth.Helpers;
using RoomixOS.TestHelpers.Fixtures;
using Xunit;

namespace RoomixOS.Application.Tests.Auth;

[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class AuthServiceTests : AuthServiceTestBase
{
    public AuthServiceTests(UnitTestDatabaseFixture databaseFixture) : base(databaseFixture)
    {
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailAlreadyExists_ReturnsConflict()
    {
        var ctx = NewContext();
        CreateUser(ctx, "existing@example.com");
        SeedRole(ctx);
        var service = CreateService(ctx);
        var request = new RegisterUserRequest { Email = "existing@example.com", Password = "Pass123!", ConfirmPassword = "Pass123!", FirstName = "A", LastName = "B" };
        var result = await service.RegisterAsync(request);
        result.ShouldBeConflict();
    }

    [Fact]
    public async Task RegisterAsync_WhenRoleMissing_ReturnsConflict()
    {
        var ctx = NewContext();
        // Ensure no "New User" role exists - clear any existing roles with that name
        var existingRole = ctx.Roles.FirstOrDefault(r => r.Name == RoleNames.NewUser);
        if (existingRole != null)
        {
            ctx.Roles.Remove(existingRole);
            ctx.SaveChanges();
        }
        // Setup PasswordHasher mock to avoid DbUpdateException
        PasswordHasher.Setup(h => h.HashPassword(It.IsAny<string>())).Returns("hash");
        var service = CreateService(ctx);
        var request = new RegisterUserRequest { Email = GenerateUniqueEmail("new"), Password = "Pass123!", ConfirmPassword = "Pass123!", FirstName = "C", LastName = "D" };
        var result = await service.RegisterAsync(request);
        // Verify the result is a conflict
        Assert.False(result.IsSuccess);
        Assert.Equal("CONFLICT", result.ErrorCode);
        Assert.NotNull(result.Error);
        Assert.Contains("role", result.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task RegisterAsync_Success_CreatesUserAndAssignsRole()
    {
        var ctx = NewContext();
        // Seed role with exact name "New User" that RegisterAsync expects
        var role = SeedRole(ctx, name: RoleNames.NewUser);
        PasswordHasher.Setup(h => h.HashPassword(It.IsAny<string>())).Returns("hashed");
        var service = CreateService(ctx);
        var uniqueEmail = GenerateUniqueEmail("user1");
        var request = new RegisterUserRequest { Email = uniqueEmail, Password = "Pass123!", ConfirmPassword = "Pass123!", FirstName = "Jane", LastName = "Doe" };
        var result = await service.RegisterAsync(request);
        result.ShouldBeSuccess();
        var saved = ctx.Users.Single(u => u.Email == uniqueEmail);
        Assert.False(string.IsNullOrEmpty(saved.PasswordHash));
        Assert.True(ctx.UserRoles.Any(ur => ur.UserId == saved.Id && ur.RoleId == role.Id));
    }

    [Fact]
    public async Task LoginAsync_WhenUserNotFound_ReturnsUnauthorized()
    {
        var ctx = NewContext();
        var service = CreateService(ctx);
        var result = await service.LoginAsync(new LoginRequest { Email = GenerateUniqueEmail("missing"), Password = "X" });
        result.ShouldBeUnauthorized();
    }

    [Fact]
    public async Task LoginAsync_WhenPasswordInvalid_IncrementsFailedAttempts()
    {
        var ctx = NewContext();
        var userEmail = GenerateUniqueEmail("u");
        var user = CreateUser(ctx, userEmail);
        PasswordHasher.Setup(h => h.VerifyPassword("bad", "hash")).Returns(false);
        var service = CreateService(ctx);
        var result = await service.LoginAsync(new LoginRequest { Email = userEmail, Password = "bad" });
        result.ShouldBeUnauthorized();
        Assert.Equal(1, ctx.Users.Single(u => u.Id == user.Id).FailedLoginAttempts);
    }

    [Fact]
    public async Task LoginAsync_Success_ResetsAttempts_CreatesSessionAndTokens()
    {
        var ctx = NewContext();
        var role = SeedRole(ctx);
        var userEmail = GenerateUniqueEmail("u2");
        var user = CreateUser(ctx, userEmail, failedAttempts: 2);
        AssignRole(ctx, user, role);
        PasswordHasher.Setup(h => h.VerifyPassword("good", "hash")).Returns(true);
        MockSuccessfulLoginTokens();
        var service = CreateService(ctx);
        var result = await service.LoginAsync(new LoginRequest { Email = userEmail, Password = "good" });
        result.ShouldBeSuccess();
        Assert.Equal(0, ctx.Users.Single(u => u.Id == user.Id).FailedLoginAttempts);
        Assert.Single(ctx.RefreshTokens.Where(r => r.UserId == user.Id));
    }

    [Fact]
    public async Task RefreshTokenAsync_Invalid_ReturnsUnauthorized()
    {
        var ctx = NewContext();
        var service = CreateService(ctx);
        var result = await service.RefreshTokenAsync(new RefreshTokenRequest { RefreshToken = $"none-{Guid.NewGuid()}" });
        result.ShouldBeUnauthorized();
    }

    [Fact]
    public async Task RefreshTokenAsync_Valid_RevokesOldAndCreatesNew()
    {
        var ctx = NewContext();
        var role = SeedRole(ctx);
        var user = CreateUser(ctx);
        AssignRole(ctx, user, role);
        var oldTokenValue = $"old-{Guid.NewGuid()}";
        var oldToken = IssueRefresh(ctx, user, oldTokenValue, DateTime.UtcNow.AddDays(5));
        var newRefreshToken = $"new-refresh-{Guid.NewGuid()}";
        MockSuccessfulLoginTokens("new-access", newRefreshToken, 10);
        var service = CreateService(ctx);
        var result = await service.RefreshTokenAsync(new RefreshTokenRequest { RefreshToken = oldTokenValue });
        result.ShouldBeSuccess();
        Assert.True(ctx.RefreshTokens.Single(r => r.Id == oldToken.Id).IsRevoked);
        Assert.Contains(ctx.RefreshTokens, r => r.Token == newRefreshToken && !r.IsRevoked);
    }

    [Fact]
    public async Task ChangePasswordAsync_UserNotFound_ReturnsNotFound()
    {
        var ctx = NewContext();
        var service = CreateService(ctx);
        var result = await service.ChangePasswordAsync(Guid.NewGuid(), new ChangePasswordRequest { CurrentPassword = "c", NewPassword = "nN1$Valid", ConfirmNewPassword = "nN1$Valid" });
        result.ShouldBeNotFound();
    }

    [Fact]
    public async Task ChangePasswordAsync_CurrentPasswordIncorrect_ReturnsUnauthorized()
    {
        var ctx = NewContext();
        var user = CreateUser(ctx);
        PasswordHasher.Setup(h => h.VerifyPassword("bad", "hash")).Returns(false);
        var service = CreateService(ctx);
        var result = await service.ChangePasswordAsync(user.Id, new ChangePasswordRequest { CurrentPassword = "bad", NewPassword = "NewValid1$", ConfirmNewPassword = "NewValid1$" });
        result.ShouldBeUnauthorized();
    }

    [Fact]
    public async Task ChangePasswordAsync_Success_RevokesTokens()
    {
        var ctx = NewContext();
        var user = CreateUser(ctx);
        var token = IssueRefresh(ctx, user, $"rt1-{Guid.NewGuid()}", DateTime.UtcNow.AddDays(1));
        PasswordHasher.Setup(h => h.VerifyPassword("old", "hash")).Returns(true);
        // Hashing service is invoked with the new password provided in request; relax to return non-empty string
        PasswordHasher.Setup(h => h.HashPassword(It.IsAny<string>())).Returns<string>(pw => $"hash-{pw}");
        var service = CreateService(ctx);
        var result = await service.ChangePasswordAsync(user.Id, new ChangePasswordRequest { CurrentPassword = "old", NewPassword = "Newer1$Pwd", ConfirmNewPassword = "Newer1$Pwd" });
        result.ShouldBeSuccess();
        Assert.False(string.IsNullOrEmpty(ctx.Users.Single(u => u.Id == user.Id).PasswordHash));
        Assert.True(ctx.RefreshTokens.Single(t => t.Id == token.Id).IsRevoked);
    }

    [Fact]
    public async Task LogoutAsync_RevokesTokensAndSessions()
    {
        var ctx = NewContext();
        var user = CreateUser(ctx);
        IssueRefresh(ctx, user, $"t1-{Guid.NewGuid()}", DateTime.UtcNow.AddDays(1));
        ctx.SaveChanges();
        var service = CreateService(ctx);
        var result = await service.LogoutAsync(user.Id);
        result.ShouldBeSuccess();
        Assert.All(ctx.RefreshTokens.Where(r => r.UserId == user.Id), r => Assert.True(r.IsRevoked));
    }

    [Fact]
    public async Task LogoutFromAllDevicesAsync_UsesSameLogic()
    {
        var ctx = NewContext();
        var user = CreateUser(ctx);
        IssueRefresh(ctx, user, $"t2-{Guid.NewGuid()}");
        var service = CreateService(ctx);
        var result = await service.LogoutFromAllDevicesAsync(user.Id);
        result.ShouldBeSuccess();
    }

    [Fact]
    public async Task LoginAsync_WhenUserInactive_ReturnsUnauthorized()
    {
        var ctx = NewContext();
        var inactiveEmail = GenerateUniqueEmail("inactive");
        CreateUser(ctx, inactiveEmail, active: false);
        PasswordHasher.Setup(h => h.VerifyPassword(It.IsAny<string>(), It.IsAny<string>())).Returns(true);
        var service = CreateService(ctx);
        var result = await service.LoginAsync(new LoginRequest { Email = inactiveEmail, Password = "any" });
        result.ShouldBeUnauthorized();
    }

    [Fact]
    public async Task LoginAsync_WhenAccountLocked_ReturnsUnauthorizedWithoutIncrementingAttempts()
    {
        var ctx = NewContext();
        var lockedEmail = GenerateUniqueEmail("locked");
        var user = CreateUser(ctx, lockedEmail, failedAttempts: 5, lockedUntil: DateTime.UtcNow.AddMinutes(10));
        var service = CreateService(ctx);
        var result = await service.LoginAsync(new LoginRequest { Email = lockedEmail, Password = "anything" });
        result.ShouldBeUnauthorized();
        Assert.Equal(5, ctx.Users.Single(u => u.Id == user.Id).FailedLoginAttempts);
    }

    [Fact]
    public async Task LoginAsync_AfterFiveFailedAttempts_LocksAccount()
    {
        var ctx = NewContext();
        var failEmail = GenerateUniqueEmail("fail5");
        var user = CreateUser(ctx, failEmail);
        PasswordHasher.Setup(h => h.VerifyPassword("bad", "hash")).Returns(false);
        var service = CreateService(ctx);
        for (int i = 0; i < 5; i++)
            await service.LoginAsync(new LoginRequest { Email = failEmail, Password = "bad" });
        var updated = ctx.Users.Single(u => u.Id == user.Id);
        Assert.Equal(5, updated.FailedLoginAttempts);
        Assert.NotNull(updated.LockedOutUntil);
    }

    [Fact]
    public async Task RefreshTokenAsync_WhenUserInactive_ReturnsUnauthorized()
    {
        var ctx = NewContext();
        var role = SeedRole(ctx);
        var user = CreateUser(ctx, active: false);
        AssignRole(ctx, user, role);
        var tokenValue = $"rti-{Guid.NewGuid()}";
        IssueRefresh(ctx, user, tokenValue);
        var service = CreateService(ctx);
        var result = await service.RefreshTokenAsync(new RefreshTokenRequest { RefreshToken = tokenValue });
        result.ShouldBeUnauthorized();
    }

    [Fact]
    public async Task RegisterAsync_EmailConflict_CaseInsensitive()
    {
        var ctx = NewContext();
        var conflictEmail = GenerateUniqueEmail("caseconflict");
        CreateUser(ctx, conflictEmail);
        SeedRole(ctx);
        var service = CreateService(ctx);
        var request = new RegisterUserRequest { Email = conflictEmail.ToUpperInvariant(), Password = "Pass123!", ConfirmPassword = "Pass123!", FirstName = "Z", LastName = "Y" };
        var result = await service.RegisterAsync(request);
        result.ShouldBeConflict();
    }

    [Fact]
    public async Task RefreshTokenAsync_WhenTokenRevoked_ReturnsUnauthorized()
    {
        var ctx = NewContext();
        var user = CreateUser(ctx);
        var revokedToken = $"revoked-{Guid.NewGuid()}";
        IssueRefresh(ctx, user, revokedToken, revoked: true);
        var service = CreateService(ctx);
        var result = await service.RefreshTokenAsync(new RefreshTokenRequest { RefreshToken = revokedToken });
        result.ShouldBeUnauthorized();
    }

    [Fact]
    public async Task RefreshTokenAsync_WhenTokenExpired_ReturnsUnauthorized()
    {
        var ctx = NewContext();
        var user = CreateUser(ctx);
        var expiredToken = $"expired-t-{Guid.NewGuid()}";
        IssueRefresh(ctx, user, expiredToken, DateTime.UtcNow.AddMinutes(-1));
        var service = CreateService(ctx);
        var result = await service.RefreshTokenAsync(new RefreshTokenRequest { RefreshToken = expiredToken });
        result.ShouldBeUnauthorized();
    }

    [Fact]
    public async Task LoginAsync_CaseInsensitiveEmailMatch_Succeeds()
    {
        var ctx = NewContext();
        var role = SeedRole(ctx);
        var caseEmail = GenerateUniqueEmail("CaseLogin");
        var user = CreateUser(ctx, caseEmail);
        AssignRole(ctx, user, role);
        PasswordHasher.Setup(h => h.VerifyPassword("GoodPass1$", "hash")).Returns(true);
        MockSuccessfulLoginTokens("tok", "rtok", 5);
        var service = CreateService(ctx);
        var result = await service.LoginAsync(new LoginRequest { Email = caseEmail.ToUpperInvariant(), Password = "GoodPass1$" });
        result.ShouldBeSuccess();
    }

    [Fact]
    public async Task ChangePasswordAsync_WhenNewSameAsCurrent_CurrentImplementation_AllowsAndResetsTokens()
    {
        var ctx = NewContext();
        var user = CreateUser(ctx);
        PasswordHasher.Setup(h => h.VerifyPassword("SamePass1$", "hash")).Returns(true);
        PasswordHasher.Setup(h => h.HashPassword("SamePass1$")).Returns("hash");
        var service = CreateService(ctx);
        var result = await service.ChangePasswordAsync(user.Id, new ChangePasswordRequest { CurrentPassword = "SamePass1$", NewPassword = "SamePass1$", ConfirmNewPassword = "SamePass1$" });
        result.ShouldBeSuccess();
    }

    [Fact]
    public async Task LogoutAsync_WhenNoTokensOrSessions_IsIdempotentSuccess()
    {
        var ctx = NewContext();
        var user = CreateUser(ctx);
        var service = CreateService(ctx);
        var result = await service.LogoutAsync(user.Id);
        result.ShouldBeSuccess();
    }

    [Fact]
    public async Task RefreshTokenAsync_RevokesOld_SetsRevokedAt()
    {
        var ctx = NewContext();
        var role = SeedRole(ctx);
        var user = CreateUser(ctx);
        AssignRole(ctx, user, role);
        var oldTokenValue = $"oldtok-{Guid.NewGuid()}";
        var old = IssueRefresh(ctx, user, oldTokenValue, DateTime.UtcNow.AddHours(1));
        var newToken = $"newtok-{Guid.NewGuid()}";
        MockSuccessfulLoginTokens("acc", newToken, 15);
        var service = CreateService(ctx);
        var result = await service.RefreshTokenAsync(new RefreshTokenRequest { RefreshToken = oldTokenValue });
        result.ShouldBeSuccess();
        var updated = ctx.RefreshTokens.Single(r => r.Id == old.Id);
        Assert.True(updated.IsRevoked);
        Assert.NotNull(updated.RevokedAt);
    }

    [Fact]
    public async Task ChangePasswordAsync_WithMultipleTokens_RevokesAllAndSetsRevokedAt()
    {
        var ctx = NewContext();
        var user = CreateUser(ctx);
        IssueRefresh(ctx, user, $"t1-{Guid.NewGuid()}", DateTime.UtcNow.AddDays(1));
        IssueRefresh(ctx, user, $"t2-{Guid.NewGuid()}", DateTime.UtcNow.AddDays(2));
        PasswordHasher.Setup(h => h.VerifyPassword("OldPass1$", "hash")).Returns(true);
        PasswordHasher.Setup(h => h.HashPassword("NewPass1$")).Returns("newhash");
        var service = CreateService(ctx);
        var result = await service.ChangePasswordAsync(user.Id, new ChangePasswordRequest { CurrentPassword = "OldPass1$", NewPassword = "NewPass1$", ConfirmNewPassword = "NewPass1$" });
        result.ShouldBeSuccess();
        foreach (var rt in ctx.RefreshTokens.Where(r => r.UserId == user.Id))
        { Assert.True(rt.IsRevoked); Assert.NotNull(rt.RevokedAt); }
    }

    [Fact]
    public async Task VerifyEmailAsync_NotImplemented_Throws()
    {
        var ctx = NewContext();
        var service = CreateService(ctx);
        await Assert.ThrowsAsync<NotImplementedException>(() => service.VerifyEmailAsync("token"));
    }

    [Fact]
    public async Task SendPasswordResetEmailAsync_NotImplemented_Throws()
    {
        var ctx = NewContext();
        var service = CreateService(ctx);
        await Assert.ThrowsAsync<NotImplementedException>(() => service.SendPasswordResetEmailAsync("x@example.com"));
    }

    [Fact]
    public async Task ResetPasswordAsync_NotImplemented_Throws()
    {
        var ctx = NewContext();
        var service = CreateService(ctx);
        await Assert.ThrowsAsync<NotImplementedException>(() => service.ResetPasswordAsync("token", "NewPass1$"));
    }

    [Fact]
    public async Task LogoutFromAllDevicesAsync_MultipleTokensAndSessions()
    {
        var ctx = NewContext();
        var user = CreateUser(ctx);
        IssueRefresh(ctx, user, $"aa-{Guid.NewGuid()}", DateTime.UtcNow.AddDays(1));
        IssueRefresh(ctx, user, $"bb-{Guid.NewGuid()}", DateTime.UtcNow.AddDays(2));

        ctx.SaveChanges();
        var service = CreateService(ctx);
        var result = await service.LogoutFromAllDevicesAsync(user.Id);
        result.ShouldBeSuccess();
        Assert.All(ctx.RefreshTokens.Where(r => r.UserId == user.Id), r => Assert.True(r.IsRevoked));
    }

    [Fact]
    public async Task LoginAsync_WithExpiredLock_ClearsLockAndResetsAttempts()
    {
        var ctx = NewContext();
        var role = SeedRole(ctx);
        var unlockEmail = GenerateUniqueEmail("unlock");
        var user = CreateUser(ctx, unlockEmail, failedAttempts: 2, lockedUntil: DateTime.UtcNow.AddMinutes(-5));
        AssignRole(ctx, user, role);
        PasswordHasher.Setup(h => h.VerifyPassword("GoodPass1$", "hash")).Returns(true);
        MockSuccessfulLoginTokens("tok2", "r2", 10);
        var service = CreateService(ctx);
        var result = await service.LoginAsync(new LoginRequest { Email = unlockEmail, Password = "GoodPass1$" });
        result.ShouldBeSuccess();
        var updated = ctx.Users.Single(u => u.Id == user.Id);
        Assert.Equal(0, updated.FailedLoginAttempts);
        Assert.Null(updated.LockedOutUntil);
    }

    [Fact]
    public async Task LoginAsync_FiltersInactiveRolesBeforeTokenGeneration()
    {
        var ctx = NewContext();
        var activeRole = SeedRole(ctx, GenerateUniqueRoleName("ActiveRole"), true);
        var inactiveRole = SeedRole(ctx, GenerateUniqueRoleName("InactiveRole"), false);
        var user = CreateUser(ctx);
        AssignRole(ctx, user, activeRole); AssignRole(ctx, user, inactiveRole);
        PasswordHasher.Setup(h => h.VerifyPassword("GoodPass1$", "hash")).Returns(true);
        System.Collections.Generic.IEnumerable<Role>? captured = null;
        Jwt.Setup(j => j.GenerateAccessTokenAsync(It.IsAny<User>(), It.IsAny<System.Collections.Generic.IEnumerable<Role>>()))
            .Callback<User, System.Collections.Generic.IEnumerable<Role>>((_, roles) => captured = roles.ToList())
            .ReturnsAsync(("tok3", DateTime.UtcNow.AddMinutes(10), "jti3"));
        Jwt.Setup(j => j.GenerateRefreshToken()).Returns("r3");
        var service = CreateService(ctx);
        var result = await service.LoginAsync(new LoginRequest { Email = user.Email, Password = "GoodPass1$" });
        result.ShouldBeSuccess();
        Assert.Single(captured!);
        Assert.Equal(activeRole.Name, captured!.First().Name);
    }
}
