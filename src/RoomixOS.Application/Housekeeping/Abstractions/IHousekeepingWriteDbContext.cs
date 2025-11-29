using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Common.Abstractions;
using RoomixOS.Domain.Housekeeping.Entities;

namespace RoomixOS.Application.Housekeeping.Abstractions;

/// <summary>
/// Write database context interface for the Housekeeping module
/// </summary>
public interface IHousekeepingWriteDbContext : IBaseWriteDbContext
{
    /// <summary>
    /// DbSet for housekeeping requests
    /// </summary>
    DbSet<HousekeepingRequest> HousekeepingRequests { get; }

    /// <summary>
    /// DbSet for cleaning tasks
    /// </summary>
    DbSet<CleaningTask> CleaningTasks { get; }

    /// <summary>
    /// DbSet for amenity requests
    /// </summary>
    DbSet<AmenityRequest> AmenityRequests { get; }

    /// <summary>
    /// DbSet for status transition logs
    /// </summary>
    DbSet<HousekeepingRequestStatusLog> StatusLogs { get; }
}

