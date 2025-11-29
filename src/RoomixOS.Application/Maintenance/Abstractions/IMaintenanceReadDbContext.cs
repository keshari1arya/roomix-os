using System.Linq;
using RoomixOS.Application.Common.Abstractions;
using RoomixOS.Domain.Maintenance.Entities;

namespace RoomixOS.Application.Maintenance.Abstractions;

/// <summary>
/// Read-only database context interface for the Maintenance module
/// </summary>
public interface IMaintenanceReadDbContext : IBaseReadDbContext
{
    /// <summary>
    /// Queryable collection of maintenance requests
    /// </summary>
    IQueryable<MaintenanceRequest> MaintenanceRequests { get; }
}

