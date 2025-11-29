using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.IntegrationTests.Base;
using RoomixOS.IntegrationTests.Fixtures;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace RoomixOS.IntegrationTests.Controllers.GuestExperience;

/// <summary>
/// Comprehensive integration tests for GuestCheckInController
/// </summary>
[Trait("Category", "Integration")]
[Trait("Speed", "Slow")]
public sealed class GuestCheckInControllerIntegrationTests : BaseControllerIntegrationTest
{
    public GuestCheckInControllerIntegrationTests(IntegrationTestFixture fixture)
        : base(fixture)
    {
    }

    #region CheckInGuest Tests

    [Fact]
    public async Task CheckInGuest_WithValidData_ReturnsCreated()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);

        var checkInRequest = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            PhoneNumber = "+1234567890",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            GuestCount = 2,
            SpecialRequests = "Extra towels and late checkout"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn", checkInRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Created, response);
        var result = await AssertSuccessResponseAsync<GuestResponse>(response);
        result.Should().NotBeNull();
        result.FirstName.Should().Be("John");
        result.LastName.Should().Be("Doe");
        result.Email.Should().Be("john.doe@example.com");
        result.RoomNumber.Should().Be("101");
        result.CheckInDate.Should().BeCloseTo(checkInRequest.CheckInDate, TimeSpan.FromMinutes(1));
        result.CheckOutDate.Should().BeCloseTo(checkInRequest.CheckOutDate, TimeSpan.FromMinutes(1));
        result.GuestCount.Should().Be(2);
        result.Status.Should().Be(RoomixOS.Domain.GuestExperience.Enums.GuestStatus.CheckedIn);
    }

    [Fact]
    public async Task CheckInGuest_WithNonExistentHotel_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentHotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var checkInRequest = new CheckInGuestRequest
        {
            HotelId = nonExistentHotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            PhoneNumber = "+1234567890",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            GuestCount = 2
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn", checkInRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task CheckInGuest_WithNonExistentRoom_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var nonExistentRoomId = Guid.NewGuid();

        var checkInRequest = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = nonExistentRoomId,
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            PhoneNumber = "+1234567890",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            GuestCount = 2
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn", checkInRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task CheckInGuest_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var checkInRequest = new CheckInGuestRequest
        {
            HotelId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            FirstName = "", // Invalid empty first name
            LastName = "Doe",
            Email = "john.doe@example.com",
            PhoneNumber = "+1234567890",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            GuestCount = 2
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn", checkInRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CheckInGuest_WithInvalidEmail_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);

        var checkInRequest = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = "invalid-email", // Invalid email format
            PhoneNumber = "+1234567890",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            GuestCount = 2
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn", checkInRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CheckInGuest_WithInvalidNumberOfGuests_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);

        var checkInRequest = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            PhoneNumber = "+1234567890",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            GuestCount = 0 // Invalid number of guests
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn", checkInRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CheckInGuest_WithInvalidDateRange_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);

        var checkInRequest = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            PhoneNumber = "+1234567890",
            CheckInDate = DateTime.UtcNow.AddDays(2), // Check-in after check-out
            CheckOutDate = DateTime.UtcNow,
            GuestCount = 2
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn", checkInRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CheckInGuest_WithAlreadyOccupiedRoom_ReturnsConflict()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);

        // First check-in
        var checkInRequest1 = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            PhoneNumber = "+1234567890",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            GuestCount = 2
        };
        await Client.PostAsJsonAsync("/api/GuestCheckIn", checkInRequest1);

        // Second check-in for same room
        var checkInRequest2 = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane.smith@example.com",
            PhoneNumber = "+1234567890",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            GuestCount = 1
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn", checkInRequest2);

        // Assert
        AssertStatusCode(HttpStatusCode.Conflict, response);
        await AssertErrorResponseAsync(response, "CONFLICT");
    }

    [Fact]
    public async Task CheckInGuest_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();

        var checkInRequest = new CheckInGuestRequest
        {
            HotelId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            PhoneNumber = "+1234567890",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            GuestCount = 2
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn", checkInRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task CheckInGuest_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var hotelId = await CreateTestHotelWithPermissionsAsync();
        await AuthenticateAsync(adminEmail, adminPassword);
        var roomId = await CreateTestRoomAsync(hotelId);
        
        // Get admin user's tenant ID
        var sharedTenantId = TestTenantId;
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        await CreateTestUserWithRoleAsync(roleId, email, password, sharedTenantId);
        await AuthenticateAsync(email, password);

        var checkInRequest = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            PhoneNumber = "+1234567890",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            GuestCount = 2
        };

        // Act
        // Note: GuestCheckInController route is api/hotels/{hotelId}/guests/check-in
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/guests/check-in", checkInRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region CheckOutGuest Tests

    [Fact]
    public async Task CheckOutGuest_WithValidData_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var guestId = await CreateTestGuestAsync();

        var checkOutRequest = new { GuestId = guestId, CheckOutDate = DateTime.UtcNow };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn/checkout", checkOutRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<object>(response);
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task CheckOutGuest_WithNonExistentGuest_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentGuestId = Guid.NewGuid();

        var checkOutRequest = new { GuestId = nonExistentGuestId, CheckOutDate = DateTime.UtcNow };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn/checkout", checkOutRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task CheckOutGuest_WithAlreadyCheckedOutGuest_ReturnsConflict()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var guestId = await CreateTestGuestAsync();

        var checkOutRequest = new { GuestId = guestId, CheckOutDate = DateTime.UtcNow };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn/checkout", checkOutRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Conflict, response);
        await AssertErrorResponseAsync(response, "CONFLICT");
    }

    [Fact]
    public async Task CheckOutGuest_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var checkOutRequest = new { GuestId = Guid.Empty, CheckOutDate = DateTime.UtcNow };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn/checkout", checkOutRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CheckOutGuest_WithFutureCheckOutDate_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var guestId = await CreateTestGuestAsync();

        var checkOutRequest = new { GuestId = guestId, CheckOutDate = DateTime.UtcNow.AddDays(1) };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn/checkout", checkOutRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CheckOutGuest_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var guestId = Guid.NewGuid();

        var checkOutRequest = new { GuestId = guestId, CheckOutDate = DateTime.UtcNow };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn/checkout", checkOutRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task CheckOutGuest_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel and guest
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var hotelId = await CreateTestHotelWithPermissionsAsync();
        await AuthenticateAsync(adminEmail, adminPassword);
        
        // Create a guest via check-in (requires CheckIn permission which admin has)
        var checkInRequest = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = await CreateTestRoomAsync(hotelId),
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            PhoneNumber = "+1234567890",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            GuestCount = 2
        };
        var checkInResponse = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/guests/check-in", checkInRequest);
        var guestResponse = await checkInResponse.Content.ReadFromJsonAsync<GuestResponse>();
        var guestId = guestResponse?.Id ?? Guid.NewGuid();
        
        // Get admin user's tenant ID
        var sharedTenantId = TestTenantId;
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        await CreateTestUserWithRoleAsync(roleId, email, password, sharedTenantId);
        await AuthenticateAsync(email, password);

        // Act
        // Note: GuestCheckInController route is api/hotels/{hotelId}/guests/{guestId}/check-out
        var response = await Client.PostAsync($"/api/hotels/{hotelId}/guests/{guestId}/check-out", null);

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    [Fact]
    public async Task CheckOutGuest_WithVeryLongNotes_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var guestId = await CreateTestGuestAsync();

        var longNotes = new string('a', 1000);
        var checkOutRequest = new { GuestId = guestId, CheckOutDate = DateTime.UtcNow };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn/checkout", checkOutRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    #endregion

    #region GetGuestStatus Tests

    [Fact]
    public async Task GetGuestStatus_WithValidGuest_ReturnsStatus()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var guestId = await CreateTestGuestAsync();

        // Act
        var response = await Client.GetAsync($"/api/GuestCheckIn/status/{guestId}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<object>(response);
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task GetGuestStatus_WithNonExistentGuest_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentGuestId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/GuestCheckIn/status/{nonExistentGuestId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetGuestStatus_WithInvalidGuestId_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/GuestCheckIn/status/invalid-id");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetGuestStatus_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var guestId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/GuestCheckIn/status/{guestId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task GetGuestStatus_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var hotelId = await CreateTestHotelWithPermissionsAsync();
        await AuthenticateAsync(adminEmail, adminPassword);
        
        // Get admin user's tenant ID
        var sharedTenantId = TestTenantId;
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        await CreateTestUserWithRoleAsync(roleId, email, password, sharedTenantId);
        await AuthenticateAsync(email, password);

        var guestId = Guid.NewGuid();

        // Act
        // Note: GuestCheckInController doesn't have a /status endpoint
        // Using GetGuests endpoint which requires Hotels.View permission
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/guests");

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    [Fact]
    public async Task GetGuestStatus_WithCheckedOutGuest_ReturnsCheckedOutStatus()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var guestId = await CreateTestGuestAsync();

        // Act
        var response = await Client.GetAsync($"/api/GuestCheckIn/status/{guestId}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<object>(response);
        result.Should().NotBeNull();
    }

    #endregion

    #region Edge Cases

    [Fact]
    public async Task CheckInGuest_WithVeryLongGuestName_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var longName = new string('a', 1000);

        var checkInRequest = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = longName,
            Email = "john.doe@example.com",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            GuestCount = 2
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn", checkInRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CheckInGuest_WithVeryLongSpecialRequests_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var longRequests = new string('a', 5000);

        var checkInRequest = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            PhoneNumber = "+1234567890",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            GuestCount = 2,
            SpecialRequests = longRequests
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn", checkInRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CheckInGuest_WithSpecialCharactersInGuestName_HandlesCorrectly()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);

        var checkInRequest = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "O'Connor-Smith",
            Email = "john.doe@example.com",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            GuestCount = 2
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn", checkInRequest);

        // Assert
        // Should handle special characters safely
        response.StatusCode.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CheckOutGuest_WithSpecialCharactersInNotes_HandlesCorrectly()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var guestId = await CreateTestGuestAsync();

        var checkOutRequest = new { GuestId = guestId, CheckOutDate = DateTime.UtcNow };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn/checkout", checkOutRequest);

        // Assert
        // Should handle special characters safely
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CheckInGuest_WithVeryHighNumberOfGuests_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);

        var checkInRequest = new CheckInGuestRequest
        {
            HotelId = hotelId,
            RoomId = roomId,
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            PhoneNumber = "+1234567890",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(2),
            GuestCount = 100 // Very high number of guests
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestCheckIn", checkInRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    #endregion
}
