using System.Linq;
using RoomixOS.Application.Common.Abstractions;
using RoomixOS.Domain.Laundry.Entities;

namespace RoomixOS.Application.Laundry.Abstractions;

/// <summary>
/// Read-only database context interface for the Laundry module
/// </summary>
public interface ILaundryReadDbContext : IBaseReadDbContext
{
    /// <summary>
    /// Queryable collection of laundry requests
    /// </summary>
    IQueryable<LaundryRequest> LaundryRequests { get; }

    /// <summary>
    /// Queryable collection of laundry items
    /// </summary>
    IQueryable<LaundryItem> LaundryItems { get; }

    /// <summary>
    /// Queryable collection of laundry processing logs
    /// </summary>
    IQueryable<LaundryProcessingLog> LaundryProcessingLogs { get; }
}

