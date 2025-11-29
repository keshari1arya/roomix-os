using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Respawn;
using RoomixOS.Infrastructure.Data.Contexts;
using Testcontainers.PostgreSql;

namespace RoomixOS.IntegrationTests.Fixtures;

/// <summary>
/// Database fixture for integration tests using TestContainers with PostgreSQL
/// </summary>
public sealed class DatabaseFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer;
    private Respawner? _respawner;
    private readonly Guid _testTenantId = Guid.Parse("0f1344e2-6cdd-4a36-ae7c-7ac0b4e9a452");
    private readonly Guid _testUserId = Guid.Parse("12345678-1234-1234-1234-123456789012");

    public string ConnectionString { get; private set; } = string.Empty;
    public Guid TestTenantId => _testTenantId;
    public Guid TestUserId => _testUserId;

    public DatabaseFixture()
    {
        _dbContainer = new PostgreSqlBuilder()
            .WithDatabase("roomixos_test")
            .WithUsername("test_user")
            .WithPassword("test_password")
            .WithCleanUp(true)
            .Build();
    }

    /// <summary>
    /// Initialize the test database container
    /// </summary>
    public async Task InitializeAsync()
    {
        // Start the PostgreSQL container
        await _dbContainer.StartAsync();
        
        // Get connection string
        ConnectionString = _dbContainer.GetConnectionString();
        
        // Create and initialize the database (skip migrations for tests)
        await using var context = CreateDbContext();
        await context.Database.EnsureCreatedAsync();
        
        // Initialize Respawner for fast database cleanup
        using var connection = new Npgsql.NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        _respawner = await Respawner.CreateAsync(connection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.Postgres,
            SchemasToInclude = ["public", "auth", "tenant", "restaurant", "guest_services", "guestservices", "notifications", "subscription", "staffops", "staff"],
            TablesToIgnore = ["__EFMigrationsHistory"]
        });
    }

    /// <summary>
    /// Creates a new database context for testing
    /// </summary>
    public RoomixDbContext CreateDbContext()
    {
        var mockCurrentUserContext = new Mock<RoomixOS.Application.Abstractions.ICurrentUserContext>();
        mockCurrentUserContext.Setup(x => x.TenantId).Returns(_testTenantId);
        mockCurrentUserContext.Setup(x => x.UserId).Returns(_testUserId);
        
        var options = new DbContextOptionsBuilder<RoomixDbContext>()
            .UseNpgsql(ConnectionString)
            .UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole()))
            .Options;

        return new RoomixDbContext(options, mockCurrentUserContext.Object);
    }

    /// <summary>
    /// Creates a scoped service provider with the test database
    /// </summary>
    public IServiceScope CreateScope()
    {
        var services = new ServiceCollection();
        
        services.AddDbContext<RoomixDbContext>(options =>
            options.UseNpgsql(ConnectionString));
            
        services.AddLogging(builder => builder.AddConsole());

        var serviceProvider = services.BuildServiceProvider();
        return serviceProvider.CreateScope();
    }

    /// <summary>
    /// Resets the database to a clean state (fast cleanup using Respawn)
    /// </summary>
    public async Task ResetDatabaseAsync()
    {
        if (_respawner == null)
            throw new InvalidOperationException("Database fixture not initialized");

        using var connection = new Npgsql.NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        await _respawner.ResetAsync(connection);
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
    /// Executes a function with a fresh database context
    /// </summary>
    public async Task<T> WithDbContextAsync<T>(Func<RoomixDbContext, Task<T>> action)
    {
        await using var context = CreateDbContext();
        return await action(context);
    }

    /// <summary>
    /// Executes an action with a fresh database context
    /// </summary>
    public async Task WithDbContextAsync(Func<RoomixDbContext, Task> action)
    {
        await using var context = CreateDbContext();
        await action(context);
    }

    /// <summary>
    /// Cleanup the test database container
    /// </summary>
    public async Task DisposeAsync()
    {
        await _dbContainer.StopAsync();
        await _dbContainer.DisposeAsync();
    }
}
