using Microsoft.EntityFrameworkCore;
using RoomixOS.Domain.Hotels.Entities;
using RoomixOS.Application.Common.Abstractions;

namespace RoomixOS.Application.Hotels.Abstractions;

/// <summary>
/// Hotels module specific write database context interface
/// Provides DbSet access to Hotels entities for write operations
/// </summary>
public interface IHotelsWriteDbContext : IBaseWriteDbContext
{
    // Hotel entities
    DbSet<Hotel> Hotels { get; }
    DbSet<Room> Rooms { get; }
}

