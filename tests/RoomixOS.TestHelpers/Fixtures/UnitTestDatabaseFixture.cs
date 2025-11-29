using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Application.Abstractions;
using RoomixOS.Infrastructure.Data.Contexts;

namespace RoomixOS.TestHelpers.Fixtures;

/// <summary>
/// Shared database fixture for unit tests using in-memory database.
/// Implements IClassFixture pattern to share a single database instance across all tests in a class.
/// </summary>
public class UnitTestDatabaseFixture : IDisposable
{
    private readonly string _databaseName;
    private RoomixDbContext? _roomixDbContext;
    private ICurrentUserContext? _currentUserContext;

    public UnitTestDatabaseFixture()
    {
        // Use a single database name per fixture instance (shared across all tests in a class)
        _databaseName = Guid.NewGuid().ToString();
    }

    /// <summary>
    /// Gets or creates a RoomixDbContext instance for the test class.
    /// The same instance is reused across all tests in the class.
    /// </summary>
    public RoomixDbContext GetRoomixDbContext(ICurrentUserContext? currentUserContext = null)
    {
        if (_roomixDbContext != null && !_roomixDbContext.Database.EnsureCreated())
        {
            return _roomixDbContext;
        }

        var context = currentUserContext ?? CreateDefaultCurrentUserContext();
        _currentUserContext = context;

        var options = new DbContextOptionsBuilder<RoomixDbContext>()
            .UseInMemoryDatabase(_databaseName)
            .UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole().SetMinimumLevel(LogLevel.Warning)))
            .Options;

        _roomixDbContext = new RoomixDbContext(options, context);
        _roomixDbContext.Database.EnsureCreated();

        return _roomixDbContext;
    }

    /// <summary>
    /// Creates a new RoomixDbContext with a specific current user context.
    /// Use this when you need a different user context for a specific test.
    /// </summary>
    public RoomixDbContext CreateRoomixDbContext(ICurrentUserContext currentUserContext)
    {
        var options = new DbContextOptionsBuilder<RoomixDbContext>()
            .UseInMemoryDatabase(_databaseName)
            .UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole().SetMinimumLevel(LogLevel.Warning)))
            .Options;

        return new RoomixDbContext(options, currentUserContext);
    }

    /// <summary>
    /// Creates a generic DbContext of type T with in-memory database.
    /// Use this for test-specific contexts like AuthTestContext, RestaurantTestContext, etc.
    /// </summary>
    public T CreateTestContext<T>(DbContextOptions<T>? options = null) where T : DbContext
    {
        if (options != null)
        {
            return (T)Activator.CreateInstance(typeof(T), options)!;
        }

        var defaultOptions = new DbContextOptionsBuilder<T>()
            .UseInMemoryDatabase(_databaseName)
            .UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole().SetMinimumLevel(LogLevel.Warning)))
            .Options;

        return (T)Activator.CreateInstance(typeof(T), defaultOptions)!;
    }

    /// <summary>
    /// Clears all data from the in-memory database.
    /// Useful for resetting state between tests without recreating the database.
    /// </summary>
    public async Task ClearDatabaseAsync()
    {
        if (_roomixDbContext != null)
        {
            // Clear in reverse order of dependencies to avoid foreign key violations
            // Guest Experience entities
            _roomixDbContext.GuestCartItems.RemoveRange(_roomixDbContext.GuestCartItems);
            _roomixDbContext.GuestCarts.RemoveRange(_roomixDbContext.GuestCarts);
            _roomixDbContext.ServiceRequestUpdates.RemoveRange(_roomixDbContext.ServiceRequestUpdates);
            _roomixDbContext.ServiceRequests.RemoveRange(_roomixDbContext.ServiceRequests);
            _roomixDbContext.PinResetLogs.RemoveRange(_roomixDbContext.PinResetLogs);
            _roomixDbContext.QRScanLogs.RemoveRange(_roomixDbContext.QRScanLogs);
            _roomixDbContext.QRAccess.RemoveRange(_roomixDbContext.QRAccess);
            _roomixDbContext.GuestLoginSessions.RemoveRange(_roomixDbContext.GuestLoginSessions);
            _roomixDbContext.Guests.RemoveRange(_roomixDbContext.Guests);
            
            // Restaurant entities
            _roomixDbContext.OrderStatusHistories.RemoveRange(_roomixDbContext.OrderStatusHistories);
            _roomixDbContext.RestaurantOrderItems.RemoveRange(_roomixDbContext.RestaurantOrderItems);
            _roomixDbContext.RestaurantOrders.RemoveRange(_roomixDbContext.RestaurantOrders);
            _roomixDbContext.MenuItems.RemoveRange(_roomixDbContext.MenuItems);
            _roomixDbContext.MenuCategories.RemoveRange(_roomixDbContext.MenuCategories);
            _roomixDbContext.Menus.RemoveRange(_roomixDbContext.Menus);
            _roomixDbContext.Restaurants.RemoveRange(_roomixDbContext.Restaurants);
            
            // Spa entities
            _roomixDbContext.SpaAppointmentAssignments.RemoveRange(_roomixDbContext.SpaAppointmentAssignments);
            _roomixDbContext.SpaDayCapacities.RemoveRange(_roomixDbContext.SpaDayCapacities);
            _roomixDbContext.SpaTreatmentVariants.RemoveRange(_roomixDbContext.SpaTreatmentVariants);
            _roomixDbContext.TherapistSchedules.RemoveRange(_roomixDbContext.TherapistSchedules);
            _roomixDbContext.SpaAppointments.RemoveRange(_roomixDbContext.SpaAppointments);
            _roomixDbContext.Therapists.RemoveRange(_roomixDbContext.Therapists);
            _roomixDbContext.SpaTreatments.RemoveRange(_roomixDbContext.SpaTreatments);
            _roomixDbContext.SpaSettings.RemoveRange(_roomixDbContext.SpaSettings);
            
            // Housekeeping entities
            _roomixDbContext.AmenityRequests.RemoveRange(_roomixDbContext.AmenityRequests);
            _roomixDbContext.CleaningTasks.RemoveRange(_roomixDbContext.CleaningTasks);
            _roomixDbContext.HousekeepingRequests.RemoveRange(_roomixDbContext.HousekeepingRequests);
            
            // Notification entities
            _roomixDbContext.NotificationTemplates.RemoveRange(_roomixDbContext.NotificationTemplates);
            _roomixDbContext.Notifications.RemoveRange(_roomixDbContext.Notifications);
            
            // Hotel entities
            _roomixDbContext.Rooms.RemoveRange(_roomixDbContext.Rooms);
            _roomixDbContext.Hotels.RemoveRange(_roomixDbContext.Hotels);
            
            // Subscription entities
            _roomixDbContext.PackageFeatures.RemoveRange(_roomixDbContext.PackageFeatures);
            _roomixDbContext.TenantSubscriptions.RemoveRange(_roomixDbContext.TenantSubscriptions);
            _roomixDbContext.SubscriptionPackages.RemoveRange(_roomixDbContext.SubscriptionPackages);
            
            // Asset entities
            _roomixDbContext.Assets.RemoveRange(_roomixDbContext.Assets);
            
            // Auth entities (clear after dependencies)
            _roomixDbContext.RolePermissions.RemoveRange(_roomixDbContext.RolePermissions);
            _roomixDbContext.UserPreferences.RemoveRange(_roomixDbContext.UserPreferences);
            _roomixDbContext.RefreshTokens.RemoveRange(_roomixDbContext.RefreshTokens);
            _roomixDbContext.UserRoles.RemoveRange(_roomixDbContext.UserRoles);
            _roomixDbContext.Permissions.RemoveRange(_roomixDbContext.Permissions);
            _roomixDbContext.Departments.RemoveRange(_roomixDbContext.Departments);
            _roomixDbContext.Roles.RemoveRange(_roomixDbContext.Roles);
            _roomixDbContext.Users.RemoveRange(_roomixDbContext.Users);
            
            // Tenant entities (clear last as they may be referenced)
            _roomixDbContext.Tenants.RemoveRange(_roomixDbContext.Tenants);

            await _roomixDbContext.SaveChangesAsync();
        }
    }
    
    /// <summary>
    /// Clears a generic DbContext by removing all entities from all DbSets.
    /// Works with any DbContext type (AuthTestContext, RestaurantTestContext, etc.)
    /// </summary>
    public static async Task ClearContextAsync<T>(T context) where T : DbContext
    {
        if (context == null) return;
        
        // Get all DbSet properties using reflection
        var dbSetProperties = typeof(T)
            .GetProperties()
            .Where(p => p.PropertyType.IsGenericType && 
                       p.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>))
            .ToList();
        
        foreach (var prop in dbSetProperties)
        {
            var dbSet = prop.GetValue(context);
            if (dbSet != null)
            {
                // Use reflection to call RemoveRange on the DbSet
                var entityType = prop.PropertyType.GetGenericArguments()[0];
                var removeRangeMethod = typeof(EntityFrameworkQueryableExtensions)
                    .GetMethods()
                    .First(m => m.Name == "RemoveRange" && 
                               m.GetParameters().Length == 1 &&
                               m.GetParameters()[0].ParameterType.IsGenericType)
                    .MakeGenericMethod(entityType);
                
                // Call RemoveRange(dbSet)
                removeRangeMethod.Invoke(null, new[] { dbSet });
            }
        }
        
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Creates a default ICurrentUserContext mock with test tenant and user IDs.
    /// </summary>
    public static ICurrentUserContext CreateDefaultCurrentUserContext(Guid? tenantId = null, Guid? userId = null)
    {
        var mock = new Mock<ICurrentUserContext>();
        mock.Setup(x => x.TenantId).Returns(tenantId ?? Guid.Parse("0f1344e2-6cdd-4a36-ae7c-7ac0b4e9a452"));
        mock.Setup(x => x.UserId).Returns(userId ?? Guid.Parse("12345678-1234-1234-1234-123456789012"));
        mock.Setup(x => x.IsAuthenticated).Returns(true);
        mock.Setup(x => x.HasRole(It.IsAny<string>())).Returns(true);
        mock.Setup(x => x.HasAnyRole(It.IsAny<string[]>())).Returns(true);
        return mock.Object;
    }

    /// <summary>
    /// Gets the default test tenant ID used by the fixture.
    /// </summary>
    public static Guid DefaultTestTenantId => Guid.Parse("0f1344e2-6cdd-4a36-ae7c-7ac0b4e9a452");

    /// <summary>
    /// Gets the default test user ID used by the fixture.
    /// </summary>
    public static Guid DefaultTestUserId => Guid.Parse("12345678-1234-1234-1234-123456789012");

    /// <summary>
    /// Gets the database name used by this fixture instance.
    /// Useful for creating test-specific contexts that share the same database.
    /// </summary>
    public string DatabaseName => _databaseName;

    public void Dispose()
    {
        _roomixDbContext?.Dispose();
        GC.SuppressFinalize(this);
    }
}

