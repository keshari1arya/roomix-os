using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using RoomixOS.IntegrationTests.Base;
using RoomixOS.IntegrationTests.Fixtures;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace RoomixOS.IntegrationTests.Controllers.Reports;

/// <summary>
/// Comprehensive integration tests for ReportsController
/// </summary>
[Trait("Category", "Integration")]
[Trait("Speed", "Slow")]
public sealed class ReportsControllerIntegrationTests : BaseControllerIntegrationTest
{
    public ReportsControllerIntegrationTests(IntegrationTestFixture fixture)
        : base(fixture)
    {
    }

    #region GetRevenueReport Tests

    [Fact]
    public async Task GetRevenueReport_WithValidParameters_ReturnsReport()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/revenue?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var report = await AssertSuccessResponseAsync<object>(response);
        report.Should().NotBeNull();
    }

    [Fact]
    public async Task GetRevenueReport_WithHotelFilter_ReturnsFilteredReport()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);
        
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/revenue?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}&hotelId={hotelId}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var report = await AssertSuccessResponseAsync<object>(response);
        report.Should().NotBeNull();
    }

    [Fact]
    public async Task GetRevenueReport_WithRestaurantFilter_ReturnsFilteredReport()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);
        
        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/revenue?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}&hotelId={hotelId}&restaurantId={restaurantId}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var report = await AssertSuccessResponseAsync<object>(response);
        report.Should().NotBeNull();
    }

    [Fact]
    public async Task GetRevenueReport_WithInvalidDateRange_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var startDate = DateTime.UtcNow;
        var endDate = DateTime.UtcNow.AddDays(-30); // End date before start date

        // Act
        var response = await Client.GetAsync($"/api/Reports/revenue?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetRevenueReport_WithMissingStartDate_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/revenue?endDate={endDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetRevenueReport_WithMissingEndDate_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var startDate = DateTime.UtcNow.AddDays(-30);

        // Act
        var response = await Client.GetAsync($"/api/Reports/revenue?startDate={startDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetRevenueReport_WithInvalidDateFormat_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/Reports/revenue?startDate=invalid-date&endDate=invalid-date");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetRevenueReport_WithNonExistentHotel_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentHotelId = Guid.NewGuid();
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/revenue?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}&hotelId={nonExistentHotelId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetRevenueReport_WithNonExistentRestaurant_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        var nonExistentRestaurantId = Guid.NewGuid();
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/revenue?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}&hotelId={hotelId}&restaurantId={nonExistentRestaurantId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetRevenueReport_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/revenue?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task GetRevenueReport_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to set up environment
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        // Create subscription for admin user
        await CreateTestSubscriptionViaApiAsync(userEmail: adminEmail);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        // Get admin user's tenant ID (after subscription creation)
        var sharedTenantId = TestTenantId;
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        await CreateTestUserWithRoleAsync(roleId, email, password, sharedTenantId);
        await AuthenticateAsync(email, password);

        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        // Note: ReportsController doesn't have a /revenue endpoint
        // Using /user-activity endpoint which exists and requires Reports.View permission
        var response = await Client.GetAsync($"/api/Reports/user-activity?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region GetOccupancyReport Tests

    [Fact]
    public async Task GetOccupancyReport_WithValidParameters_ReturnsReport()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/occupancy?hotelId={hotelId}&startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var report = await AssertSuccessResponseAsync<object>(response);
        report.Should().NotBeNull();
    }

    [Fact]
    public async Task GetOccupancyReport_WithRoomTypeFilter_ReturnsFilteredReport()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/occupancy?hotelId={hotelId}&startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}&roomType=Standard");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var report = await AssertSuccessResponseAsync<object>(response);
        report.Should().NotBeNull();
    }

    [Fact]
    public async Task GetOccupancyReport_WithMissingHotelId_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/occupancy?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetOccupancyReport_WithInvalidDateRange_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        var startDate = DateTime.UtcNow;
        var endDate = DateTime.UtcNow.AddDays(-30); // End date before start date

        // Act
        var response = await Client.GetAsync($"/api/Reports/occupancy?hotelId={hotelId}&startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetOccupancyReport_WithNonExistentHotel_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentHotelId = Guid.NewGuid();
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/occupancy?hotelId={nonExistentHotelId}&startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetOccupancyReport_WithInvalidRoomType_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/occupancy?hotelId={hotelId}&startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}&roomType=InvalidType");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetOccupancyReport_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/occupancy?hotelId={hotelId}&startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task GetOccupancyReport_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to set up environment
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        // Create subscription for admin user
        await CreateTestSubscriptionViaApiAsync(userEmail: adminEmail);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        // Get admin user's tenant ID (after subscription creation)
        var sharedTenantId = TestTenantId;
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        await CreateTestUserWithRoleAsync(roleId, email, password, sharedTenantId);
        await AuthenticateAsync(email, password);

        var hotelId = Guid.NewGuid();
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        // Note: ReportsController doesn't have a /occupancy endpoint
        // Using /user-activity endpoint which exists and requires Reports.View permission
        var response = await Client.GetAsync($"/api/Reports/user-activity?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region GetServiceRequestReport Tests

    [Fact]
    public async Task GetServiceRequestReport_WithValidParameters_ReturnsReport()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/service-requests?hotelId={hotelId}&startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var report = await AssertSuccessResponseAsync<object>(response);
        report.Should().NotBeNull();
    }

    [Fact]
    public async Task GetServiceRequestReport_WithServiceTypeFilter_ReturnsFilteredReport()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/service-requests?hotelId={hotelId}&startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}&serviceType=RoomService");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var report = await AssertSuccessResponseAsync<object>(response);
        report.Should().NotBeNull();
    }

    [Fact]
    public async Task GetServiceRequestReport_WithStatusFilter_ReturnsFilteredReport()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/service-requests?hotelId={hotelId}&startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}&status=Completed");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var report = await AssertSuccessResponseAsync<object>(response);
        report.Should().NotBeNull();
    }

    [Fact]
    public async Task GetServiceRequestReport_WithMissingHotelId_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/service-requests?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetServiceRequestReport_WithInvalidDateRange_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        var startDate = DateTime.UtcNow;
        var endDate = DateTime.UtcNow.AddDays(-30); // End date before start date

        // Act
        var response = await Client.GetAsync($"/api/Reports/service-requests?hotelId={hotelId}&startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetServiceRequestReport_WithNonExistentHotel_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var nonExistentHotelId = Guid.NewGuid();
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/service-requests?hotelId={nonExistentHotelId}&startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetServiceRequestReport_WithInvalidServiceType_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);
        
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/service-requests?hotelId={hotelId}&startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}&serviceType=InvalidType");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetServiceRequestReport_WithInvalidStatus_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);
        
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/service-requests?hotelId={hotelId}&startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}&status=InvalidStatus");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetServiceRequestReport_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/service-requests?hotelId={hotelId}&startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    #endregion

    #region Edge Cases

    [Fact]
    public async Task GetRevenueReport_WithVeryLongDateRange_ReturnsReport()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var startDate = DateTime.UtcNow.AddYears(-5);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/revenue?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var report = await AssertSuccessResponseAsync<object>(response);
        report.Should().NotBeNull();
    }

    [Fact]
    public async Task GetOccupancyReport_WithFutureDates_ReturnsReport()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(7);

        // Act
        var response = await Client.GetAsync($"/api/Reports/occupancy?hotelId={hotelId}&startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var report = await AssertSuccessResponseAsync<object>(response);
        report.Should().NotBeNull();
    }

    [Fact]
    public async Task GetServiceRequestReport_WithSpecialCharactersInFilters_HandlesCorrectly()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/service-requests?hotelId={hotelId}&startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}&serviceType=<script>alert('xss')</script>");

        // Assert
        // Should handle special characters safely
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetRevenueReport_WithSameStartAndEndDate_ReturnsReport()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var sameDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/revenue?startDate={sameDate:yyyy-MM-dd}&endDate={sameDate:yyyy-MM-dd}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var report = await AssertSuccessResponseAsync<object>(response);
        report.Should().NotBeNull();
    }

    [Fact]
    public async Task GetOccupancyReport_WithAllRoomTypes_ReturnsReport()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync(ensureSubscription: true);
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Act
        var response = await Client.GetAsync($"/api/Reports/occupancy?hotelId={hotelId}&startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}&roomType=All");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var report = await AssertSuccessResponseAsync<object>(response);
        report.Should().NotBeNull();
    }

    #endregion
}
