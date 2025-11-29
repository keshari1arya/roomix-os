using Microsoft.EntityFrameworkCore.Storage;

namespace RoomixOS.Application.Common.Abstractions;

/// <summary>
/// Base interface for all module-specific write database contexts
/// Provides common database operations that all modules need
/// </summary>
public interface IBaseWriteDbContext
{
    /// <summary>
    /// Saves changes to the database
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Number of affected entries</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves changes to the database synchronously
    /// </summary>
    /// <returns>Number of affected entries</returns>
    int SaveChanges();
}

