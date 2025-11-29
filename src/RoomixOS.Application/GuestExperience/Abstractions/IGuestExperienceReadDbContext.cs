using Microsoft.EntityFrameworkCore;
using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Application.Common.Abstractions;

namespace RoomixOS.Application.GuestExperience.Abstractions;

/// <summary>
/// Guest Experience module specific read-only database context interface
/// Provides IQueryable access to Guest Experience entities for read operations
/// </summary>
public interface IGuestExperienceReadDbContext : IBaseReadDbContext
{
    // Guest Experience entities
    IQueryable<Guest> Guests { get; }
    IQueryable<GuestLoginSession> GuestLoginSessions { get; }
    IQueryable<QRAccess> QRAccess { get; }
    IQueryable<QRScanLog> QRScanLogs { get; }
    IQueryable<PinResetLog> PinResetLogs { get; }
    IQueryable<ServiceRequest> ServiceRequests { get; }
    IQueryable<ServiceRequestUpdate> ServiceRequestUpdates { get; }
    IQueryable<GuestCart> GuestCarts { get; }
    IQueryable<GuestCartItem> GuestCartItems { get; }
}