using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Services;
using Xunit;

namespace RoomixOS.Application.Tests.Auth.Services;

[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class PermissionServiceTests
{
    private (PermissionService svc, Mock<ICurrentUserContext> cur, List<string> permissions) NewService(
        bool isAuthenticated = true,
        IEnumerable<string>? permissions = null,
        IEnumerable<string>? roles = null,
        Guid? tenantId = null,
        Guid? hotelId = null)
    {
        var cur = new Mock<ICurrentUserContext>();
        var userId = Guid.NewGuid();
        var tenant = tenantId ?? Guid.NewGuid();
        var permList = permissions?.ToList() ?? new List<string>();
        var roleList = roles?.ToList() ?? new List<string>();

        cur.SetupGet(c => c.IsAuthenticated).Returns(isAuthenticated);
        cur.SetupGet(c => c.UserId).Returns(userId);
        cur.SetupGet(c => c.TenantId).Returns(tenant);
        cur.SetupGet(c => c.HotelId).Returns(hotelId);
        cur.Setup(c => c.GetPermissionsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(permList);
        cur.SetupGet(c => c.Roles).Returns(roleList);
        cur.Setup(c => c.HasRole(It.IsAny<string>())).Returns<string>(r => roleList.Contains(r));
        cur.Setup(c => c.HasAnyRole(It.IsAny<string[]>())).Returns<string[]>(rs => rs.Any(roleList.Contains));

        var logger = new Mock<ILogger<PermissionService>>();
        var svc = new PermissionService(cur.Object, logger.Object);
        return (svc, cur, permList);
    }

    [Fact]
    public async Task HasPermissionAsync_Unauthenticated_ReturnsFalse()
    {
        var (svc, _, _) = NewService(isAuthenticated: false, permissions: new []{"reports.view"});
        Assert.False(await svc.HasPermissionAsync("reports", "view"));
    }

    [Fact]
    public async Task HasPermissionAsync_Match_ReturnsTrue()
    {
        var (svc, _, _) = NewService(permissions: new []{"reports.view", "users.edit"});
        Assert.True(await svc.HasPermissionAsync("reports", "view"));
        Assert.False(await svc.HasPermissionAsync("reports", "export"));
    }

    [Fact]
    public async Task HasAnyPermissionAsync_AnyMatch()
    {
        var (svc, _, _) = NewService(permissions: new []{"a.x","b.y"});
        Assert.True(await svc.HasAnyPermissionAsync(new[] {"c.z","b.y"}));
        Assert.False(await svc.HasAnyPermissionAsync(new[] {"c.z","d.w"}));
    }

    [Fact]
    public async Task HasAllPermissionsAsync_AllMustMatch()
    {
        var (svc, _, _) = NewService(permissions: new []{"hotel.create","hotel.update","hotel.delete"});
        Assert.True(await svc.HasAllPermissionsAsync(new[] {"hotel.create","hotel.update"}));
        Assert.False(await svc.HasAllPermissionsAsync(new[] {"hotel.create","hotel.publish"}));
    }

    [Fact]
    public async Task EnsurePermissionAsync_MissingThrows()
    {
        var (svc, _, _) = NewService(permissions: new []{"reports.view"});
        await svc.EnsurePermissionAsync("reports","view"); // does not throw
        var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(() => svc.EnsurePermissionAsync("reports","export"));
        Assert.Contains("reports.export", ex.Message);
    }

    [Fact]
    public async Task EnsureAnyPermissionAsync_MissingAllThrows()
    {
        var (svc, _, _) = NewService(permissions: new []{"a.x"});
        await svc.EnsureAnyPermissionAsync(new[] {"a.x","b.y"});
        var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(() => svc.EnsureAnyPermissionAsync(new[] {"c.z","d.w"}));
        Assert.Contains("c.z", ex.Message);
    }

    [Fact]
    public async Task EnsureAllPermissionsAsync_MissingSubsetThrowsListsMissing()
    {
        var (svc, _, _) = NewService(permissions: new []{"a.read","a.write"});
        var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(() => svc.EnsureAllPermissionsAsync(new[] {"a.read","a.write","a.delete"}));
        Assert.Contains("a.delete", ex.Message);
    }

    [Fact]
    public void HasRole_Check()
    {
        var (svc, _, _) = NewService(roles: new []{"Admin","Manager"});
        Assert.True(svc.HasRole("Admin"));
        Assert.False(svc.HasRole("Guest"));
    }

    [Fact]
    public void EnsureRole_MissingThrows()
    {
        var (svc, _, _) = NewService(roles: new []{"Admin"});
        svc.EnsureRole("Admin");
        Assert.Throws<UnauthorizedAccessException>(() => svc.EnsureRole("Manager"));
    }

    [Fact]
    public void TenantAccess_MatchesOnlySameTenant()
    {
        var tenant = Guid.NewGuid();
        var (svc, cur, _) = NewService(tenantId: tenant);
        Assert.True(svc.CanAccessTenant(tenant));
        Assert.False(svc.CanAccessTenant(Guid.NewGuid()));
        svc.EnsureTenantAccess(tenant);
        Assert.Throws<UnauthorizedAccessException>(() => svc.EnsureTenantAccess(Guid.NewGuid()));
    }

    [Fact]
    public void HotelAccess_NullHotelMeansGlobalAccess()
    {
        var (svc, _, _) = NewService(hotelId: null);
        var randomHotel = Guid.NewGuid();
        Assert.True(svc.CanAccessHotel(randomHotel)); // global scope
    }

    [Fact]
    public void HotelAccess_SpecificHotel()
    {
        var hotel = Guid.NewGuid();
        var (svc, _, _) = NewService(hotelId: hotel);
        Assert.True(svc.CanAccessHotel(hotel));
        Assert.False(svc.CanAccessHotel(Guid.NewGuid()));
    }

    [Fact]
    public void EnsureHotelAccess_ThrowsWhenDifferent()
    {
        var hotel = Guid.NewGuid();
        var (svc, _, _) = NewService(hotelId: hotel);
        svc.EnsureHotelAccess(hotel);
        Assert.Throws<UnauthorizedAccessException>(() => svc.EnsureHotelAccess(Guid.NewGuid()));
    }
}
