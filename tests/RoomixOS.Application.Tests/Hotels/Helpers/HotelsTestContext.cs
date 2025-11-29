using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Hotels.Abstractions;
using RoomixOS.Domain.Hotels.Entities;

namespace RoomixOS.Application.Tests.Hotels.Helpers;

/// <summary>
/// In-memory database context for Hotels testing
/// </summary>
public class HotelsTestContext : DbContext, IHotelsReadDbContext
{
    public HotelsTestContext(DbContextOptions<HotelsTestContext> options) : base(options) { }

    public DbSet<Hotel> Hotels { get; set; } = null!;
    public DbSet<Room> Rooms { get; set; } = null!;

    // IBaseReadDbContext implementation
    public Guid CurrentTenantId { get; set; } = Guid.Parse("11111111-1111-1111-1111-111111111111");

    // IHotelsReadDbContext implementation
    IQueryable<Hotel> IHotelsReadDbContext.Hotels => Hotels.AsNoTracking();
    IQueryable<Room> IHotelsReadDbContext.Rooms => Rooms.AsNoTracking();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Hotel>().HasKey(h => h.Id);
        modelBuilder.Entity<Room>().HasKey(r => r.Id);
    }
}

