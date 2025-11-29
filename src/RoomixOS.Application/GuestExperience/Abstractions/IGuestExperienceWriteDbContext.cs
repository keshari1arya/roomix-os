using Microsoft.EntityFrameworkCore;
using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Application.Common.Abstractions;

namespace RoomixOS.Application.GuestExperience.Abstractions;

/// <summary>
/// Guest Experience module specific write database context interface
/// Provides DbSet access to Guest Experience entities for write operations
/// </summary>
public interface IGuestExperienceWriteDbContext : IBaseWriteDbContext
{
    // Guest Experience entities
    DbSet<Guest> Guests { get; }
    DbSet<GuestLoginSession> GuestLoginSessions { get; }
    DbSet<QRAccess> QRAccess { get; }
    DbSet<QRScanLog> QRScanLogs { get; }
    DbSet<PinResetLog> PinResetLogs { get; }
    DbSet<ServiceRequest> ServiceRequests { get; }
    DbSet<ServiceRequestUpdate> ServiceRequestUpdates { get; }
    DbSet<GuestCart> GuestCarts { get; }
    DbSet<GuestCartItem> GuestCartItems { get; }
}