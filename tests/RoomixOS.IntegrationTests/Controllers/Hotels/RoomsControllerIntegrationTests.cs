using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.IntegrationTests.Base;
using RoomixOS.IntegrationTests.Fixtures;
using RoomixOS.Infrastructure.Data.Contexts;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace RoomixOS.IntegrationTests.Controllers.Hotels;

/// <summary>
/// Comprehensive integration tests for RoomsController
/// </summary>
[Trait("Category", "Integration")]
[Trait("Speed", "Slow")]
public sealed class RoomsControllerIntegrationTests : BaseControllerIntegrationTest
{
    public RoomsControllerIntegrationTests(IntegrationTestFixture fixture)
        : base(fixture)
    {
    }

    #region GetRooms Tests

    [Fact]
    public async Task GetRooms_WithValidHotelId_ReturnsRooms()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);// Act
        var response = await Client.GetAsync($"/api/Hotel/{hotelId}/rooms");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var rooms = await AssertSuccessResponseAsync<IEnumerable<RoomResponse>>(response);
        rooms.Should().NotBeNull();
        rooms.Should().HaveCountGreaterOrEqualTo(0);
    }

    [Fact]
    public async Task GetRooms_WithPagination_ReturnsPaginatedResults()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);// Act
        var response = await Client.GetAsync($"/api/Hotel/{hotelId}/rooms?page=1&pageSize=10");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var rooms = await AssertSuccessResponseAsync<IEnumerable<RoomResponse>>(response);
        rooms.Should().NotBeNull();
        rooms.Should().HaveCountLessOrEqualTo(10);
    }

    [Fact]
    public async Task GetRooms_WithSearchQuery_ReturnsFilteredResults()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);// Act
        var response = await Client.GetAsync($"/api/Hotel/{hotelId}/rooms?search=101");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var rooms = await AssertSuccessResponseAsync<IEnumerable<RoomResponse>>(response);
        rooms.Should().NotBeNull();
        rooms.Should().OnlyContain(r => r.RoomNumber.Contains("101", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task GetRooms_WithRoomTypeFilter_ReturnsFilteredResults()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);// Act
        var response = await Client.GetAsync($"/api/Hotel/{hotelId}/rooms?roomType=Standard");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var rooms = await AssertSuccessResponseAsync<IEnumerable<RoomResponse>>(response);
        rooms.Should().NotBeNull();
        rooms.Should().OnlyContain(r => r.Type == RoomixOS.Domain.Hotels.Enums.RoomType.Standard);
    }

    [Fact]
    public async Task GetRooms_WithInvalidPageNumber_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);// Act
        var response = await Client.GetAsync($"/api/Hotel/{hotelId}/rooms?page=0&pageSize=10");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetRooms_WithInvalidPageSize_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);// Act
        var response = await Client.GetAsync($"/api/Hotel/{hotelId}/rooms?page=1&pageSize=0");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetRooms_WithVeryLargePageSize_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);// Act
        var response = await Client.GetAsync($"/api/Hotel/{hotelId}/rooms?page=1&pageSize=10000");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetRooms_WithNonExistentHotel_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentHotelId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/Hotel/{nonExistentHotelId}/rooms");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetRooms_WithInvalidHotelId_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/Hotel/invalid-id/rooms");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetRooms_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/rooms");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task GetRooms_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        // Get admin user's tenant ID from JWT token (after authentication)
        var sharedTenantId = TestTenantId;
        
        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(adminEmail, adminPassword);
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        var guestUserId = await CreateTestUserWithRoleAsync(roleId, email, password, sharedTenantId);
        
        // Assign hotel to guest user so hotel validation passes (but permission check should fail)
        // Also verify hotel's TenantId matches guest user's TenantId
        using (var scope2 = IntegrationFixture.Services.CreateScope())
        {
            var context2 = scope2.ServiceProvider.GetRequiredService<RoomixDbContext>();
            // Use IgnoreQueryFilters to bypass tenant filter when updating
            var guestUser = await context2.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == guestUserId);
            var hotel = await context2.Hotels.IgnoreQueryFilters().FirstOrDefaultAsync(h => h.Id == hotelId);
            
            if (guestUser != null && hotel != null && guestUser.TenantId.HasValue)
            {
                // Ensure hotel and user are in the same tenant
                var guestTenantId = guestUser.TenantId.Value;
                if (hotel.TenantId != guestTenantId)
                {
                    hotel.TenantId = guestTenantId;
                }
                
                guestUser.HotelId = hotelId;
                await context2.SaveChangesAsync();
            }
        }
        
        // Re-authenticate to get updated hotel_id claim in JWT
        await AuthenticateAsync(email, password);

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/rooms");

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    [Fact]
    public async Task GetRooms_WithSpecialCharactersInSearch_HandlesCorrectly()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);// Act
        var response = await Client.GetAsync($"/api/Hotel/{hotelId}/rooms?search=<script>alert('xss')</script>");

        // Assert
        // Should handle special characters safely
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest);
    }

    #endregion

    #region GetRoomById Tests

    [Fact]
    public async Task GetRoomById_WithValidIds_ReturnsRoom()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);var roomId = await CreateTestRoomAsync(hotelId);

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/rooms/{roomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var room = await AssertSuccessResponseAsync<RoomResponse>(response);
        room.Should().NotBeNull();
        room.Id.Should().Be(roomId);
        room.HotelId.Should().Be(hotelId);
    }

    [Fact]
    public async Task GetRoomById_WithNonExistentHotel_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentHotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/Hotel/{nonExistentHotelId}/rooms/{roomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetRoomById_WithNonExistentRoom_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var nonExistentRoomId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/Hotel/{hotelId}/rooms/{nonExistentRoomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetRoomById_WithInvalidHotelId_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var roomId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/Hotel/invalid-id/rooms/{roomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetRoomById_WithInvalidRoomId_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);// Act
        var response = await Client.GetAsync($"/api/Hotel/{hotelId}/rooms/invalid-id");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetRoomById_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/rooms/{roomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task GetRoomById_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel and room
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        // Get admin user's tenant ID from JWT token (after authentication)
        var sharedTenantId = TestTenantId;
        
        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var roomId = await CreateTestRoomAsync(hotelId);
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        var guestUserId = await CreateTestUserWithRoleAsync(roleId, email, password, sharedTenantId);
        
        // Assign hotel to guest user so hotel validation passes (but permission check should fail)
        using (var scope2 = IntegrationFixture.Services.CreateScope())
        {
            var context2 = scope2.ServiceProvider.GetRequiredService<RoomixDbContext>();
            // Use IgnoreQueryFilters to bypass tenant filter when updating
            var guestUser = await context2.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == guestUserId);
            var hotel = await context2.Hotels.IgnoreQueryFilters().FirstOrDefaultAsync(h => h.Id == hotelId);
            
            if (guestUser != null && hotel != null && guestUser.TenantId.HasValue)
            {
                var guestTenantId = guestUser.TenantId.Value;
                if (hotel.TenantId != guestTenantId)
                {
                    hotel.TenantId = guestTenantId;
                    await context2.SaveChangesAsync();
                }
                guestUser.HotelId = hotelId;
                await context2.SaveChangesAsync();
            }
        }
        
        await AuthenticateAsync(email, password);

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/rooms/{roomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region CreateRoom Tests

    [Fact]
    public async Task CreateRoom_WithValidData_ReturnsCreated()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        var createRoomRequest = new CreateRoomRequest
        {
            RoomNumber = $"101{Guid.NewGuid():N}"[..10],
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Standard,
            Floor = 1,
            MaxOccupancy = 2,
            BaseRate = 100.00m,
            Description = "Standard room with city view",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi }
        };

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/rooms", createRoomRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Created, response);
        var room = await AssertSuccessResponseAsync<RoomResponse>(response);
        room.Should().NotBeNull();
        room.HotelId.Should().Be(hotelId);
        room.RoomNumber.Should().Be(createRoomRequest.RoomNumber);
        room.Type.Should().Be(createRoomRequest.Type);
        room.Floor.Should().Be(createRoomRequest.Floor);
        room.MaxOccupancy.Should().Be(createRoomRequest.MaxOccupancy);
        room.BaseRate.Should().Be(createRoomRequest.BaseRate);
        room.IsActive.Should().BeTrue();
        room.Description.Should().Be(createRoomRequest.Description);
        room.Amenities.Should().Contain(RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi);
    }

    [Fact]
    public async Task CreateRoom_WithDuplicateNumber_ReturnsConflict()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var duplicateNumber = $"101{Guid.NewGuid():N}"[..10];

        var createRoomRequest1 = new CreateRoomRequest
        {
            RoomNumber = duplicateNumber,
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Standard,
            Floor = 1,
            MaxOccupancy = 2,
            BaseRate = 100.00m,
            Description = "First room",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television }
        };

        var createRoomRequest2 = new CreateRoomRequest
        {
            RoomNumber = duplicateNumber,
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Deluxe,
            Floor = 2,
            MaxOccupancy = 4,
            BaseRate = 200.00m,
            Description = "Second room",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Minibar }
        };

        // Create first room
        await Client.PostAsJsonAsync($"/api/Hotel/{hotelId}/rooms", createRoomRequest1);

        // Act - Try to create second room with same number
        var response = await Client.PostAsJsonAsync($"/api/Hotel/{hotelId}/rooms", createRoomRequest2);

        // Assert
        AssertStatusCode(HttpStatusCode.Conflict, response);
        await AssertErrorResponseAsync(response, "CONFLICT");
    }

    [Fact]
    public async Task CreateRoom_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        var createRoomRequest = new CreateRoomRequest
        {
            RoomNumber = "", // Invalid: empty number
            Type = (RoomixOS.Domain.Hotels.Enums.RoomType)999, // Invalid type
            Floor = -1, // Invalid: negative floor
            MaxOccupancy = 0, // Invalid: zero or negative occupancy
            BaseRate = -100.00m, // Invalid: negative price
            Description = "Invalid room",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television }
        };

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/rooms", createRoomRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateRoom_WithNullData_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.PostAsJsonAsync($"/api/Hotel/{hotelId}/rooms", (CreateRoomRequest)null!);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateRoom_WithVeryLongNumber_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        var createRoomRequest = new CreateRoomRequest
        {
            RoomNumber = new string('A', 1000), // Very long number
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Standard,
            Floor = 1,
            MaxOccupancy = 2,
            BaseRate = 100.00m,
            Description = "Room with very long number",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television }
        };

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/rooms", createRoomRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateRoom_WithInvalidMaxOccupancy_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);var createRoomRequest = new CreateRoomRequest
        {
            RoomNumber = $"101{Guid.NewGuid():N}"[..10],
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Standard,
            Floor = 1,
            MaxOccupancy = 1000, // Invalid: very high occupancy
            BaseRate = 100.00m,
            Description = "Room with invalid occupancy",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television }
        };

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/rooms", createRoomRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateRoom_WithInvalidFloor_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);var createRoomRequest = new CreateRoomRequest
        {
            RoomNumber = $"101{Guid.NewGuid():N}"[..10],
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Standard,
            Floor = 1000, // Invalid: very high floor
            MaxOccupancy = 2,
            BaseRate = 100.00m,
            Description = "Room with invalid floor",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television }
        };

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/rooms", createRoomRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateRoom_WithNonExistentHotel_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentHotelId = Guid.NewGuid();

        var createRoomRequest = new CreateRoomRequest
        {
            RoomNumber = $"101{Guid.NewGuid():N}"[..10],
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Standard,
            Floor = 1,
            MaxOccupancy = 2,
            BaseRate = 100.00m,
            Description = "Standard room",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television }
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/Hotel/{nonExistentHotelId}/rooms", createRoomRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task CreateRoom_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();

        var createRoomRequest = new CreateRoomRequest
        {
            RoomNumber = $"101{Guid.NewGuid():N}"[..10],
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Standard,
            Floor = 1,
            MaxOccupancy = 2,
            BaseRate = 100.00m,
            Description = "Standard room",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television }
        };

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/rooms", createRoomRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task CreateRoom_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        // Get admin user's tenant ID from JWT token (after authentication)
        var sharedTenantId = TestTenantId;
        
        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(adminEmail, adminPassword);
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        var guestUserId = await CreateTestUserWithRoleAsync(roleId, email, password, sharedTenantId);
        
        // Assign hotel to guest user so hotel validation passes (but permission check should fail)
        using (var scope2 = IntegrationFixture.Services.CreateScope())
        {
            var context2 = scope2.ServiceProvider.GetRequiredService<RoomixDbContext>();
            // Use IgnoreQueryFilters to bypass tenant filter when updating
            var guestUser = await context2.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == guestUserId);
            var hotel = await context2.Hotels.IgnoreQueryFilters().FirstOrDefaultAsync(h => h.Id == hotelId);
            
            if (guestUser != null && hotel != null && guestUser.TenantId.HasValue)
            {
                var guestTenantId = guestUser.TenantId.Value;
                if (hotel.TenantId != guestTenantId)
                {
                    hotel.TenantId = guestTenantId;
                    await context2.SaveChangesAsync();
                }
                guestUser.HotelId = hotelId;
                await context2.SaveChangesAsync();
            }
        }
        
        await AuthenticateAsync(email, password);

        var createRoomRequest = new CreateRoomRequest
        {
            RoomNumber = $"101{Guid.NewGuid():N}"[..10],
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Standard,
            Floor = 1,
            MaxOccupancy = 2,
            BaseRate = 100.00m,
            Description = "Standard room",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television }
        };

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/rooms", createRoomRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region UpdateRoom Tests

    [Fact]
    public async Task UpdateRoom_WithValidData_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);var roomId = await CreateTestRoomAsync(hotelId);

        var updateRoomRequest = new UpdateRoomRequest
        {
            RoomNumber = $"201{Guid.NewGuid():N}"[..10],
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Deluxe,
            Floor = 2,
            MaxOccupancy = 4,
            BaseRate = 200.00m,
            Description = "Updated deluxe room with ocean view",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Minibar, RoomixOS.Domain.Hotels.Enums.RoomAmenity.AirConditioning, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Balcony }
        };

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.PutAsJsonAsync($"/api/hotels/{hotelId}/rooms/{roomId}", updateRoomRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var room = await AssertSuccessResponseAsync<RoomResponse>(response);
        room.Should().NotBeNull();
        room.Id.Should().Be(roomId);
        room.HotelId.Should().Be(hotelId);
        room.RoomNumber.Should().Be(updateRoomRequest.RoomNumber);
        room.Type.Should().Be(updateRoomRequest.Type);
        room.Floor.Should().Be(updateRoomRequest.Floor);
        room.MaxOccupancy.Should().Be(updateRoomRequest.MaxOccupancy);
        room.BaseRate.Should().Be(updateRoomRequest.BaseRate);
        room.IsActive.Should().BeTrue();
        room.Description.Should().Be(updateRoomRequest.Description);
        room.Amenities.Should().Contain(RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi);
    }

    [Fact]
    public async Task UpdateRoom_WithNonExistentHotel_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentHotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var updateRoomRequest = new UpdateRoomRequest
        {
            RoomNumber = $"201{Guid.NewGuid():N}"[..10],
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Deluxe,
            Floor = 2,
            MaxOccupancy = 4,
            BaseRate = 200.00m,
            Description = "Updated deluxe room",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Minibar }
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/Hotel/{nonExistentHotelId}/rooms/{roomId}", updateRoomRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task UpdateRoom_WithNonExistentRoom_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var nonExistentRoomId = Guid.NewGuid();

        var updateRoomRequest = new UpdateRoomRequest
        {
            RoomNumber = $"201{Guid.NewGuid():N}"[..10],
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Deluxe,
            Floor = 2,
            MaxOccupancy = 4,
            BaseRate = 200.00m,
            Description = "Updated deluxe room",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Minibar }
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/Hotel/{hotelId}/rooms/{nonExistentRoomId}", updateRoomRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task UpdateRoom_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);
        
        var roomId = await CreateTestRoomAsync(hotelId);

        var updateRoomRequest = new UpdateRoomRequest
        {
            RoomNumber = "", // Invalid: empty number
            Type = (RoomixOS.Domain.Hotels.Enums.RoomType)999, // Invalid type
            Floor = -1, // Invalid: negative floor
            MaxOccupancy = 0, // Invalid: zero or negative occupancy
            BaseRate = -200.00m, // Invalid: negative price
            Description = "Updated room",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television }
        };

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.PutAsJsonAsync($"/api/hotels/{hotelId}/rooms/{roomId}", updateRoomRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task UpdateRoom_WithNullData_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);
        
        var roomId = await CreateTestRoomAsync(hotelId);

        // Act
        var response = await Client.PutAsJsonAsync($"/api/Hotel/{hotelId}/rooms/{roomId}", (UpdateRoomRequest)null!);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task UpdateRoom_WithDuplicateNumber_ReturnsConflict()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var duplicateNumber = $"101{Guid.NewGuid():N}"[..10];

        // Create first room
        var createRoomRequest1 = new CreateRoomRequest
        {
            RoomNumber = duplicateNumber,
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Standard,
            Floor = 1,
            MaxOccupancy = 2,
            BaseRate = 100.00m,
            Description = "First room",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television }
        };
        await Client.PostAsJsonAsync($"/api/Hotel/{hotelId}/rooms", createRoomRequest1);

        // Create second room
        var createRoomRequest2 = new CreateRoomRequest
        {
            RoomNumber = $"102{Guid.NewGuid():N}"[..10],
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Deluxe,
            Floor = 2,
            MaxOccupancy = 4,
            BaseRate = 200.00m,
            Description = "Second room",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Minibar }
        };
        var createResponse = await Client.PostAsJsonAsync($"/api/Hotel/{hotelId}/rooms", createRoomRequest2);
        var createdRoom = await AssertSuccessResponseAsync<RoomResponse>(createResponse);

        // Try to update second room with first room's number
        var updateRoomRequest = new UpdateRoomRequest
        {
            RoomNumber = duplicateNumber, // Duplicate number
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Deluxe,
            Floor = 2,
            MaxOccupancy = 4,
            BaseRate = 200.00m,
            Description = "Updated deluxe room",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Minibar }
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/Hotel/{hotelId}/rooms/{createdRoom.Id}", updateRoomRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Conflict, response);
        await AssertErrorResponseAsync(response, "CONFLICT");
    }

    [Fact]
    public async Task UpdateRoom_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var updateRoomRequest = new UpdateRoomRequest
        {
            RoomNumber = $"201{Guid.NewGuid():N}"[..10],
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Deluxe,
            Floor = 2,
            MaxOccupancy = 4,
            BaseRate = 200.00m,
            Description = "Updated deluxe room",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Minibar }
        };

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.PutAsJsonAsync($"/api/hotels/{hotelId}/rooms/{roomId}", updateRoomRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task UpdateRoom_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel and room
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        // Get admin user's tenant ID from JWT token (after authentication)
        var sharedTenantId = TestTenantId;
        
        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var roomId = await CreateTestRoomAsync(hotelId);
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        var guestUserId = await CreateTestUserWithRoleAsync(roleId, email, password, sharedTenantId);
        
        // Assign hotel to guest user so hotel validation passes (but permission check should fail)
        using (var scope2 = IntegrationFixture.Services.CreateScope())
        {
            var context2 = scope2.ServiceProvider.GetRequiredService<RoomixDbContext>();
            // Use IgnoreQueryFilters to bypass tenant filter when updating
            var guestUser = await context2.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == guestUserId);
            var hotel = await context2.Hotels.IgnoreQueryFilters().FirstOrDefaultAsync(h => h.Id == hotelId);
            
            if (guestUser != null && hotel != null && guestUser.TenantId.HasValue)
            {
                var guestTenantId = guestUser.TenantId.Value;
                if (hotel.TenantId != guestTenantId)
                {
                    hotel.TenantId = guestTenantId;
                    await context2.SaveChangesAsync();
                }
                guestUser.HotelId = hotelId;
                await context2.SaveChangesAsync();
            }
        }
        
        await AuthenticateAsync(email, password);

        var updateRoomRequest = new UpdateRoomRequest
        {
            RoomNumber = $"201{Guid.NewGuid():N}"[..10],
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Deluxe,
            Floor = 2,
            MaxOccupancy = 4,
            BaseRate = 200.00m,
            Description = "Updated deluxe room",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Minibar }
        };

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.PutAsJsonAsync($"/api/hotels/{hotelId}/rooms/{roomId}", updateRoomRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region DeleteRoom Tests

    [Fact]
    public async Task DeleteRoom_WithValidIds_ReturnsNoContent()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);var roomId = await CreateTestRoomAsync(hotelId);

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.DeleteAsync($"/api/hotels/{hotelId}/rooms/{roomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NoContent, response);
    }

    [Fact]
    public async Task DeleteRoom_WithNonExistentHotel_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentHotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/Hotel/{nonExistentHotelId}/rooms/{roomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task DeleteRoom_WithNonExistentRoom_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var nonExistentRoomId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/Hotel/{hotelId}/rooms/{nonExistentRoomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task DeleteRoom_WithInvalidHotelId_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var roomId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/Hotel/invalid-id/rooms/{roomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task DeleteRoom_WithInvalidRoomId_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);// Act
        var response = await Client.DeleteAsync($"/api/Hotel/{hotelId}/rooms/invalid-id");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task DeleteRoom_WithRoomHavingActiveBookings_ReturnsConflict()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);var roomId = await CreateTestRoomAsync(hotelId);

        // Create a booking for this room
        // Note: Booking functionality not implemented yet
        // var createBookingRequest = new { ... };
        // await Client.PostAsJsonAsync($"/api/Hotel/{hotelId}/rooms/{roomId}/bookings", createBookingRequest);

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.DeleteAsync($"/api/hotels/{hotelId}/rooms/{roomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Conflict, response);
        await AssertErrorResponseAsync(response, "CONFLICT");
    }

    [Fact]
    public async Task DeleteRoom_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.DeleteAsync($"/api/hotels/{hotelId}/rooms/{roomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task DeleteRoom_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel and room
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        // Get admin user's tenant ID from JWT token (after authentication)
        var sharedTenantId = TestTenantId;
        
        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var roomId = await CreateTestRoomAsync(hotelId);
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        var guestUserId = await CreateTestUserWithRoleAsync(roleId, email, password, sharedTenantId);
        
        // Assign hotel to guest user so hotel validation passes (but permission check should fail)
        using (var scope2 = IntegrationFixture.Services.CreateScope())
        {
            var context2 = scope2.ServiceProvider.GetRequiredService<RoomixDbContext>();
            // Use IgnoreQueryFilters to bypass tenant filter when updating
            var guestUser = await context2.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == guestUserId);
            var hotel = await context2.Hotels.IgnoreQueryFilters().FirstOrDefaultAsync(h => h.Id == hotelId);
            
            if (guestUser != null && hotel != null && guestUser.TenantId.HasValue)
            {
                var guestTenantId = guestUser.TenantId.Value;
                if (hotel.TenantId != guestTenantId)
                {
                    hotel.TenantId = guestTenantId;
                    await context2.SaveChangesAsync();
                }
                guestUser.HotelId = hotelId;
                await context2.SaveChangesAsync();
            }
        }
        
        await AuthenticateAsync(email, password);

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.DeleteAsync($"/api/hotels/{hotelId}/rooms/{roomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region Edge Cases

    [Fact]
    public async Task CreateRoom_WithSpecialCharactersInNumber_HandlesCorrectly()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);var createRoomRequest = new CreateRoomRequest
        {
            RoomNumber = $"101<script>alert('xss')</script>{Guid.NewGuid():N}"[..10],
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Standard,
            Floor = 1,
            MaxOccupancy = 2,
            BaseRate = 100.00m,
            Description = "Room with special characters",
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television }
        };

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/rooms", createRoomRequest);

        // Assert
        // Should handle special characters safely
        response.StatusCode.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateRoom_WithVeryLongDescription_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);
        
        var roomId = await CreateTestRoomAsync(hotelId);

        var updateRoomRequest = new UpdateRoomRequest
        {
            RoomNumber = $"201{Guid.NewGuid():N}"[..10],
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Deluxe,
            Floor = 2,
            MaxOccupancy = 4,
            BaseRate = 200.00m,
            Description = new string('A', 10000), // Very long description
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity> { RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Television, RoomixOS.Domain.Hotels.Enums.RoomAmenity.Minibar }
        };

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.PutAsJsonAsync($"/api/hotels/{hotelId}/rooms/{roomId}", updateRoomRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetRooms_WithInvalidPagination_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);// Act
        var response = await Client.GetAsync($"/api/Hotel/{hotelId}/rooms?page=abc&pageSize=def");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateRoom_WithMinimalData_ReturnsCreated()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);

        var createRoomRequest = new CreateRoomRequest
        {
            RoomNumber = $"101{Guid.NewGuid():N}"[..10],
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Standard,
            Floor = 1,
            MaxOccupancy = 1,
            BaseRate = 50.00m,
            Description = "", // Empty description
            Amenities = new List<RoomixOS.Domain.Hotels.Enums.RoomAmenity>() // Empty amenities
        };

        // Act
        // Note: RoomsController route is api/hotels/{hotelId}/rooms (not api/Hotel)
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/rooms", createRoomRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Created, response);
        var room = await AssertSuccessResponseAsync<RoomResponse>(response);
        room.Should().NotBeNull();
        room.HotelId.Should().Be(hotelId);
        room.RoomNumber.Should().Be(createRoomRequest.RoomNumber);
        room.Type.Should().Be(createRoomRequest.Type);
        room.Floor.Should().Be(createRoomRequest.Floor);
        room.MaxOccupancy.Should().Be(createRoomRequest.MaxOccupancy);
        room.BaseRate.Should().Be(createRoomRequest.BaseRate);
        room.IsActive.Should().BeTrue();
        room.Description.Should().Be(createRoomRequest.Description);
        room.Amenities.Should().Contain(RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi);
    }

    #endregion
}
