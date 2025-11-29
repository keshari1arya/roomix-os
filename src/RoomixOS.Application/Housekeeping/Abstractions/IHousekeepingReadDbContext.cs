using System.Linq;
using RoomixOS.Application.Common.Abstractions;
using RoomixOS.Domain.Housekeeping.Entities;

namespace RoomixOS.Application.Housekeeping.Abstractions;

/// <summary>
/// Read-only database context interface for the Housekeeping module
/// </summary>
public interface IHousekeepingReadDbContext : IBaseReadDbContext
{
    /// <summary>
    /// Queryable collection of housekeeping requests
    /// </summary>
    IQueryable<HousekeepingRequest> HousekeepingRequests { get; }

    /// <summary>
    /// Queryable collection of cleaning tasks
    /// </summary>
    IQueryable<CleaningTask> CleaningTasks { get; }

    /// <summary>
    /// Queryable collection of amenity requests
    /// </summary>
    IQueryable<AmenityRequest> AmenityRequests { get; }

    /// <summary>
    /// Queryable collection of status transition logs
    /// </summary>
    IQueryable<HousekeepingRequestStatusLog> StatusLogs { get; }
}

