using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Common.Abstractions;
using RoomixOS.Domain.Laundry.Entities;

namespace RoomixOS.Application.Laundry.Abstractions;

/// <summary>
/// Write database context interface for the Laundry module
/// </summary>
public interface ILaundryWriteDbContext : IBaseWriteDbContext
{
    /// <summary>
    /// DbSet for laundry requests
    /// </summary>
    DbSet<LaundryRequest> LaundryRequests { get; }

    /// <summary>
    /// DbSet for laundry items
    /// </summary>
    DbSet<LaundryItem> LaundryItems { get; }

    /// <summary>
    /// DbSet for laundry processing logs
    /// </summary>
    DbSet<LaundryProcessingLog> LaundryProcessingLogs { get; }
}

