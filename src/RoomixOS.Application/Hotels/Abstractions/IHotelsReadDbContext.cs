using Microsoft.EntityFrameworkCore;
using RoomixOS.Domain.Hotels.Entities;
using RoomixOS.Application.Common.Abstractions;

namespace RoomixOS.Application.Hotels.Abstractions;

/// <summary>
/// Hotels module specific read-only database context interface
/// Provides IQueryable access to Hotels entities for read operations
/// </summary>
public interface IHotelsReadDbContext : IBaseReadDbContext
{
    // Hotel entities
    IQueryable<Hotel> Hotels { get; }
    IQueryable<Room> Rooms { get; }
}

