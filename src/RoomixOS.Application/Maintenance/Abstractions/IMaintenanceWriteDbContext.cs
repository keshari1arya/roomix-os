using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Common.Abstractions;
using RoomixOS.Domain.Maintenance.Entities;

namespace RoomixOS.Application.Maintenance.Abstractions;

/// <summary>
/// Write database context interface for the Maintenance module
/// </summary>
public interface IMaintenanceWriteDbContext : IBaseWriteDbContext
{
    /// <summary>
    /// Collection of maintenance requests for write operations
    /// </summary>
    DbSet<MaintenanceRequest> MaintenanceRequests { get; }
}

