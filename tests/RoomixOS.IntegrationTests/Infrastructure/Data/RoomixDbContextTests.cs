using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Domain.Hotels.Entities;
using RoomixOS.Domain.Hotels.Enums;
using RoomixOS.IntegrationTests.Base;
using RoomixOS.IntegrationTests.Fixtures;

namespace RoomixOS.IntegrationTests.Infrastructure.Data;

/// <summary>
/// Integration tests for RoomixDbContext
/// </summary>
[Trait("Category", "Integration")]
[Trait("Speed", "Slow")]
public class RoomixDbContextTests : BaseIntegrationTest
{
    public RoomixDbContextTests(IntegrationTestFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public async Task CanCreateDatabase_ShouldSucceed()
    {
        // Act & Assert
        await WithDbContextAsync(async context =>
        {
            // Database is already created by the fixture, just verify connectivity
            var canConnect = await context.Database.CanConnectAsync();
            canConnect.Should().BeTrue();
        });
    }

    [Fact]
    public async Task CanSaveUser_ShouldPersistSuccessfully()
    {
        // Arrange & Act & Assert
        await WithDbContextAsync(async context =>
        {
            // Reset database for clean test
            await ResetDatabaseAsync();
            
            var user = new User
            {
                Id = Guid.NewGuid(),
                TenantId = IntegrationFixture.TestTenantId,
                Email = "test@company.com",
                FirstName = "John",
                LastName = "Doe",
                PasswordHash = "hashed_password",
                PasswordSalt = "salt",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = IntegrationFixture.TestUserId,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = IntegrationFixture.TestUserId
            };

            // Act
            context.Users.Add(user);
            var saveResult = await context.SaveChangesAsync();

            // Assert
            saveResult.Should().Be(1);

            var savedUser = await context.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
            savedUser.Should().NotBeNull();
            savedUser!.Email.Should().Be("test@company.com");
            savedUser.FirstName.Should().Be("John");
            savedUser.LastName.Should().Be("Doe");
        });
    }

    [Fact]
    public async Task CanSaveHotel_ShouldPersistSuccessfully()
    {
        // Arrange & Act & Assert
        await WithDbContextAsync(async context =>
        {
            // Reset database for clean test
            await ResetDatabaseAsync();
            
            var hotel = new Hotel
            {
                Id = Guid.NewGuid(),
                TenantId = IntegrationFixture.TestTenantId,
                Name = "Test Hotel",
                Code = "TH001",
                Type = HotelType.Hotel,
                StarRating = 4,
                Status = HotelStatus.Active,
                IsActive = true,
                AddressLine1 = "123 Main Street",
                City = "Test City",
                State = "Test State",
                Country = "Test Country",
                PostalCode = "12345",
                Phone = "+1-555-123-4567",
                Email = "test@hotel.com",
                CheckInTime = new TimeOnly(15, 0),
                CheckOutTime = new TimeOnly(11, 0),
                Currency = "USD",
                TimeZone = "UTC",
                Services = ServiceDepartments.Restaurant,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = IntegrationFixture.TestUserId,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = IntegrationFixture.TestUserId
            };

            // Act
            context.Hotels.Add(hotel);
            var saveResult = await context.SaveChangesAsync();

            // Assert
            saveResult.Should().Be(1);

            var savedHotel = await context.Hotels.FirstOrDefaultAsync(h => h.Id == hotel.Id);
            savedHotel.Should().NotBeNull();
            savedHotel!.Name.Should().Be("Test Hotel");
            savedHotel.Code.Should().Be("TH001");
            savedHotel.Status.Should().Be(HotelStatus.Active);
            savedHotel.IsActive.Should().BeTrue();
        });
    }

    [Fact]
    public async Task SoftDeletedEntities_ShouldBeFilteredFromQueries()
    {
        // Arrange & Act & Assert
        await WithDbContextAsync(async context =>
        {
            // Reset database for clean test
            await ResetDatabaseAsync();
            
            var user1 = new User
            {
                Id = Guid.NewGuid(),
                TenantId = IntegrationFixture.TestTenantId,
                Email = "user1@company.com",
                FirstName = "John",
                LastName = "Doe",
                PasswordHash = "hash1",
                PasswordSalt = "salt1",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = IntegrationFixture.TestUserId,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = IntegrationFixture.TestUserId
            };

            var user2 = new User
            {
                Id = Guid.NewGuid(),
                TenantId = IntegrationFixture.TestTenantId,
                Email = "user2@company.com",
                FirstName = "Jane",
                LastName = "Smith",
                PasswordHash = "hash2",
                PasswordSalt = "salt2",
                DeletedAt = DateTime.UtcNow, // Soft deleted
                DeletedBy = IntegrationFixture.TestUserId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = IntegrationFixture.TestUserId,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = IntegrationFixture.TestUserId
            };

            context.Users.AddRange(user1, user2);
            await context.SaveChangesAsync();

            // Act
            var activeUsers = await context.Users.ToListAsync();

            // Assert
            activeUsers.Should().HaveCount(1);
            activeUsers.First().Email.Should().Be("user1@company.com");
        });
    }

    [Fact]
    public async Task AuthReadDbContext_ShouldReturnAsNoTracking()
    {
        // Arrange & Act & Assert
        await WithDbContextAsync(async context =>
        {
            // Reset database for clean test
            await ResetDatabaseAsync();
            
            var user = new User
            {
                Id = Guid.NewGuid(),
                TenantId = IntegrationFixture.TestTenantId,
                Email = "test@company.com",
                FirstName = "John",
                LastName = "Doe",
                PasswordHash = "hashed_password",
                PasswordSalt = "salt",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = IntegrationFixture.TestUserId,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = IntegrationFixture.TestUserId
            };

            context.Users.Add(user);
            await context.SaveChangesAsync();

            // Act
            var readContext = (IAuthReadDbContext)context;
            var readUser = await readContext.Users.FirstOrDefaultAsync(u => u.Id == user.Id);

            // Assert
            readUser.Should().NotBeNull();
            var entry = context.Entry(readUser!);
            entry.State.Should().Be(EntityState.Detached);
        });
    }

    

    [Fact]
    public async Task WriteDbContext_ShouldAllowTracking()
    {
        // Arrange & Act & Assert
        await WithDbContextAsync(async context =>
        {
            // Reset database for clean test
            await ResetDatabaseAsync();
            
            var user = new User
            {
                Id = Guid.NewGuid(),
                TenantId = IntegrationFixture.TestTenantId,
                Email = "test@company.com",
                FirstName = "John",
                LastName = "Doe",
                PasswordHash = "hashed_password",
                PasswordSalt = "salt",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = IntegrationFixture.TestUserId,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = IntegrationFixture.TestUserId
            };

            context.Users.Add(user);
            await context.SaveChangesAsync();

            // Act
            var trackedUser = await context.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
            trackedUser!.FirstName = "Jane";

            // Assert
            var entry = context.Entry(trackedUser);
            entry.State.Should().Be(EntityState.Modified);

            var changeResult = await context.SaveChangesAsync();
            changeResult.Should().Be(1);

            var updatedUser = await context.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
            updatedUser!.FirstName.Should().Be("Jane");
        });
    }
}
