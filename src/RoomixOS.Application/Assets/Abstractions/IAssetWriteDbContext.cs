using Microsoft.EntityFrameworkCore;
using RoomixOS.Domain.Assets.Entities;
using RoomixOS.Application.Common.Abstractions;

namespace RoomixOS.Application.Assets.Abstractions;

/// <summary>
/// Write database context for Asset operations
/// </summary>
public interface IAssetWriteDbContext : IBaseWriteDbContext
{
    /// <summary>
    /// Assets DbSet for write operations
    /// </summary>
    DbSet<Asset> Assets { get; }
}
