using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Common.Abstractions;
using RoomixOS.Domain.Transport.Entities;

namespace RoomixOS.Application.Transport.Abstractions;

/// <summary>
/// Write database context interface for Transport module
/// </summary>
public interface ITransportWriteDbContext : IBaseWriteDbContext
{
    DbSet<TransportRequest> TransportRequests { get; }
}
