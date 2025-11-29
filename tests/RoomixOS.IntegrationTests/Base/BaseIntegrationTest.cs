using Microsoft.EntityFrameworkCore;
using RoomixOS.Infrastructure.Data.Contexts;
using RoomixOS.IntegrationTests.Fixtures;

namespace RoomixOS.IntegrationTests.Base;

/// <summary>
/// Base class for integration tests with real database setup.
/// Uses the unified IntegrationTestFixture shared across ALL tests via collection fixture.
/// </summary>
[Collection("IntegrationTests")]
public abstract class BaseIntegrationTest : BaseUnitTest
{
    protected readonly IntegrationTestFixture IntegrationFixture;

    protected BaseIntegrationTest(IntegrationTestFixture integrationFixture)
    {
        IntegrationFixture = integrationFixture;
    }

    /// <summary>
    /// Resets the database to a clean state.
    /// NOTE: With unique test data strategy (GUIDs for all entities), database resets are not needed.
    /// This method is kept for backward compatibility but tests should use unique identifiers instead.
    /// Tests use unique identifiers to prevent conflicts, which is faster and reflects real-world scenarios.
    /// </summary>
    protected async Task ResetDatabaseAsync()
    {
        await IntegrationFixture.ResetDatabaseAsync();
    }

    /// <summary>
    /// Seeds the database with test data
    /// </summary>
    protected async Task SeedDatabaseAsync(params object[] entities)
    {
        await IntegrationFixture.SeedAsync(entities);
    }

    /// <summary>
    /// Executes a function with a fresh database context
    /// </summary>
    protected async Task<T> WithDbContextAsync<T>(Func<RoomixDbContext, Task<T>> action)
    {
        await using var context = IntegrationFixture.CreateDbContext();
        return await action(context);
    }

    /// <summary>
    /// Executes an action with a fresh database context
    /// </summary>
    protected async Task WithDbContextAsync(Func<RoomixDbContext, Task> action)
    {
        await using var context = IntegrationFixture.CreateDbContext();
        await action(context);
    }

    /// <summary>
    /// Verifies that an entity exists in the database
    /// </summary>
    protected async Task<bool> EntityExistsAsync<TEntity>(Guid id) where TEntity : class
    {
        return await WithDbContextAsync(async context =>
        {
            return await context.Set<TEntity>().FindAsync(id) != null;
        });
    }

    /// <summary>
    /// Gets an entity from the database by ID
    /// </summary>
    protected async Task<TEntity?> GetEntityAsync<TEntity>(Guid id) where TEntity : class
    {
        return await WithDbContextAsync(async context =>
        {
            return await context.Set<TEntity>().FindAsync(id);
        });
    }

    /// <summary>
    /// Counts entities in the database
    /// </summary>
    protected async Task<int> CountEntitiesAsync<TEntity>() where TEntity : class
    {
        return await WithDbContextAsync(async context =>
        {
            return await context.Set<TEntity>().CountAsync();
        });
    }
}

/// <summary>
/// Collection definition for sharing IntegrationTestFixture across ALL test classes.
/// This ensures only ONE PostgreSQL container and ONE WebApplicationFactory is created
/// for the entire test run, dramatically improving performance.
/// </summary>
[CollectionDefinition("IntegrationTests")]
public class IntegrationTestCollection : ICollectionFixture<IntegrationTestFixture>
{
    // This class has no code, it just implements ICollectionFixture<IntegrationTestFixture>
    // xUnit will automatically create a single IntegrationTestFixture instance and share it
    // across all test classes that use [Collection("IntegrationTests")]
}
