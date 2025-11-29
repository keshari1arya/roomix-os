using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Npgsql;
using Respawn;
using RoomixOS.Application.Abstractions;
using RoomixOS.Infrastructure.Data.Contexts;
using RoomixOS.IntegrationTests.Helpers;
using Testcontainers.PostgreSql;

namespace RoomixOS.IntegrationTests.Fixtures;

/// <summary>
/// Unified integration test fixture that manages a single PostgreSQL container
/// and WebApplicationFactory shared across ALL test classes.
/// This dramatically improves test performance by eliminating redundant container startups.
/// </summary>
public sealed class IntegrationTestFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer;
    private Respawner? _respawner;
    private readonly Guid _testTenantId = Guid.Parse("0f1344e2-6cdd-4a36-ae7c-7ac0b4e9a452");
    private readonly Guid _testUserId = Guid.Parse("12345678-1234-1234-1234-123456789012");

    public string ConnectionString { get; private set; } = string.Empty;
    public Guid TestTenantId => _testTenantId;
    public Guid TestUserId => _testUserId;

    public IntegrationTestFixture()
    {
        _dbContainer = new PostgreSqlBuilder()
            .WithDatabase("roomixos_integration_test")
            .WithUsername("integration_user")
            .WithPassword("integration_password")
            .WithCleanUp(true)
            .Build();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the existing database context registration
            var dbContextDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<RoomixDbContext>));
            if (dbContextDescriptor != null)
                services.Remove(dbContextDescriptor);

            var dbContextServiceDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(RoomixDbContext));
            if (dbContextServiceDescriptor != null)
                services.Remove(dbContextServiceDescriptor);

            // Remove existing ICurrentUserContext registrations
            var currentUserContextDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(ICurrentUserContext));
            if (currentUserContextDescriptor != null)
            {
                services.Remove(currentUserContextDescriptor);
            }

            // Add test-specific ICurrentUserContext that handles both registration and authenticated requests
            services.AddSingleton<ICurrentUserContext>(provider =>
            {
                var httpContextAccessor = provider.GetRequiredService<Microsoft.AspNetCore.Http.IHttpContextAccessor>();
                var serviceProvider = provider.GetRequiredService<IServiceProvider>();
                return new TestCurrentUserContext(httpContextAccessor, serviceProvider, _testTenantId);
            });

            // Add test database context using the shared container's connection string
            services.AddDbContext<RoomixDbContext>(options =>
            {
                options.UseNpgsql(ConnectionString);
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
            });

            // Add JSON converters for tests
            services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new RoomixOS.Api.Converters.TimeOnlyJsonConverter());
            });
        });

        // Use test environment
        builder.UseEnvironment("Test");

        // Configure JWT settings to match the API configuration
        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JWT:SecretKey"] = "YourSuperSecretKeyForJWTTokenGeneration2024!",
                ["JWT:Issuer"] = "RoomixOS",
                ["JWT:Audience"] = "RoomixOS-API",
                ["JWT:ExpiryInMinutes"] = "60"
            });
        });
    }

    public async Task InitializeAsync()
    {
        // Start the PostgreSQL container ONCE for all tests
        await _dbContainer.StartAsync();
        ConnectionString = _dbContainer.GetConnectionString();

        // Ensure database is created and migrated after container starts
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();
        await context.Database.EnsureCreatedAsync();

        // Seed essential data for tests
        await TestDatabaseSeeder.SeedEssentialDataAsync(context, _testTenantId);

        // Verify essential data was seeded correctly
        await VerifySeedDataAsync(context);

        // Initialize Respawner for fast database cleanup
        using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        _respawner = await Respawner.CreateAsync(connection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.Postgres,
            SchemasToInclude = ["public", "auth", "tenant", "restaurant", "guest_services", "guestservices", "notifications", "subscription", "staffops", "staff", "spa", "housekeeping", "maintenance", "transport"],
            TablesToIgnore = [
                "__EFMigrationsHistory"
                // Note: We re-seed essential data before each test class, so we don't preserve seed tables
            ]
        });
    }

    /// <summary>
    /// Resets the database to a clean state and re-seeds essential data.
    /// This ensures each test class starts with fresh, reliable seed data.
    /// </summary>
    public async Task ResetDatabaseAsync()
    {
        if (_respawner == null)
            throw new InvalidOperationException("Integration test fixture not initialized");

        using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        await _respawner.ResetAsync(connection);

        // Re-seed essential data after cleanup
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();
        await TestDatabaseSeeder.SeedEssentialDataAsync(context, _testTenantId);
    }

    /// <summary>
    /// Re-seeds essential data without resetting the database.
    /// Useful when you need to ensure seed data exists without wiping test data.
    /// </summary>
    public async Task EnsureSeedDataAsync()
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();
        await TestDatabaseSeeder.SeedEssentialDataAsync(context, _testTenantId);
    }

    /// <summary>
    /// Creates a new database context for testing
    /// </summary>
    public RoomixDbContext CreateDbContext()
    {
        var mockCurrentUserContext = new Mock<ICurrentUserContext>();
        mockCurrentUserContext.Setup(x => x.TenantId).Returns(_testTenantId);
        mockCurrentUserContext.Setup(x => x.UserId).Returns(_testUserId);

        var options = new DbContextOptionsBuilder<RoomixDbContext>()
            .UseNpgsql(ConnectionString)
            .UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole()))
            .Options;

        return new RoomixDbContext(options, mockCurrentUserContext.Object);
    }

    /// <summary>
    /// Seeds the database with test data
    /// </summary>
    public async Task SeedAsync(params object[] entities)
    {
        await using var context = CreateDbContext();

        foreach (var entity in entities)
        {
            context.Add(entity);
        }

        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Verifies that essential seed data exists in the database
    /// </summary>
    private static async Task VerifySeedDataAsync(RoomixDbContext context)
    {
        // Verify critical roles exist
        var roleNames = new[] { "System Administrator", "Tenant Admin", "Hotel Admin", "New User", "Guest" };
        var roleCount = await context.Roles.CountAsync(r => roleNames.Contains(r.Name));

        if (roleCount < roleNames.Length)
        {
            throw new InvalidOperationException(
                $"Seed data verification failed: Expected {roleNames.Length} roles but found {roleCount}. " +
                "Database seeding may have failed.");
        }

        // Verify permissions exist
        var permissionCount = await context.Permissions.CountAsync();
        if (permissionCount < 30)
        {
            throw new InvalidOperationException(
                $"Seed data verification failed: Expected at least 30 permissions but found {permissionCount}.");
        }

        // Verify tenant exists
        var tenantExists = await context.Tenants.AnyAsync(t => t.Id == Guid.Parse("0f1344e2-6cdd-4a36-ae7c-7ac0b4e9a452"));
        if (!tenantExists)
        {
            throw new InvalidOperationException("Seed data verification failed: Test tenant not found.");
        }

        Console.WriteLine($"✅ Seed data verification passed: {roleCount} roles, {permissionCount} permissions");
    }

    public new async Task DisposeAsync()
    {
        await _dbContainer.StopAsync();
        await _dbContainer.DisposeAsync();
        await base.DisposeAsync();
    }
}
