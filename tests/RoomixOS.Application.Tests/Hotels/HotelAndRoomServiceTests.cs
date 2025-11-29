using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using RoomixOS.Infrastructure.Data.Contexts;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Hotels.Services;
using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Tenant.Services;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Assets.Interfaces;
using RoomixOS.Domain.Tenant.Subscription.Entities;
using RoomixOS.Domain.Tenant.Subscription.Enums;
using RoomixOS.Domain.Tenant.Entities;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Hotels.Entities;
using RoomixOS.Domain.Hotels.Enums;
using RoomixOS.Application.Common;
using RoomixOS.TestHelpers.Fixtures;

namespace RoomixOS.Application.Tests.Hotels;

[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class HotelAndRoomServiceTests : IClassFixture<UnitTestDatabaseFixture>
{
    private readonly UnitTestDatabaseFixture _databaseFixture;

    public HotelAndRoomServiceTests(UnitTestDatabaseFixture databaseFixture)
    {
        _databaseFixture = databaseFixture;
    }

    /// <summary>
    /// Generates a unique email address for testing.
    /// </summary>
    private string GenerateUniqueEmail(string? prefix = null)
    {
        return $"{prefix ?? "test"}-{Guid.NewGuid():N}@example.com";
    }

    private (RoomixDbContext ctx, HotelService hotelSvc, RoomService roomSvc, Guid tenantId, Guid userId) NewServices()
    {
        var curCtx = new Mock<ICurrentUserContext>();
        var tenantId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        curCtx.Setup(c => c.TenantId).Returns(tenantId);
        curCtx.Setup(c => c.UserId).Returns(userId);
        curCtx.Setup(c => c.IsAuthenticated).Returns(true);
        curCtx.Setup(c => c.HasRole(It.IsAny<string>())).Returns(true);
        curCtx.Setup(c => c.HasAnyRole(It.IsAny<string[]>())).Returns(true);
        var opts = new DbContextOptionsBuilder<RoomixDbContext>().UseInMemoryDatabase(_databaseFixture.DatabaseName).Options;
        var ctx = new RoomixDbContext(opts, curCtx.Object);
        // seed user + roles
        ctx.Users.Add(new User { Id = userId, Email = GenerateUniqueEmail("howner"), CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true });
        ctx.Roles.Add(new Role { Id = Guid.NewGuid(), Name = RoleNames.TenantAdmin, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, });
        ctx.SubscriptionPackages.Add(new SubscriptionPackage { Id = Guid.NewGuid(), Name = "Basic", Tier = PackageTier.Starter, MonthlyPrice = 50, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
        var tenant = new RoomixOS.Domain.Tenant.Entities.Tenant { Id = tenantId, Name = "Tenant", Domain = "tenant", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Status = RoomixOS.Domain.Tenant.Enums.TenantStatus.PendingHotels };
        ctx.Tenants.Add(tenant);
        ctx.SaveChanges();
        var subSvc = new Mock<ISubscriptionService>();
        var userSvc = new Mock<IUserService>();
        var tenantService = new TenantService(ctx, ctx, ctx, userSvc.Object, curCtx.Object, new LoggerFactory().CreateLogger<TenantService>());
        var assetSvc = new Mock<IAssetService>();
        var hotelSvc = new HotelService(ctx, ctx, ctx, tenantService, curCtx.Object, assetSvc.Object, new LoggerFactory().CreateLogger<HotelService>());
        var roomSvc = new RoomService(ctx, ctx, ctx, curCtx.Object, new LoggerFactory().CreateLogger<RoomService>());
        return (ctx, hotelSvc, roomSvc, tenantId, userId);
    }

    private CreateHotelRequest NewHotel(string code = "HT1") => new()
    {
        Name = "Hotel One",
        Code = code,
        Type = HotelType.Hotel,
        StarRating = 4,
        AddressLine1 = "Addr",
        City = "City",
        State = "State",
        Country = "Country",
        PostalCode = "12345",
        Phone = "+1-555-0000",
        Email = GenerateUniqueEmail("h1"),
        Currency = "USD",
        TimeZone = "UTC",
        CheckInTime = new TimeOnly(15, 0),
        CheckOutTime = new TimeOnly(11, 0)
    };

    private CreateRoomRequest NewRoom(Guid hotelId, string number = "101") => new()
    {
        HotelId = hotelId,
        RoomNumber = number,
        Floor = 1,
        Type = RoomType.Standard,
        BaseRate = 100,
        MaxOccupancy = 2,
        Size = 30,
        Description = "Test room"
    };

    [Fact]
    public async Task CreateHotel_Succeeds_AndProgressUpdatedIfPendingHotels()
    {
        var (ctx, hotelSvc, _, tenantId, _) = NewServices();
        var res = await hotelSvc.CreateHotelAsync(NewHotel());
        Assert.True(res.IsSuccess, res.Error);
        Assert.Single(ctx.Hotels);
        // Onboarding progress becomes 75 when status PendingHotels
        var tenant = ctx.Tenants.Single(t => t.Id == tenantId);
        Assert.Equal(75, tenant.OnboardingProgress);
    }

    [Fact]
    public async Task CreateHotel_DuplicateCode_Conflict()
    {
        var (ctx, hotelSvc, _, _, _) = NewServices();
        var first = await hotelSvc.CreateHotelAsync(NewHotel("DUP"));
        Assert.True(first.IsSuccess, first.Error);
        var second = await hotelSvc.CreateHotelAsync(NewHotel("dup")); // case-insensitive
        Assert.False(second.IsSuccess);
        Assert.Equal("CONFLICT", second.ErrorCode);
    }

    [Fact]
    public async Task GetHotel_NotFound()
    {
        var (_, hotelSvc, _, _, _) = NewServices();
        var res = await hotelSvc.GetHotelAsync(Guid.NewGuid());
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task GetHotels_Pagination()
    {
        var (ctx, hotelSvc, _, _, _) = NewServices();
        for (int i = 0; i < 15; i++) await hotelSvc.CreateHotelAsync(NewHotel("C" + i));
        var page1 = await hotelSvc.GetHotelsAsync(1, 10);
        var page2 = await hotelSvc.GetHotelsAsync(2, 10);
        Assert.Equal(10, page1.Value!.Count());
        Assert.Equal(5, page2.Value!.Count());
    }

    [Fact]
    public async Task UpdateHotel_NotFound()
    {
        var (_, hotelSvc, _, _, _) = NewServices();
        var res = await hotelSvc.UpdateHotelAsync(Guid.NewGuid(), new UpdateHotelRequest { Name = "N" });
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task UpdateHotel_Success()
    {
        var (ctx, hotelSvc, _, _, _) = NewServices();
        var created = await hotelSvc.CreateHotelAsync(NewHotel("UP1"));
        var upd = await hotelSvc.UpdateHotelAsync(created.Value!.Id, new UpdateHotelRequest { Name = "Updated" });
        Assert.True(upd.IsSuccess, upd.Error);
        Assert.Equal("Updated", ctx.Hotels.Single(h => h.Id == created.Value!.Id).Name);
    }

    [Fact]
    public async Task ActivateHotel_NotFound()
    {
        var (_, hotelSvc, _, _, _) = NewServices();
        var res = await hotelSvc.ActivateHotelAsync(Guid.NewGuid());
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task ActivateHotel_SetsActive()
    {
        var (ctx, hotelSvc, _, _, _) = NewServices();
        var created = await hotelSvc.CreateHotelAsync(NewHotel("ACT"));
        var act = await hotelSvc.ActivateHotelAsync(created.Value!.Id);
        Assert.True(act.IsSuccess, act.Error);
        Assert.True(ctx.Hotels.Single().IsActive);
    }

    [Fact]
    public async Task DeactivateHotel_NotFound()
    {
        var (_, hotelSvc, _, _, _) = NewServices();
        var res = await hotelSvc.DeactivateHotelAsync(Guid.NewGuid(), "reason");
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task DeactivateHotel_SetsDraft()
    {
        var (ctx, hotelSvc, _, _, _) = NewServices();
        var created = await hotelSvc.CreateHotelAsync(NewHotel("DEC"));
        await hotelSvc.ActivateHotelAsync(created.Value!.Id);
        var dec = await hotelSvc.DeactivateHotelAsync(created.Value!.Id, "reason");
        Assert.True(dec.IsSuccess, dec.Error);
        Assert.False(ctx.Hotels.Single().IsActive);
    }

    [Fact]
    public async Task DeleteHotel_NotFound()
    {
        var (_, hotelSvc, _, _, _) = NewServices();
        var res = await hotelSvc.DeleteHotelAsync(Guid.NewGuid());
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task DeleteHotel_SoftDeletes()
    {
        var (ctx, hotelSvc, _, _, _) = NewServices();
        var created = await hotelSvc.CreateHotelAsync(NewHotel("DEL"));
        var del = await hotelSvc.DeleteHotelAsync(created.Value!.Id);
        Assert.True(del.IsSuccess, del.Error);
        // Use IgnoreQueryFilters to include soft-deleted entity
        var soft = ctx.Hotels.IgnoreQueryFilters().Single(h => h.Id == created.Value!.Id);
        Assert.False(soft.IsActive);
        Assert.NotNull(soft.DeletedAt);
    }

    [Fact]
    public async Task GetHotelStats_NotFound()
    {
        var (_, hotelSvc, _, _, _) = NewServices();
        var res = await hotelSvc.GetHotelStatsAsync(Guid.NewGuid());
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task GetHotelStats_Success()
    {
        var (_, hotelSvc, _, _, _) = NewServices();
        var created = await hotelSvc.CreateHotelAsync(NewHotel("STS"));
        var stats = await hotelSvc.GetHotelStatsAsync(created.Value!.Id);
        Assert.True(stats.IsSuccess, stats.Error);
        Assert.Equal(created.Value!.Id, stats.Value!.HotelId);
    }

    [Fact]
    public async Task GetHotels_InvalidPagination_Normalized()
    {
        var (_, hotelSvc, _, _, _) = NewServices();
        for (int i = 0; i < 3; i++) await hotelSvc.CreateHotelAsync(NewHotel("IP" + i));
        var res = await hotelSvc.GetHotelsAsync(0, 1000);
        Assert.False(res.IsSuccess);
        Assert.Equal("BAD_REQUEST", res.ErrorCode);
    }

    [Fact]
    public async Task ActivateHotel_Idempotent()
    {
        var (ctx, hotelSvc, _, _, _) = NewServices();
        var created = await hotelSvc.CreateHotelAsync(NewHotel("ACT2"));
        await hotelSvc.ActivateHotelAsync(created.Value!.Id);
        var second = await hotelSvc.ActivateHotelAsync(created.Value!.Id);
        Assert.True(second.IsSuccess, second.Error);
        Assert.True(ctx.Hotels.Single().IsActive);
    }

    [Fact]
    public async Task DeactivateHotel_Idempotent()
    {
        var (ctx, hotelSvc, _, _, _) = NewServices();
        var created = await hotelSvc.CreateHotelAsync(NewHotel("DEC2"));
        await hotelSvc.DeactivateHotelAsync(created.Value!.Id, "r1");
        var second = await hotelSvc.DeactivateHotelAsync(created.Value!.Id, "r2");
        Assert.True(second.IsSuccess, second.Error);
        Assert.False(ctx.Hotels.Single().IsActive);
    }

    // Room tests
    [Fact]
    public async Task CreateRoom_HotelOwnershipMissing_NotFound()
    {
        var (_, _, roomSvc, _, _) = NewServices();
        var res = await roomSvc.CreateRoomAsync(NewRoom(Guid.NewGuid()));
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    private async Task<(RoomixDbContext ctx, RoomService roomSvc, Hotel hotel)> SeedHotelWithRoomService()
    {
        var (ctx, hotelSvc, roomSvc, tenantId, userId) = NewServices();
        var hotelRes = await hotelSvc.CreateHotelAsync(NewHotel("R1"));
        return (ctx, roomSvc, ctx.Hotels.Single(h => h.Id == hotelRes.Value!.Id));
    }

    [Fact]
    public async Task CreateRoom_Succeeds()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var res = await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "201"));
        Assert.True(res.IsSuccess, res.Error);
        Assert.Single(ctx.Rooms);
    }

    [Fact]
    public async Task CreateRoom_DuplicateNumber_Conflict()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "301"));
        var dup = await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "301"));
        Assert.False(dup.IsSuccess);
        Assert.Equal("CONFLICT", dup.ErrorCode);
    }

    [Fact]
    public async Task UpdateRoom_NotFound()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var res = await roomSvc.UpdateRoomAsync(hotel.Id, Guid.NewGuid(), new UpdateRoomRequest { RoomNumber = "999", MaxOccupancy = 2, Type = RoomType.Standard, BaseRate = 120, Size = 25, Description = "upd" });
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task UpdateRoom_Success_NumberChange()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var created = await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "401"));
        var upd = await roomSvc.UpdateRoomAsync(hotel.Id, created.Value!.Id, new UpdateRoomRequest { RoomNumber = "401", MaxOccupancy = 3, Type = RoomType.Deluxe, BaseRate = 150, Size = 28, Description = "upd2" });
        Assert.True(upd.IsSuccess, upd.Error);
        Assert.Equal("401", ctx.Rooms.Single(r => r.Id == created.Value!.Id).Number);
    }

    [Fact]
    public async Task GetRoom_NotFound()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var res = await roomSvc.GetRoomAsync(hotel.Id, Guid.NewGuid());
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task GetRoom_Success()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var created = await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "501"));
        var fetched = await roomSvc.GetRoomAsync(hotel.Id, created.Value!.Id);
        Assert.True(fetched.IsSuccess, fetched.Error);
    }

    [Fact]
    public async Task GetRoomsByHotel_Pagination()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        for (int i = 0; i < 12; i++) await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, (600 + i).ToString()));
        var p1 = await roomSvc.GetRoomsByHotelAsync(hotel.Id, 1, 10);
        var p2 = await roomSvc.GetRoomsByHotelAsync(hotel.Id, 2, 10);
        Assert.Equal(10, p1.Value!.Count);
        Assert.Equal(2, p2.Value!.Count);
    }

    [Fact]
    public async Task DeleteRoom_NotFound()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var res = await roomSvc.DeleteRoomAsync(hotel.Id, Guid.NewGuid());
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task DeleteRoom_SoftDeletion()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var created = await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "701"));
        var del = await roomSvc.DeleteRoomAsync(hotel.Id, created.Value!.Id);
        Assert.True(del.IsSuccess, del.Error);
        Assert.False(ctx.Rooms.Single(r => r.Id == created.Value!.Id).IsActive);
    }

    [Fact]
    public async Task CreateRoom_SameNumberAfterSoftDelete_Conflict()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var first = await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "SD1"));
        await roomSvc.DeleteRoomAsync(hotel.Id, first.Value!.Id);
        var second = await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "SD1"));
        Assert.False(second.IsSuccess);
        Assert.Equal("CONFLICT", second.ErrorCode);
    }

    [Fact]
    public async Task ActivateRoom_NotFound()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var res = await roomSvc.ActivateRoomAsync(hotel.Id, Guid.NewGuid());
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task ActivateRoom_SetsActive()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var created = await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "801"));
        ctx.Rooms.Single().IsActive = false; ctx.SaveChanges();
        var act = await roomSvc.ActivateRoomAsync(hotel.Id, created.Value!.Id);
        Assert.True(act.IsSuccess, act.Error);
        Assert.True(ctx.Rooms.Single(r => r.Id == created.Value!.Id).IsActive);
    }

    [Fact]
    public async Task DeactivateRoom_NotFound()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var res = await roomSvc.DeactivateRoomAsync(hotel.Id, Guid.NewGuid(), "reason");
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task DeactivateRoom_SetsInactive()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var created = await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "901"));
        var dec = await roomSvc.DeactivateRoomAsync(hotel.Id, created.Value!.Id, "out");
        Assert.True(dec.IsSuccess, dec.Error);
        Assert.False(ctx.Rooms.Single(r => r.Id == created.Value!.Id).IsActive);
    }

    [Fact]
    public async Task UpdateRoomStatus_ClearsGuestInfo_WhenAvailable()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var created = await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "1001"));
        var room = ctx.Rooms.Single();
        room.Status = RoomStatus.Occupied; room.GuestPIN = "1234"; room.PINExpiresAt = DateTime.UtcNow.AddHours(1); room.CurrentCheckIn = DateTime.UtcNow; room.CurrentCheckOut = DateTime.UtcNow.AddDays(1); ctx.SaveChanges();
        var upd = await roomSvc.UpdateRoomStatusAsync(hotel.Id, room.Id, RoomStatus.Available);
        Assert.True(upd.IsSuccess, upd.Error);
        var updated = ctx.Rooms.Single();
        Assert.Null(updated.GuestPIN);
        Assert.Null(updated.PINExpiresAt);
        Assert.Null(updated.CurrentCheckIn);
    }

    [Fact]
    public async Task SetRoomMaintenance_NotFound()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var res = await roomSvc.SetRoomMaintenanceAsync(hotel.Id, Guid.NewGuid(), new SetMaintenanceRequest { RequiresMaintenance = true });
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task SetRoomMaintenance_SetsFlags()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var created = await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "1101"));
        var maint = await roomSvc.SetRoomMaintenanceAsync(hotel.Id, created.Value!.Id, new SetMaintenanceRequest { RequiresMaintenance = true });
        Assert.True(maint.IsSuccess, maint.Error);
        Assert.True(ctx.Rooms.Single(r => r.Id == created.Value!.Id).RequiresMaintenanceAttention);
    }

    [Fact]
    public async Task SetRoomMaintenance_ClearsFlags()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var created = await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "1102"));
        await roomSvc.SetRoomMaintenanceAsync(hotel.Id, created.Value!.Id, new SetMaintenanceRequest { RequiresMaintenance = true });
        var clear = await roomSvc.SetRoomMaintenanceAsync(hotel.Id, created.Value!.Id, new SetMaintenanceRequest { RequiresMaintenance = false });
        Assert.True(clear.IsSuccess, clear.Error);
        Assert.False(ctx.Rooms.Single().RequiresMaintenanceAttention);
    }

    [Fact]
    public async Task RecordRoomCleaning_NotFound()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var res = await roomSvc.RecordRoomCleaningAsync(hotel.Id, Guid.NewGuid(), new RecordCleaningRequest());
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task RecordRoomCleaning_SetsTimestamp()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var created = await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "1201"));
        var clean = await roomSvc.RecordRoomCleaningAsync(hotel.Id, created.Value!.Id, new RecordCleaningRequest());
        Assert.True(clean.IsSuccess, clean.Error);
        Assert.NotNull(ctx.Rooms.Single(r => r.Id == created.Value!.Id).LastCleanedAt);
    }

    [Fact]
    public async Task RecordRoomCleaning_MultipleUpdates_TimestampChanges()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var created = await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "1202"));
        var first = await roomSvc.RecordRoomCleaningAsync(hotel.Id, created.Value!.Id, new RecordCleaningRequest());
        var initial = ctx.Rooms.Single(r => r.Id == created.Value!.Id).LastCleanedAt;
        await Task.Delay(5);
        var second = await roomSvc.RecordRoomCleaningAsync(hotel.Id, created.Value!.Id, new RecordCleaningRequest());
        Assert.True(second.IsSuccess, second.Error);
        Assert.True(ctx.Rooms.Single(r => r.Id == created.Value!.Id).LastCleanedAt > initial);
    }

    [Fact]
    public async Task GetRoomsByType_Filters()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "1301"));
        await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "1302"));
        ctx.Rooms.First().Type = RoomType.JuniorSuite; ctx.SaveChanges();
        var suites = await roomSvc.GetRoomsByTypeAsync(hotel.Id, (int)RoomType.JuniorSuite);
        Assert.True(suites.IsSuccess, suites.Error);
        Assert.Single(suites.Value!);
    }

    [Fact]
    public async Task GetAvailableRooms_Filters()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var r1 = await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "1401"));
        var r2 = await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "1402"));
        var room = ctx.Rooms.First(); room.Status = RoomStatus.Maintenance; ctx.SaveChanges();
        var avail = await roomSvc.GetAvailableRoomsAsync(hotel.Id);
        Assert.True(avail.IsSuccess, avail.Error);
        Assert.Single(avail.Value!);
    }

    [Fact]
    public async Task GetRoomByNumber_NotFound()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        var res = await roomSvc.GetRoomByNumberAsync(hotel.Id, "NOPE");
        Assert.False(res.IsSuccess);
        Assert.Equal("NOT_FOUND", res.ErrorCode);
    }

    [Fact]
    public async Task GetRoomByNumber_Success()
    {
        var (ctx, roomSvc, hotel) = await SeedHotelWithRoomService();
        await roomSvc.CreateRoomAsync(NewRoom(hotel.Id, "1501"));
        var res = await roomSvc.GetRoomByNumberAsync(hotel.Id, "1501");
        Assert.True(res.IsSuccess, res.Error);
    }
}
