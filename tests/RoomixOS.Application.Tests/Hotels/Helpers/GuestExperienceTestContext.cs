using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.GuestExperience.Abstractions;
using RoomixOS.Domain.GuestExperience.Entities;

namespace RoomixOS.Application.Tests.Hotels.Helpers;

/// <summary>
/// In-memory database context for GuestExperience testing
/// </summary>
public class GuestExperienceTestContext : DbContext, IGuestExperienceReadDbContext, IGuestExperienceWriteDbContext
{
    public GuestExperienceTestContext(DbContextOptions<GuestExperienceTestContext> options) : base(options) { }

    public DbSet<Guest> Guests { get; set; } = null!;
    public DbSet<GuestLoginSession> GuestLoginSessions { get; set; } = null!;
    public DbSet<QRAccess> QRAccess { get; set; } = null!;
    public DbSet<QRScanLog> QRScanLogs { get; set; } = null!;
    public DbSet<PinResetLog> PinResetLogs { get; set; } = null!;
    public DbSet<ServiceRequest> ServiceRequests { get; set; } = null!;
    public DbSet<ServiceRequestUpdate> ServiceRequestUpdates { get; set; } = null!;
    public DbSet<GuestCart> GuestCarts { get; set; } = null!;
    public DbSet<GuestCartItem> GuestCartItems { get; set; } = null!;

    // IBaseReadDbContext implementation
    public Guid CurrentTenantId { get; set; } = Guid.Parse("11111111-1111-1111-1111-111111111111");

    // IGuestExperienceReadDbContext implementation
    IQueryable<Guest> IGuestExperienceReadDbContext.Guests => Guests.AsNoTracking();
    IQueryable<GuestLoginSession> IGuestExperienceReadDbContext.GuestLoginSessions => GuestLoginSessions.AsNoTracking();
    IQueryable<QRAccess> IGuestExperienceReadDbContext.QRAccess => QRAccess.AsNoTracking();
    IQueryable<QRScanLog> IGuestExperienceReadDbContext.QRScanLogs => QRScanLogs.AsNoTracking();
    IQueryable<PinResetLog> IGuestExperienceReadDbContext.PinResetLogs => PinResetLogs.AsNoTracking();
    IQueryable<ServiceRequest> IGuestExperienceReadDbContext.ServiceRequests => ServiceRequests.AsNoTracking();
    IQueryable<ServiceRequestUpdate> IGuestExperienceReadDbContext.ServiceRequestUpdates => ServiceRequestUpdates.AsNoTracking();
    IQueryable<GuestCart> IGuestExperienceReadDbContext.GuestCarts => GuestCarts.AsNoTracking();
    IQueryable<GuestCartItem> IGuestExperienceReadDbContext.GuestCartItems => GuestCartItems.AsNoTracking();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Guest>().HasKey(g => g.Id);
        modelBuilder.Entity<GuestLoginSession>().HasKey(gls => gls.Id);
        modelBuilder.Entity<QRAccess>().HasKey(qr => qr.Id);
        modelBuilder.Entity<QRScanLog>().HasKey(qrs => qrs.Id);
        modelBuilder.Entity<PinResetLog>().HasKey(prl => prl.Id);
        modelBuilder.Entity<ServiceRequest>().HasKey(sr => sr.Id);
        modelBuilder.Entity<ServiceRequestUpdate>().HasKey(sru => sru.Id);
        modelBuilder.Entity<GuestCart>().HasKey(gc => gc.Id);
        modelBuilder.Entity<GuestCartItem>().HasKey(gci => gci.Id);
    }
}

