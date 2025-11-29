using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Tenant.Subscription.Services;
using RoomixOS.Domain.Tenant.Entities;
using RoomixOS.Domain.Tenant.Subscription.Enums;
using RoomixOS.Infrastructure.Data.Contexts;
using RoomixOS.TestHelpers.Fixtures;

namespace RoomixOS.Application.Tests.Tenant;

/// <summary>
/// Tests for subscription trial validation and edge cases
/// </summary>
[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class SubscriptionServiceTrialTests : IClassFixture<UnitTestDatabaseFixture>
{
    private readonly UnitTestDatabaseFixture _databaseFixture;

    public SubscriptionServiceTrialTests(UnitTestDatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;
    }

    private (SubscriptionService svc, RoomixDbContext ctx, Guid tenantId) NewService()
    {
        var tenantId = Guid.NewGuid();
        var curCtx = new Mock<ICurrentUserContext>();
        curCtx.Setup(c => c.UserId).Returns(Guid.NewGuid());
        curCtx.Setup(c => c.TenantId).Returns(tenantId);
        curCtx.Setup(c => c.IsAuthenticated).Returns(true);
        
        var opts = new DbContextOptionsBuilder<RoomixDbContext>()
            .UseInMemoryDatabase(_databaseFixture.DatabaseName)
            .Options;
        var ctx = new RoomixDbContext(opts, curCtx.Object);
        
        var svc = new SubscriptionService(ctx, ctx, ctx, ctx, curCtx.Object);
        return (svc, ctx, tenantId);
    }

    #region Trial Expiration Tests

    [Fact]
    public async Task GetSubscriptionStatusAsync_TrialExpiredYesterday_ReturnsExpired()
    {
        // Arrange
        var (svc, ctx, tenantId) = NewService();
        var subscription = new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = SubscriptionStatus.Trial,
            StartDate = DateTime.UtcNow.AddDays(-15),
            TrialEndDate = DateTime.UtcNow.AddDays(-1), // Expired yesterday
            PackageId = Guid.NewGuid(),
            PackageTier = PackageTier.Professional,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedBy = Guid.NewGuid()
        };
        ctx.TenantSubscriptions.Add(subscription);
        ctx.SaveChanges();

        // Act
        var result = await svc.GetSubscriptionStatusAsync(tenantId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(SubscriptionStatus.Expired, result.Value);
    }

    [Fact]
    public async Task GetSubscriptionStatusAsync_TrialExpiresToday_ReturnsExpired()
    {
        // Arrange
        var (svc, ctx, tenantId) = NewService();
        var subscription = new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = SubscriptionStatus.Trial,
            StartDate = DateTime.UtcNow.AddDays(-14),
            TrialEndDate = DateTime.UtcNow.AddSeconds(-1), // Just expired
            PackageId = Guid.NewGuid(),
            PackageTier = PackageTier.Professional,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedBy = Guid.NewGuid()
        };
        ctx.TenantSubscriptions.Add(subscription);
        ctx.SaveChanges();

        // Act
        var result = await svc.GetSubscriptionStatusAsync(tenantId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(SubscriptionStatus.Expired, result.Value);
    }

    [Fact]
    public async Task GetSubscriptionStatusAsync_TrialExpiresInFuture_ReturnsTrial()
    {
        // Arrange
        var (svc, ctx, tenantId) = NewService();
        var subscription = new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = SubscriptionStatus.Trial,
            StartDate = DateTime.UtcNow.AddDays(-7),
            TrialEndDate = DateTime.UtcNow.AddDays(7), // Still active
            PackageId = Guid.NewGuid(),
            PackageTier = PackageTier.Professional,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedBy = Guid.NewGuid()
        };
        ctx.TenantSubscriptions.Add(subscription);
        ctx.SaveChanges();

        // Act
        var result = await svc.GetSubscriptionStatusAsync(tenantId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(SubscriptionStatus.Trial, result.Value);
    }

    [Fact]
    public async Task GetSubscriptionStatusAsync_TrialEndDateIsNull_ReturnsTrial()
    {
        // Arrange
        var (svc, ctx, tenantId) = NewService();
        var subscription = new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = SubscriptionStatus.Trial,
            StartDate = DateTime.UtcNow,
            TrialEndDate = null, // No end date set (edge case)
            PackageId = Guid.NewGuid(),
            PackageTier = PackageTier.Professional,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedBy = Guid.NewGuid()
        };
        ctx.TenantSubscriptions.Add(subscription);
        ctx.SaveChanges();

        // Act
        var result = await svc.GetSubscriptionStatusAsync(tenantId);

        // Assert
        Assert.True(result.IsSuccess);
        // When TrialEndDate is null, should return Trial status (not expired)
        Assert.Equal(SubscriptionStatus.Trial, result.Value);
    }

    #endregion

    #region IsSubscriptionActive Tests

    [Fact]
    public async Task IsSubscriptionActiveAsync_ActiveTrialWithFutureEndDate_ReturnsTrue()
    {
        // Arrange
        var (svc, ctx, tenantId) = NewService();
        var subscription = new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = SubscriptionStatus.Trial,
            StartDate = DateTime.UtcNow.AddDays(-5),
            TrialEndDate = DateTime.UtcNow.AddDays(9), // 9 days remaining
            PackageId = Guid.NewGuid(),
            PackageTier = PackageTier.Professional,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedBy = Guid.NewGuid()
        };
        ctx.TenantSubscriptions.Add(subscription);
        ctx.SaveChanges();

        // Act
        var result = await svc.IsSubscriptionActiveAsync(tenantId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value);
    }

    [Fact]
    public async Task IsSubscriptionActiveAsync_ExpiredTrial_ReturnsFalse()
    {
        // Arrange
        var (svc, ctx, tenantId) = NewService();
        var subscription = new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = SubscriptionStatus.Trial,
            StartDate = DateTime.UtcNow.AddDays(-20),
            TrialEndDate = DateTime.UtcNow.AddDays(-5), // Expired 5 days ago
            PackageId = Guid.NewGuid(),
            PackageTier = PackageTier.Professional,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedBy = Guid.NewGuid()
        };
        ctx.TenantSubscriptions.Add(subscription);
        ctx.SaveChanges();

        // Act
        var result = await svc.IsSubscriptionActiveAsync(tenantId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value);
    }

    [Fact]
    public async Task IsSubscriptionActiveAsync_TrialWithNullEndDate_ReturnsFalse()
    {
        // Arrange
        var (svc, ctx, tenantId) = NewService();
        var subscription = new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = SubscriptionStatus.Trial,
            StartDate = DateTime.UtcNow,
            TrialEndDate = null, // Invalid trial state
            PackageId = Guid.NewGuid(),
            PackageTier = PackageTier.Professional,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedBy = Guid.NewGuid()
        };
        ctx.TenantSubscriptions.Add(subscription);
        ctx.SaveChanges();

        // Act
        var result = await svc.IsSubscriptionActiveAsync(tenantId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value); // Should be inactive when TrialEndDate is null
    }

    #endregion

    #region Active Subscription EndDate Tests

    [Fact]
    public async Task GetSubscriptionStatusAsync_ActiveSubscriptionExpired_ReturnsExpired()
    {
        // Arrange
        var (svc, ctx, tenantId) = NewService();
        var subscription = new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = SubscriptionStatus.Active,
            StartDate = DateTime.UtcNow.AddMonths(-2),
            EndDate = DateTime.UtcNow.AddDays(-1), // Expired yesterday
            PackageId = Guid.NewGuid(),
            PackageTier = PackageTier.Professional,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedBy = Guid.NewGuid()
        };
        ctx.TenantSubscriptions.Add(subscription);
        ctx.SaveChanges();

        // Act
        var result = await svc.GetSubscriptionStatusAsync(tenantId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(SubscriptionStatus.Expired, result.Value);
    }

    [Fact]
    public async Task GetSubscriptionStatusAsync_ActiveSubscriptionNullEndDate_ReturnsActive()
    {
        // Arrange
        var (svc, ctx, tenantId) = NewService();
        var subscription = new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = SubscriptionStatus.Active,
            StartDate = DateTime.UtcNow.AddMonths(-1),
            EndDate = null, // No end date (unlimited/ongoing subscription)
            PackageId = Guid.NewGuid(),
            PackageTier = PackageTier.Professional,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedBy = Guid.NewGuid()
        };
        ctx.TenantSubscriptions.Add(subscription);
        ctx.SaveChanges();

        // Act
        var result = await svc.GetSubscriptionStatusAsync(tenantId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(SubscriptionStatus.Active, result.Value);
    }

    [Fact]
    public async Task IsSubscriptionActiveAsync_ActiveSubscriptionWithFutureEndDate_ReturnsTrue()
    {
        // Arrange
        var (svc, ctx, tenantId) = NewService();
        var subscription = new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = SubscriptionStatus.Active,
            StartDate = DateTime.UtcNow.AddMonths(-1),
            EndDate = DateTime.UtcNow.AddMonths(1), // Valid for another month
            PackageId = Guid.NewGuid(),
            PackageTier = PackageTier.Professional,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedBy = Guid.NewGuid()
        };
        ctx.TenantSubscriptions.Add(subscription);
        ctx.SaveChanges();

        // Act
        var result = await svc.IsSubscriptionActiveAsync(tenantId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value);
    }

    #endregion

    #region Invalid Status Tests

    [Fact]
    public async Task IsSubscriptionActiveAsync_CancelledSubscription_ReturnsFalse()
    {
        // Arrange
        var (svc, ctx, tenantId) = NewService();
        var subscription = new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = SubscriptionStatus.Cancelled,
            StartDate = DateTime.UtcNow.AddMonths(-1),
            PackageId = Guid.NewGuid(),
            PackageTier = PackageTier.Professional,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedBy = Guid.NewGuid()
        };
        ctx.TenantSubscriptions.Add(subscription);
        ctx.SaveChanges();

        // Act
        var result = await svc.IsSubscriptionActiveAsync(tenantId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value);
    }

    [Fact]
    public async Task IsSubscriptionActiveAsync_SuspendedSubscription_ReturnsFalse()
    {
        // Arrange
        var (svc, ctx, tenantId) = NewService();
        var subscription = new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = SubscriptionStatus.Suspended,
            StartDate = DateTime.UtcNow.AddMonths(-1),
            PackageId = Guid.NewGuid(),
            PackageTier = PackageTier.Professional,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedBy = Guid.NewGuid()
        };
        ctx.TenantSubscriptions.Add(subscription);
        ctx.SaveChanges();

        // Act
        var result = await svc.IsSubscriptionActiveAsync(tenantId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value);
    }

    [Fact]
    public async Task IsSubscriptionActiveAsync_PaymentFailedSubscription_ReturnsFalse()
    {
        // Arrange
        var (svc, ctx, tenantId) = NewService();
        var subscription = new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = SubscriptionStatus.PaymentFailed,
            StartDate = DateTime.UtcNow.AddMonths(-1),
            PackageId = Guid.NewGuid(),
            PackageTier = PackageTier.Professional,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedBy = Guid.NewGuid()
        };
        ctx.TenantSubscriptions.Add(subscription);
        ctx.SaveChanges();

        // Act
        var result = await svc.IsSubscriptionActiveAsync(tenantId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value);
    }

    #endregion
}
