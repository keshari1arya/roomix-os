using RoomixOS.Domain.Transport.Entities;

namespace RoomixOS.Application.Transport.Abstractions;

/// <summary>
/// Read-only database context interface for Transport module
/// </summary>
public interface ITransportReadDbContext
{
    IQueryable<TransportRequest> TransportRequests { get; }
}
