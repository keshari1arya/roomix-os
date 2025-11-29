using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Domain.Tenant.Subscription.Enums;
using RoomixOS.Infrastructure.Data.Contexts;
using RoomixOS.TestHelpers.Fixtures;

namespace RoomixOS.TestHelpers.Base;

/// <summary>
/// Base class for application service unit tests with standardized setup.
/// Provides shared database fixture, common mocks, and helper methods.
/// </summary>
/// <typeparam name="TService">The service type being tested</typeparam>
public abstract class ApplicationServiceTestBase<TService> : BaseUnitTest, IClassFixture<UnitTestDatabaseFixture>
    where TService : class
{
    protected readonly UnitTestDatabaseFixture DatabaseFixture;
    protected readonly Mock<ICurrentUserContext> MockCurrentUserContext;
    protected readonly Mock<ISubscriptionService> MockSubscriptionService;
    protected new readonly Mock<ILogger<TService>> MockLogger;

    protected Guid TestTenantId { get; }
    protected Guid TestUserId { get; }

    protected ApplicationServiceTestBase(UnitTestDatabaseFixture databaseFixture)
    {
        DatabaseFixture = databaseFixture;
        
        // Initialize test IDs
        TestTenantId = UnitTestDatabaseFixture.DefaultTestTenantId;
        TestUserId = UnitTestDatabaseFixture.DefaultTestUserId;

        // Setup common mocks
        MockCurrentUserContext = new Mock<ICurrentUserContext>();
        MockSubscriptionService = new Mock<ISubscriptionService>();
        MockLogger = new Mock<ILogger<TService>>();

        // Configure default mock behaviors
        SetupDefaultMocks();
    }

    /// <summary>
    /// Sets up default mock behaviors. Override to customize for specific test classes.
    /// </summary>
    protected virtual void SetupDefaultMocks()
    {
        MockCurrentUserContext.Setup(x => x.TenantId).Returns(TestTenantId);
        MockCurrentUserContext.Setup(x => x.UserId).Returns(TestUserId);
        MockCurrentUserContext.Setup(x => x.IsAuthenticated).Returns(true);
        MockCurrentUserContext.Setup(x => x.HasRole(It.IsAny<string>())).Returns(true);
        MockCurrentUserContext.Setup(x => x.HasAnyRole(It.IsAny<string[]>())).Returns(true);

        // Default: all features enabled
        MockSubscriptionService
            .Setup(x => x.HasFeatureAsync(It.IsAny<Guid>(), It.IsAny<FeatureType>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));
    }

    /// <summary>
    /// Gets a RoomixDbContext instance from the shared fixture.
    /// </summary>
    protected RoomixDbContext GetDbContext()
    {
        return DatabaseFixture.GetRoomixDbContext(MockCurrentUserContext.Object);
    }

    /// <summary>
    /// Creates a test context of type T (e.g., AuthTestContext, RestaurantTestContext).
    /// </summary>
    protected T CreateTestContext<T>(DbContextOptions<T>? options = null) where T : DbContext
    {
        return DatabaseFixture.CreateTestContext<T>(options);
    }

    /// <summary>
    /// Clears all data from the shared database.
    /// Useful for resetting state between tests.
    /// </summary>
    protected async Task ClearDatabaseAsync()
    {
        await DatabaseFixture.ClearDatabaseAsync();
    }

    /// <summary>
    /// Sets up the subscription service to return a specific feature availability.
    /// </summary>
    protected void SetupFeatureAccess(FeatureType featureType, bool hasAccess)
    {
        MockSubscriptionService
            .Setup(x => x.HasFeatureAsync(TestTenantId, featureType, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(hasAccess));
    }

    /// <summary>
    /// Sets up the current user context with a specific tenant ID.
    /// </summary>
    protected void SetupTenantContext(Guid tenantId, Guid? userId = null)
    {
        MockCurrentUserContext.Setup(x => x.TenantId).Returns(tenantId);
        if (userId.HasValue)
        {
            MockCurrentUserContext.Setup(x => x.UserId).Returns(userId.Value);
        }
    }

    /// <summary>
    /// Sets up the current user context with specific role permissions.
    /// </summary>
    protected void SetupUserRoles(params string[] roles)
    {
        MockCurrentUserContext.Setup(x => x.HasRole(It.Is<string>(r => roles.Contains(r)))).Returns(true);
        MockCurrentUserContext.Setup(x => x.HasAnyRole(It.Is<string[]>(r => r.Any(roles.Contains)))).Returns(true);
    }
}

