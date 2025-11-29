using RoomixOS.Domain.Assets.Entities;

namespace RoomixOS.Application.Assets.Abstractions;

/// <summary>
/// Read-only database context for Asset operations
/// </summary>
public interface IAssetReadDbContext
{
    /// <summary>
    /// Assets queryable for read operations
    /// </summary>
    IQueryable<Asset> Assets { get; }
}
