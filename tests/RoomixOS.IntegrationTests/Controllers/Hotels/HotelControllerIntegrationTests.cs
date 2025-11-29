using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.IntegrationTests.Base;
using RoomixOS.IntegrationTests.Fixtures;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace RoomixOS.IntegrationTests.Controllers.Hotels;

/// <summary>
/// Comprehensive integration tests for HotelController
/// </summary>
[Trait("Category", "Integration")]
[Trait("Speed", "Slow")]
public sealed class HotelControllerIntegrationTests : BaseControllerIntegrationTest
{
    public HotelControllerIntegrationTests(IntegrationTestFixture fixture)
        : base(fixture)
    {
    }

    #region GetHotels Tests

    [Fact]
    public async Task GetHotels_WithValidAuthentication_ReturnsHotels()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);
        
        // Create a hotel so the list is not empty
        await CreateTestHotelWithPermissionsAsync();

        // Act
        var response = await Client.GetAsync("/api/Hotel");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var hotels = await AssertSuccessResponseAsync<IEnumerable<HotelResponse>>(response);
        hotels.Should().NotBeNull();
        hotels.Should().HaveCountGreaterOrEqualTo(1); // At least the test hotel
    }

    [Fact]
    public async Task GetHotels_WithPagination_ReturnsPaginatedResults()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/Hotel?page=1&pageSize=10");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var hotels = await AssertSuccessResponseAsync<IEnumerable<HotelResponse>>(response);
        hotels.Should().NotBeNull();
        hotels.Should().HaveCountLessOrEqualTo(10);
    }

    [Fact]
    public async Task GetHotels_WithSearchQuery_ReturnsFilteredResults()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create a test hotel with "test" in the name
        await CreateTestHotelWithPermissionsAsync();

        // Act
        var response = await Client.GetAsync("/api/Hotel?search=test");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var hotels = await AssertSuccessResponseAsync<IEnumerable<HotelResponse>>(response);
        hotels.Should().NotBeNull();
        hotels.Should().OnlyContain(h => h.Name.Contains("test", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task GetHotels_WithInvalidPageNumber_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/Hotel?page=0&pageSize=10");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
        await AssertErrorResponseAsync(response, "BAD_REQUEST");
    }

    [Fact]
    public async Task GetHotels_WithInvalidPageSize_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/Hotel?page=1&pageSize=0");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
        await AssertErrorResponseAsync(response, "BAD_REQUEST");
    }

    [Fact]
    public async Task GetHotels_WithVeryLargePageSize_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/Hotel?page=1&pageSize=10000");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
        await AssertErrorResponseAsync(response, "BAD_REQUEST");
    }

    [Fact]
    public async Task GetHotels_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();

        // Act
        var response = await Client.GetAsync("/api/Hotel");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task GetHotels_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/Hotel");

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    [Fact]
    public async Task GetHotels_WithSpecialCharactersInSearch_HandlesCorrectly()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/Hotel?search=<script>alert('xss')</script>");

        // Assert
        // Should handle special characters safely
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest);
    }

    #endregion

    #region GetHotelById Tests

    [Fact]
    public async Task GetHotelById_WithValidId_ReturnsHotel()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();

        // Act
        var response = await Client.GetAsync($"/api/Hotel/{hotelId}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var hotel = await AssertSuccessResponseAsync<HotelResponse>(response);
        hotel.Should().NotBeNull();
        hotel.Id.Should().Be(hotelId);
    }

    [Fact]
    public async Task GetHotelById_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/Hotel/{nonExistentId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetHotelById_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/Hotel/invalid-id");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetHotelById_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/Hotel/{hotelId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task GetHotelById_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(adminEmail, adminPassword);
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        await CreateTestUserWithRoleAsync(roleId, email, password, TestTenantId);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync($"/api/Hotel/{hotelId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region CreateHotel Tests

    [Fact]
    public async Task CreateHotel_WithValidData_ReturnsCreated()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var createHotelRequest = new CreateHotelRequest
        {
            Name = $"Test Hotel {Guid.NewGuid():N}",
            Code = $"TH{Guid.NewGuid():N}"[..8].ToUpper(),
            Description = "Test hotel description",
            AddressLine1 = "123 Test Street",
            City = "Test City",
            State = "TC",
            Country = "US",
            PostalCode = "12345",
            Phone = "+1234567890",
            Email = $"hotel{Guid.NewGuid():N}@example.com",
            Website = "https://testhotel.com",
            StarRating = 4,
            Type = RoomixOS.Domain.Hotels.Enums.HotelType.Business,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(15)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(11)),
            TimeZone = "UTC",
            Currency = "USD",
            Services = RoomixOS.Domain.Hotels.Enums.ServiceDepartments.None,
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Hotel", createHotelRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Created, response);
        var hotel = await AssertSuccessResponseAsync<HotelResponse>(response);
        hotel.Should().NotBeNull();
        hotel.Name.Should().Be(createHotelRequest.Name);
        hotel.Code.Should().Be(createHotelRequest.Code);
        hotel.Description.Should().Be(createHotelRequest.Description);
        hotel.FullAddress.Should().Contain(createHotelRequest.AddressLine1);
        hotel.Phone.Should().Be(createHotelRequest.Phone);
        hotel.Email.Should().Be(createHotelRequest.Email);
        hotel.Website.Should().Be(createHotelRequest.Website);
        hotel.StarRating.Should().Be(createHotelRequest.StarRating);
        hotel.IsActive.Should().BeFalse();
        hotel.CheckInTime.Should().Be(createHotelRequest.CheckInTime);
        hotel.CheckOutTime.Should().Be(createHotelRequest.CheckOutTime);
        hotel.TimeZone.Should().Be(createHotelRequest.TimeZone);
        hotel.Currency.Should().Be(createHotelRequest.Currency);
        hotel.TimeZone.Should().Be(createHotelRequest.TimeZone);
    }

    [Fact]
    public async Task CreateHotel_WithDuplicateCode_ReturnsConflict()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var duplicateCode = $"DUP{Guid.NewGuid():N}"[..8].ToUpper();

        var createHotelRequest1 = new CreateHotelRequest
        {
            Name = $"First Hotel {Guid.NewGuid():N}",
            Code = duplicateCode,
            Description = "First hotel description",
            AddressLine1 = "123 First Street",
            City = "First City",
            State = "FC",
            Country = "US",
            PostalCode = "12345",
            Phone = "+1234567890",
            Email = $"first{Guid.NewGuid():N}@example.com",
            Website = "https://firsthotel.com",
            StarRating = 4,
            Type = RoomixOS.Domain.Hotels.Enums.HotelType.Business,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(15)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(11)),
            TimeZone = "UTC",
            Currency = "USD",
            Services = RoomixOS.Domain.Hotels.Enums.ServiceDepartments.None,
        };

        var createHotelRequest2 = new CreateHotelRequest
        {
            Name = $"Second Hotel {Guid.NewGuid():N}",
            Code = duplicateCode,
            Description = "Second hotel description",
            AddressLine1 = "456 Second Street",
            City = "Second City",
            State = "SC",
            Country = "US",
            PostalCode = "54321",
            Phone = "+9876543210",
            Email = $"second{Guid.NewGuid():N}@example.com",
            Website = "https://secondhotel.com",
            StarRating = 5,
            Type = RoomixOS.Domain.Hotels.Enums.HotelType.Business,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(14)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(12)),
            TimeZone = "UTC",
            Currency = "USD",
            Services = RoomixOS.Domain.Hotels.Enums.ServiceDepartments.None,
        };

        // Create first hotel
        await Client.PostAsJsonAsync("/api/Hotel", createHotelRequest1);

        // Act - Try to create second hotel with same code
        var response = await Client.PostAsJsonAsync("/api/Hotel", createHotelRequest2);

        // Assert
        AssertStatusCode(HttpStatusCode.Conflict, response);
        await AssertErrorResponseAsync(response, "CONFLICT");
    }

    [Fact]
    public async Task CreateHotel_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var createHotelRequest = new CreateHotelRequest
        {
            Code = $"HOTEL{Guid.NewGuid():N}"[..10],
            Name = "", // Invalid: empty name
            Description = "Test hotel description",
            AddressLine1 = "123 Test Street",
            City = "Test City",
            State = "TC",
            Country = "US",
            PostalCode = "12345",
            Phone = "invalid-phone", // Invalid: invalid phone format
            Email = "invalid-email", // Invalid: invalid email format
            Website = "not-a-url", // Invalid: invalid website format
            StarRating = 6, // Invalid: star rating out of range
            Type = RoomixOS.Domain.Hotels.Enums.HotelType.Business,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(15)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(11)),
            TimeZone = "UTC",
            Currency = "USD",
            Services = RoomixOS.Domain.Hotels.Enums.ServiceDepartments.None,
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Hotel", createHotelRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateHotel_WithNullData_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.PostAsJsonAsync("/api/Hotel", (CreateHotelRequest)null!);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateHotel_WithVeryLongName_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var createHotelRequest = new CreateHotelRequest
        {
            Name = new string('A', 1000), // Very long name
            Code = $"TH{Guid.NewGuid():N}"[..8].ToUpper(),
            Description = "Test hotel description",
            AddressLine1 = "123 Test Street",
            City = "Test City",
            State = "TC",
            Country = "US",
            PostalCode = "12345",
            Phone = "+1234567890",
            Email = $"hotel{Guid.NewGuid():N}@example.com",
            Website = "https://testhotel.com",
            StarRating = 4,
            Type = RoomixOS.Domain.Hotels.Enums.HotelType.Business,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(15)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(11)),
            TimeZone = "UTC",
            Currency = "USD",
            Services = RoomixOS.Domain.Hotels.Enums.ServiceDepartments.None,
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Hotel", createHotelRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateHotel_WithInvalidStarRating_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var createHotelRequest = new CreateHotelRequest
        {
            Name = $"Test Hotel {Guid.NewGuid():N}",
            Code = $"TH{Guid.NewGuid():N}"[..8].ToUpper(),
            Description = "Test hotel description",
            AddressLine1 = "123 Test Street",
            City = "Test City",
            State = "TC",
            Country = "US",
            PostalCode = "12345",
            Phone = "+1234567890",
            Email = $"hotel{Guid.NewGuid():N}@example.com",
            Website = "https://testhotel.com",
            StarRating = 0, // Invalid: star rating out of range
            Type = RoomixOS.Domain.Hotels.Enums.HotelType.Business,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(15)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(11)),
            TimeZone = "UTC",
            Currency = "USD",
            Services = RoomixOS.Domain.Hotels.Enums.ServiceDepartments.None,
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Hotel", createHotelRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateHotel_WithInvalidEmailFormat_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var createHotelRequest = new CreateHotelRequest
        {
            Name = $"Test Hotel {Guid.NewGuid():N}",
            Code = $"TH{Guid.NewGuid():N}"[..8].ToUpper(),
            Description = "Test hotel description",
            AddressLine1 = "123 Test Street",
            City = "Test City",
            State = "TC",
            Country = "US",
            PostalCode = "12345",
            Phone = "+1234567890",
            Email = "not-an-email", // Invalid email format
            Website = "https://testhotel.com",
            StarRating = 4,
            Type = RoomixOS.Domain.Hotels.Enums.HotelType.Business,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(15)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(11)),
            TimeZone = "UTC",
            Currency = "USD",
            Services = RoomixOS.Domain.Hotels.Enums.ServiceDepartments.None,
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Hotel", createHotelRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateHotel_WithInvalidWebsiteFormat_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var createHotelRequest = new CreateHotelRequest
        {
            Name = $"Test Hotel {Guid.NewGuid():N}",
            Code = $"TH{Guid.NewGuid():N}"[..8].ToUpper(),
            Description = "Test hotel description",
            AddressLine1 = "123 Test Street",
            City = "Test City",
            State = "TC",
            Country = "US",
            PostalCode = "12345",
            Phone = "+1234567890",
            Email = $"hotel{Guid.NewGuid():N}@example.com",
            Website = "not-a-url", // Invalid website format
            StarRating = 4,
            Type = RoomixOS.Domain.Hotels.Enums.HotelType.Business,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(15)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(11)),
            TimeZone = "UTC",
            Currency = "USD",
            Services = RoomixOS.Domain.Hotels.Enums.ServiceDepartments.None,
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Hotel", createHotelRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateHotel_WithNonExistentTenant_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        var nonExistentTenantId = Guid.NewGuid();
        await CreateTestUserWithRoleAsync(roleId, email, password, nonExistentTenantId);
        await AuthenticateAsync(email, password);

        var createHotelRequest = new CreateHotelRequest
        {
            Name = $"Test Hotel {Guid.NewGuid():N}",
            Code = $"TH{Guid.NewGuid():N}"[..8].ToUpper(),
            Description = "Test hotel description",
            AddressLine1 = "123 Test Street",
            City = "Test City",
            State = "TC",
            Country = "US",
            PostalCode = "12345",
            Phone = "+1234567890",
            Email = $"hotel{Guid.NewGuid():N}@example.com",
            Website = "https://testhotel.com",
            StarRating = 4,
            Type = RoomixOS.Domain.Hotels.Enums.HotelType.Business,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(15)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(11)),
            TimeZone = "UTC",
            Currency = "USD",
            Services = RoomixOS.Domain.Hotels.Enums.ServiceDepartments.None,
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Hotel", createHotelRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task CreateHotel_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();

        var createHotelRequest = new CreateHotelRequest
        {
            Name = $"Test Hotel {Guid.NewGuid():N}",
            Code = $"TH{Guid.NewGuid():N}"[..8].ToUpper(),
            Description = "Test hotel description",
            AddressLine1 = "123 Test Street",
            City = "Test City",
            State = "TC",
            Country = "US",
            PostalCode = "12345",
            Phone = "+1234567890",
            Email = $"hotel{Guid.NewGuid():N}@example.com",
            Website = "https://testhotel.com",
            StarRating = 4,
            Type = RoomixOS.Domain.Hotels.Enums.HotelType.Business,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(15)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(11)),
            TimeZone = "UTC",
            Currency = "USD",
            Services = RoomixOS.Domain.Hotels.Enums.ServiceDepartments.None,
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Hotel", createHotelRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task CreateHotel_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var createHotelRequest = new CreateHotelRequest
        {
            Name = $"Test Hotel {Guid.NewGuid():N}",
            Code = $"TH{Guid.NewGuid():N}"[..8].ToUpper(),
            Description = "Test hotel description",
            AddressLine1 = "123 Test Street",
            City = "Test City",
            State = "TC",
            Country = "US",
            PostalCode = "12345",
            Phone = "+1234567890",
            Email = $"hotel{Guid.NewGuid():N}@example.com",
            Website = "https://testhotel.com",
            StarRating = 4,
            Type = RoomixOS.Domain.Hotels.Enums.HotelType.Business,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(15)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(11)),
            TimeZone = "UTC",
            Currency = "USD",
            Services = RoomixOS.Domain.Hotels.Enums.ServiceDepartments.None,
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Hotel", createHotelRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region UpdateHotel Tests

    [Fact]
    public async Task UpdateHotel_WithValidData_ReturnsOk()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();

        var updateHotelRequest = new UpdateHotelRequest
        {
            Name = $"Updated Hotel {Guid.NewGuid():N}",
            Description = "Updated hotel description",
            AddressLine1 = "456 Updated Street",
            City = "Updated City",
            State = "UC",
            Country = "US",
            PostalCode = "54321",
            Phone = "+9876543210",
            Email = $"updated{Guid.NewGuid():N}@example.com",
            Website = "https://updatedhotel.com",
            StarRating = 5,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(14)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(12)),
            TimeZone = "EST",
            Currency = "EUR",
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/Hotel/{hotelId}", updateHotelRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var hotel = await AssertSuccessResponseAsync<HotelResponse>(response);
        hotel.Should().NotBeNull();
        hotel.Id.Should().Be(hotelId);
        hotel.Name.Should().Be(updateHotelRequest.Name);
        hotel.Description.Should().Be(updateHotelRequest.Description);
        hotel.FullAddress.Should().Contain(updateHotelRequest.AddressLine1);
        hotel.Phone.Should().Be(updateHotelRequest.Phone);
        hotel.Email.Should().Be(updateHotelRequest.Email);
        hotel.Website.Should().Be(updateHotelRequest.Website);
        hotel.StarRating.Should().Be(updateHotelRequest.StarRating);
        hotel.IsActive.Should().BeFalse();
        hotel.CheckInTime.Should().Be(updateHotelRequest.CheckInTime);
        hotel.CheckOutTime.Should().Be(updateHotelRequest.CheckOutTime);
        hotel.TimeZone.Should().Be(updateHotelRequest.TimeZone);
        hotel.Currency.Should().Be(updateHotelRequest.Currency);
        hotel.TimeZone.Should().Be(updateHotelRequest.TimeZone);
    }

    [Fact]
    public async Task UpdateHotel_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentId = Guid.NewGuid();

        var updateHotelRequest = new UpdateHotelRequest
        {
            Name = $"Updated Hotel {Guid.NewGuid():N}",
            Description = "Updated hotel description",
            AddressLine1 = "456 Updated Street",
            City = "Updated City",
            State = "UC",
            Country = "US",
            PostalCode = "54321",
            Phone = "+9876543210",
            Email = $"updated{Guid.NewGuid():N}@example.com",
            Website = "https://updatedhotel.com",
            StarRating = 5,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(14)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(12)),
            TimeZone = "EST",
            Currency = "EUR",
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/Hotel/{nonExistentId}", updateHotelRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task UpdateHotel_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();

        var updateHotelRequest = new UpdateHotelRequest
        {
            Name = "", // Invalid: empty name
            Description = "Updated hotel description",
            AddressLine1 = "456 Updated Street",
            City = "Updated City",
            State = "UC",
            Country = "US",
            PostalCode = "54321",
            Phone = "invalid-phone", // Invalid: invalid phone format
            Email = "invalid-email", // Invalid: invalid email format
            Website = "not-a-url", // Invalid: invalid website format
            StarRating = 6, // Invalid: star rating out of range
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(14)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(12)),
            TimeZone = "EST",
            Currency = "EUR",
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/Hotel/{hotelId}", updateHotelRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task UpdateHotel_WithNullData_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();

        // Act
        var response = await Client.PutAsJsonAsync($"/api/Hotel/{hotelId}", (UpdateHotelRequest)null!);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task UpdateHotel_WithDuplicateCode_ReturnsConflict()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var duplicateCode = $"DUP{Guid.NewGuid():N}"[..8].ToUpper();

        // Create first hotel
        var createHotelRequest1 = new CreateHotelRequest
        {
            Name = $"First Hotel {Guid.NewGuid():N}",
            Code = duplicateCode,
            Description = "First hotel description",
            AddressLine1 = "123 First Street",
            City = "First City",
            State = "FC",
            Country = "US",
            PostalCode = "12345",
            Phone = "+1234567890",
            Email = $"first{Guid.NewGuid():N}@example.com",
            Website = "https://firsthotel.com",
            StarRating = 4,
            Type = RoomixOS.Domain.Hotels.Enums.HotelType.Business,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(15)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(11)),
            TimeZone = "UTC",
            Currency = "USD",
            Services = RoomixOS.Domain.Hotels.Enums.ServiceDepartments.None,
        };
        await Client.PostAsJsonAsync("/api/Hotel", createHotelRequest1);

        // Create second hotel
        var createHotelRequest2 = new CreateHotelRequest
        {
            Name = $"Second Hotel {Guid.NewGuid():N}",
            Code = $"SH{Guid.NewGuid():N}"[..8].ToUpper(),
            Description = "Second hotel description",
            AddressLine1 = "456 Second Street",
            City = "Second City",
            State = "SC",
            Country = "US",
            PostalCode = "54321",
            Phone = "+9876543210",
            Email = $"second{Guid.NewGuid():N}@example.com",
            Website = "https://secondhotel.com",
            StarRating = 5,
            Type = RoomixOS.Domain.Hotels.Enums.HotelType.Business,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(14)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(12)),
            TimeZone = "UTC",
            Currency = "USD",
            Services = RoomixOS.Domain.Hotels.Enums.ServiceDepartments.None,
        };
        var createResponse = await Client.PostAsJsonAsync("/api/Hotel", createHotelRequest2);
        var createdHotel = await AssertSuccessResponseAsync<HotelResponse>(createResponse);

        // Try to update second hotel with first hotel's code
        var updateHotelRequest = new UpdateHotelRequest
        {
            Name = $"Updated Hotel {Guid.NewGuid():N}",
            Code = duplicateCode, // This should cause a conflict
            Description = "Updated hotel description",
            AddressLine1 = "456 Updated Street",
            City = "Updated City",
            State = "UC",
            Country = "US",
            PostalCode = "54321",
            Phone = "+9876543210",
            Email = $"updated{Guid.NewGuid():N}@example.com",
            Website = "https://updatedhotel.com",
            StarRating = 5,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(14)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(12)),
            TimeZone = "EST",
            Currency = "EUR",
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/Hotel/{createdHotel.Id}", updateHotelRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Conflict, response);
        await AssertErrorResponseAsync(response, "CONFLICT");
    }

    [Fact]
    public async Task UpdateHotel_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();

        var updateHotelRequest = new UpdateHotelRequest
        {
            Name = $"Updated Hotel {Guid.NewGuid():N}",
            Description = "Updated hotel description",
            AddressLine1 = "456 Updated Street",
            City = "Updated City",
            State = "UC",
            Country = "US",
            PostalCode = "54321",
            Phone = "+9876543210",
            Email = $"updated{Guid.NewGuid():N}@example.com",
            Website = "https://updatedhotel.com",
            StarRating = 5,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(14)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(12)),
            TimeZone = "EST",
            Currency = "EUR",
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/Hotel/{hotelId}", updateHotelRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task UpdateHotel_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(adminEmail, adminPassword);
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        await CreateTestUserWithRoleAsync(roleId, email, password, TestTenantId);
        await AuthenticateAsync(email, password);

        var updateHotelRequest = new UpdateHotelRequest
        {
            Name = $"Updated Hotel {Guid.NewGuid():N}",
            Description = "Updated hotel description",
            AddressLine1 = "456 Updated Street",
            City = "Updated City",
            State = "UC",
            Country = "US",
            PostalCode = "54321",
            Phone = "+9876543210",
            Email = $"updated{Guid.NewGuid():N}@example.com",
            Website = "https://updatedhotel.com",
            StarRating = 5,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(14)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(12)),
            TimeZone = "EST",
            Currency = "EUR",
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/Hotel/{hotelId}", updateHotelRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region DeleteHotel Tests

    [Fact]
    public async Task DeleteHotel_WithValidId_ReturnsNoContent()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create a hotel to delete
        var createHotelRequest = new CreateHotelRequest
        {
            Name = $"Hotel to Delete {Guid.NewGuid():N}",
            Code = $"HTD{Guid.NewGuid():N}"[..8].ToUpper(),
            Description = "Hotel to delete",
            AddressLine1 = "123 Delete Street",
            City = "Delete City",
            State = "DC",
            Country = "US",
            PostalCode = "12345",
            Phone = "+1234567890",
            Email = $"delete{Guid.NewGuid():N}@example.com",
            Website = "https://deletehotel.com",
            StarRating = 3,
            Type = RoomixOS.Domain.Hotels.Enums.HotelType.Business,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(15)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(11)),
            TimeZone = "UTC",
            Currency = "USD",
            Services = RoomixOS.Domain.Hotels.Enums.ServiceDepartments.None,
        };
        var createResponse = await Client.PostAsJsonAsync("/api/Hotel", createHotelRequest);
        var createdHotel = await AssertSuccessResponseAsync<HotelResponse>(createResponse);

        // Act
        var response = await Client.DeleteAsync($"/api/Hotel/{createdHotel.Id}");

        // Assert
        AssertStatusCode(HttpStatusCode.NoContent, response);
    }

    [Fact]
    public async Task DeleteHotel_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/Hotel/{nonExistentId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task DeleteHotel_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.DeleteAsync("/api/Hotel/invalid-id");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task DeleteHotel_WithHotelHavingActiveRooms_ReturnsConflict()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Create a hotel with active rooms
        var createHotelRequest = new CreateHotelRequest
        {
            Name = $"Hotel with Rooms {Guid.NewGuid():N}",
            Code = $"HWR{Guid.NewGuid():N}"[..8].ToUpper(),
            Description = "Hotel with active rooms",
            AddressLine1 = "123 Rooms Street",
            City = "Rooms City",
            State = "RC",
            Country = "US",
            PostalCode = "12345",
            Phone = "+1234567890",
            Email = $"rooms{Guid.NewGuid():N}@example.com",
            Website = "https://roomshotel.com",
            StarRating = 4,
            Type = RoomixOS.Domain.Hotels.Enums.HotelType.Business,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(15)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(11)),
            TimeZone = "UTC",
            Currency = "USD",
            Services = RoomixOS.Domain.Hotels.Enums.ServiceDepartments.None,
        };
        var createResponse = await Client.PostAsJsonAsync("/api/Hotel", createHotelRequest);
        var createdHotel = await AssertSuccessResponseAsync<HotelResponse>(createResponse);

        // Create a room in this hotel directly in the database
        await CreateTestRoomAsync(createdHotel.Id, "101");

        // Act
        var response = await Client.DeleteAsync($"/api/Hotel/{createdHotel.Id}");

        // Assert
        AssertStatusCode(HttpStatusCode.Conflict, response);
        await AssertErrorResponseAsync(response, "CONFLICT");
    }

    [Fact]
    public async Task DeleteHotel_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/Hotel/{hotelId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task DeleteHotel_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(adminEmail, adminPassword);
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        await CreateTestUserWithRoleAsync(roleId, email, password, TestTenantId);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.DeleteAsync($"/api/Hotel/{hotelId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region Edge Cases

    [Fact]
    public async Task CreateHotel_WithSpecialCharactersInName_HandlesCorrectly()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var createHotelRequest = new CreateHotelRequest
        {
            Name = $"Test Hotel <script>alert('xss')</script> {Guid.NewGuid():N}",
            Code = $"TH{Guid.NewGuid():N}"[..8].ToUpper(),
            Description = "Test hotel description",
            AddressLine1 = "123 Test Street",
            City = "Test City",
            State = "TC",
            Country = "US",
            PostalCode = "12345",
            Phone = "+1234567890",
            Email = $"hotel{Guid.NewGuid():N}@example.com",
            Website = "https://testhotel.com",
            StarRating = 4,
            Type = RoomixOS.Domain.Hotels.Enums.HotelType.Business,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(15)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(11)),
            TimeZone = "UTC",
            Currency = "USD",
            Services = RoomixOS.Domain.Hotels.Enums.ServiceDepartments.None,
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Hotel", createHotelRequest);

        // Assert
        // Should handle special characters safely
        response.StatusCode.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateHotel_WithVeryLongDescription_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();

        var updateHotelRequest = new UpdateHotelRequest
        {
            Name = $"Updated Hotel {Guid.NewGuid():N}",
            Description = new string('A', 10000), // Very long description
            AddressLine1 = "456 Updated Street",
            City = "Updated City",
            State = "UC",
            Country = "US",
            PostalCode = "54321",
            Phone = "+9876543210",
            Email = $"updated{Guid.NewGuid():N}@example.com",
            Website = "https://updatedhotel.com",
            StarRating = 5,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(14)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(12)),
            TimeZone = "EST",
            Currency = "EUR",
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/Hotel/{hotelId}", updateHotelRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetHotels_WithInvalidPagination_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/Hotel?page=abc&pageSize=def");

        // Assert
        // Invalid query parameters (non-numeric) result in BadRequest from model binding
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateHotel_WithMinimalData_ReturnsCreated()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var createHotelRequest = new CreateHotelRequest
        {
            Name = $"Minimal Hotel {Guid.NewGuid():N}",
            Code = $"MH{Guid.NewGuid():N}"[..8].ToUpper(),
            Description = "", // Empty description
            AddressLine1 = "123 Minimal Street",
            City = "Minimal City",
            State = "MC",
            Country = "US",
            PostalCode = "12345",
            Phone = "+1234567890",
            Email = $"minimal{Guid.NewGuid():N}@example.com",
            Website = "", // Empty website
            StarRating = 1,
            Type = RoomixOS.Domain.Hotels.Enums.HotelType.Business,
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(15)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(11)),
            TimeZone = "UTC",
            Currency = "USD",
            Services = RoomixOS.Domain.Hotels.Enums.ServiceDepartments.None,
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Hotel", createHotelRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Created, response);
        var hotel = await AssertSuccessResponseAsync<HotelResponse>(response);
        hotel.Should().NotBeNull();
        hotel.Name.Should().Be(createHotelRequest.Name);
        hotel.Code.Should().Be(createHotelRequest.Code);
        hotel.Description.Should().Be(createHotelRequest.Description);
        hotel.FullAddress.Should().Contain(createHotelRequest.AddressLine1);
        hotel.Phone.Should().Be(createHotelRequest.Phone);
        hotel.Email.Should().Be(createHotelRequest.Email);
        hotel.Website.Should().Be(createHotelRequest.Website);
        hotel.StarRating.Should().Be(createHotelRequest.StarRating);
        hotel.IsActive.Should().BeFalse();
        hotel.CheckInTime.Should().Be(createHotelRequest.CheckInTime);
        hotel.CheckOutTime.Should().Be(createHotelRequest.CheckOutTime);
        hotel.TimeZone.Should().Be(createHotelRequest.TimeZone);
        hotel.Currency.Should().Be(createHotelRequest.Currency);
        hotel.TimeZone.Should().Be(createHotelRequest.TimeZone);
    }

    #endregion
}
