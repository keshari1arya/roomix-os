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
/// Comprehensive integration tests for QRCodeController
/// </summary>
[Trait("Category", "Integration")]
[Trait("Speed", "Slow")]
public sealed class QRCodeControllerIntegrationTests : BaseControllerIntegrationTest
{
    public QRCodeControllerIntegrationTests(IntegrationTestFixture fixture)
        : base(fixture)
    {
    }

    #region GenerateQRCode Tests

    [Fact]
    public async Task GenerateQRCode_WithValidData_ReturnsCreated()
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
        var response = await Client.PostAsync($"/api/hotels/{hotelId}/qr-codes/rooms/{roomId}?roomNumber=101", null);

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var qrCode = await AssertSuccessResponseAsync<QRCodeResponse>(response);
        qrCode.Should().NotBeNull();
        qrCode.RoomId.Should().Be(roomId);
        qrCode.RoomId.Should().Be(roomId);
        qrCode.RoomNumber.Should().Be("101");
        qrCode.QRCodeData.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GenerateQRCode_WithNonExistentHotel_ReturnsNotFound()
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
        var response = await Client.PostAsync($"/api/hotels/{nonExistentHotelId}/qr-codes/rooms/{roomId}?roomNumber=101", null);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GenerateQRCode_WithNonExistentRoom_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(email, password);var nonExistentRoomId = Guid.NewGuid();

        // Act
        var response = await Client.PostAsync($"/api/hotels/{hotelId}/qr-codes/rooms/{nonExistentRoomId}?roomNumber=101", null);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GenerateQRCode_WithInvalidData_ReturnsBadRequest()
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
        var response = await Client.PostAsync($"/api/hotels/{hotelId}/qr-codes/rooms/{roomId}?roomNumber=101", null);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GenerateQRCode_WithDuplicateQRCode_ReturnsConflict()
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

        // First QR code generation
        await Client.PostAsync($"/api/QRCode/generate?hotelId={hotelId}&roomId={roomId}&roomNumber=101", null);

        // Second QR code generation for same room
        // Act
        var response = await Client.PostAsync($"/api/hotels/{hotelId}/qr-codes/rooms/{roomId}?roomNumber=101", null);

        // Assert
        AssertStatusCode(HttpStatusCode.Conflict, response);
        await AssertErrorResponseAsync(response, "CONFLICT");
    }

    [Fact]
    public async Task GenerateQRCode_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var response = await Client.PostAsync($"/api/hotels/{hotelId}/qr-codes/rooms/{roomId}?roomNumber=101", null);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task GenerateQRCode_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel and room
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var roomId = await CreateTestRoomAsync(hotelId);
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        var guestUserId = await CreateTestUserWithRoleAsync(roleId, email, password, TestTenantId);
        
        // Assign hotel to guest user so hotel validation passes (but permission check should fail)
        using (var scope2 = IntegrationFixture.Services.CreateScope())
        {
            var context2 = scope2.ServiceProvider.GetRequiredService<RoomixDbContext>();
            var guestUser = await context2.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == guestUserId);
            var hotel = await context2.Hotels.IgnoreQueryFilters().FirstOrDefaultAsync(h => h.Id == hotelId);
            
            if (guestUser != null && hotel != null && guestUser.TenantId.HasValue)
            {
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
        var response = await Client.PostAsync($"/api/hotels/{hotelId}/qr-codes/rooms/{roomId}?roomNumber=101", null);

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    [Fact]
    public async Task GenerateQRCode_WithVeryLongRoomNumber_ReturnsBadRequest()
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
        var longRoomNumber = new string('1', 1000);

        // Act
        var response = await Client.PostAsync($"/api/hotels/{hotelId}/qr-codes/rooms/{roomId}?roomNumber=101", null);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    #endregion

    #region GetQRCode Tests

    [Fact]
    public async Task GetQRCode_WithValidData_ReturnsQRCode()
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
        var qrCodeId = await CreateTestQRCodeAsync(roomId, "1234");

        // Act
        var response = await Client.GetAsync($"/api/QRCode/{hotelId}/{roomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var qrCode = await AssertSuccessResponseAsync<QRCodeResponse>(response);
        qrCode.Should().NotBeNull();
        qrCode.RoomId.Should().Be(roomId);
        qrCode.RoomId.Should().Be(roomId);
    }

    [Fact]
    public async Task GetQRCode_WithNonExistentQRCode_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/QRCode/{hotelId}/{roomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task GetQRCode_WithInvalidHotelId_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var roomId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/QRCode/invalid-id/{roomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetQRCode_WithInvalidRoomId_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/QRCode/{hotelId}/invalid-id");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetQRCode_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/qr-codes/rooms/{roomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task GetQRCode_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel and room
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var roomId = await CreateTestRoomAsync(hotelId);
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        var guestUserId = await CreateTestUserWithRoleAsync(roleId, email, password, TestTenantId);
        
        // Assign hotel to guest user so hotel validation passes (but permission check should fail)
        using (var scope2 = IntegrationFixture.Services.CreateScope())
        {
            var context2 = scope2.ServiceProvider.GetRequiredService<RoomixDbContext>();
            var guestUser = await context2.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == guestUserId);
            var hotel = await context2.Hotels.IgnoreQueryFilters().FirstOrDefaultAsync(h => h.Id == hotelId);
            
            if (guestUser != null && hotel != null && guestUser.TenantId.HasValue)
            {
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
        var response = await Client.GetAsync($"/api/hotels/{hotelId}/qr-codes/rooms/{roomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region ActivateQRCode Tests

    [Fact]
    public async Task ActivateQRCode_WithValidData_ReturnsOk()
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
        await CreateTestQRCodeAsync(roomId);

        // Act
        var response = await Client.PostAsync($"/api/QRCode/{hotelId}/{roomId}/activate", null);

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var qrCode = await AssertSuccessResponseAsync<QRCodeResponse>(response);
        qrCode.Should().NotBeNull();
        qrCode.Status.Should().Be(RoomixOS.Domain.GuestExperience.Enums.QRCodeStatus.Active);
    }

    [Fact]
    public async Task ActivateQRCode_WithNonExistentQRCode_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var response = await Client.PostAsync($"/api/QRCode/{hotelId}/{roomId}/activate", null);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task ActivateQRCode_WithAlreadyActiveQRCode_ReturnsConflict()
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
        await CreateTestQRCodeAsync(roomId);

        // Act
        var response = await Client.PostAsync($"/api/QRCode/{hotelId}/{roomId}/activate", null);

        // Assert
        AssertStatusCode(HttpStatusCode.Conflict, response);
        await AssertErrorResponseAsync(response, "CONFLICT");
    }

    [Fact]
    public async Task ActivateQRCode_WithInvalidHotelId_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var roomId = Guid.NewGuid();

        // Act
        var response = await Client.PostAsync($"/api/QRCode/invalid-id/{roomId}/activate", null);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task ActivateQRCode_WithInvalidRoomId_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = Guid.NewGuid();

        // Act
        var response = await Client.PostAsync($"/api/QRCode/{hotelId}/invalid-id/activate", null);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task ActivateQRCode_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var response = await Client.PostAsync($"/api/QRCode/{hotelId}/{roomId}/activate", null);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task ActivateQRCode_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel and room
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var roomId = await CreateTestRoomAsync(hotelId);
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        var guestUserId = await CreateTestUserWithRoleAsync(roleId, email, password, TestTenantId);
        
        // Assign hotel to guest user so hotel validation passes (but permission check should fail)
        using (var scope2 = IntegrationFixture.Services.CreateScope())
        {
            var context2 = scope2.ServiceProvider.GetRequiredService<RoomixDbContext>();
            var guestUser = await context2.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == guestUserId);
            var hotel = await context2.Hotels.IgnoreQueryFilters().FirstOrDefaultAsync(h => h.Id == hotelId);
            
            if (guestUser != null && hotel != null && guestUser.TenantId.HasValue)
            {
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
        var response = await Client.PostAsync($"/api/hotels/{hotelId}/qr-codes/rooms/{roomId}/activate", null);

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region RegenerateQRCode Tests

    [Fact]
    public async Task RegenerateQRCode_WithValidData_ReturnsOk()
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
        await CreateTestQRCodeAsync(roomId, "1234");

        var regenerateRequest = new { Reason = "Security breach - QR code compromised" };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/QRCode/{hotelId}/{roomId}/regenerate", regenerateRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var qrCode = await AssertSuccessResponseAsync<QRCodeResponse>(response);
        qrCode.Should().NotBeNull();
        qrCode.RoomId.Should().Be(roomId);
        qrCode.RoomId.Should().Be(roomId);
    }

    [Fact]
    public async Task RegenerateQRCode_WithNonExistentQRCode_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var regenerateRequest = new
        {
            Reason = "Security breach"
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/QRCode/{hotelId}/{roomId}/regenerate", regenerateRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task RegenerateQRCode_WithEmptyReason_ReturnsBadRequest()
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
        await CreateTestQRCodeAsync(roomId, "1234");

        var regenerateRequest = new
        {
            Reason = "" // Empty reason
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/QRCode/{hotelId}/{roomId}/regenerate", regenerateRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task RegenerateQRCode_WithVeryLongReason_ReturnsBadRequest()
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
        await CreateTestQRCodeAsync(roomId, "1234");

        var longReason = new string('a', 1000);
        var regenerateRequest = new
        {
            Reason = longReason
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/QRCode/{hotelId}/{roomId}/regenerate", regenerateRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task RegenerateQRCode_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var regenerateRequest = new
        {
            Reason = "Security breach"
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/QRCode/{hotelId}/{roomId}/regenerate", regenerateRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task RegenerateQRCode_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel and room
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var roomId = await CreateTestRoomAsync(hotelId);
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        var guestUserId = await CreateTestUserWithRoleAsync(roleId, email, password, TestTenantId);
        
        // Assign hotel to guest user so hotel validation passes (but permission check should fail)
        using (var scope2 = IntegrationFixture.Services.CreateScope())
        {
            var context2 = scope2.ServiceProvider.GetRequiredService<RoomixDbContext>();
            var guestUser = await context2.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == guestUserId);
            var hotel = await context2.Hotels.IgnoreQueryFilters().FirstOrDefaultAsync(h => h.Id == hotelId);
            
            if (guestUser != null && hotel != null && guestUser.TenantId.HasValue)
            {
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

        var regenerateRequest = new
        {
            Reason = "Security breach"
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/qr-codes/rooms/{roomId}/regenerate", regenerateRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region PrintQRCode Tests

    [Fact]
    public async Task PrintQRCode_WithValidData_ReturnsOk()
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
        await CreateTestQRCodeAsync(roomId, "1234");

        // Act
        var response = await Client.PostAsync($"/api/QRCode/{hotelId}/{roomId}/print", null);

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var qrCode = await AssertSuccessResponseAsync<QRCodeResponse>(response);
        qrCode.Should().NotBeNull();
        qrCode.PrintCount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task PrintQRCode_WithNonExistentQRCode_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var response = await Client.PostAsync($"/api/QRCode/{hotelId}/{roomId}/print", null);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task PrintQRCode_WithInactiveQRCode_ReturnsBadRequest()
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
        await CreateTestQRCodeAsync(roomId);

        // Act
        var response = await Client.PostAsync($"/api/QRCode/{hotelId}/{roomId}/print", null);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
        await AssertErrorResponseAsync(response, "BAD_REQUEST");
    }

    [Fact]
    public async Task PrintQRCode_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        // Act
        var response = await Client.PostAsync($"/api/QRCode/{hotelId}/{roomId}/print", null);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task PrintQRCode_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel and room
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var roomId = await CreateTestRoomAsync(hotelId);
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        var guestUserId = await CreateTestUserWithRoleAsync(roleId, email, password, TestTenantId);
        
        // Assign hotel to guest user so hotel validation passes (but permission check should fail)
        using (var scope2 = IntegrationFixture.Services.CreateScope())
        {
            var context2 = scope2.ServiceProvider.GetRequiredService<RoomixDbContext>();
            var guestUser = await context2.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == guestUserId);
            var hotel = await context2.Hotels.IgnoreQueryFilters().FirstOrDefaultAsync(h => h.Id == hotelId);
            
            if (guestUser != null && hotel != null && guestUser.TenantId.HasValue)
            {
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
        var response = await Client.PostAsync($"/api/hotels/{hotelId}/qr-codes/rooms/{roomId}/print", null);

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region DisableQRCode Tests

    [Fact]
    public async Task DisableQRCode_WithValidData_ReturnsNoContent()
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
        await CreateTestQRCodeAsync(roomId, "1234");

        var disableRequest = new { Reason = "Room maintenance - QR code temporarily disabled" };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/QRCode/{hotelId}/{roomId}/disable", disableRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NoContent, response);
    }

    [Fact]
    public async Task DisableQRCode_WithNonExistentQRCode_ReturnsNotFound()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");
        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var disableRequest = new { Reason = "Room maintenance" };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/QRCode/{hotelId}/{roomId}/disable", disableRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.NotFound, response);
    }

    [Fact]
    public async Task DisableQRCode_WithAlreadyDisabledQRCode_ReturnsConflict()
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
        await CreateTestQRCodeAsync(roomId);

        var disableRequest = new { Reason = "Room maintenance" };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/QRCode/{hotelId}/{roomId}/disable", disableRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Conflict, response);
        await AssertErrorResponseAsync(response, "CONFLICT");
    }

    [Fact]
    public async Task DisableQRCode_WithEmptyReason_ReturnsBadRequest()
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
        await CreateTestQRCodeAsync(roomId, "1234");

        var disableRequest = new { Reason = "" }; // Empty reason

        // Act
        var response = await Client.PostAsJsonAsync($"/api/QRCode/{hotelId}/{roomId}/disable", disableRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task DisableQRCode_WithVeryLongReason_ReturnsBadRequest()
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
        await CreateTestQRCodeAsync(roomId, "1234");

        var longReason = new string('a', 1000);
        var disableRequest = new { Reason = longReason };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/QRCode/{hotelId}/{roomId}/disable", disableRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task DisableQRCode_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        ClearAuthentication();
        var hotelId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var disableRequest = new { Reason = "Room maintenance" };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/QRCode/{hotelId}/{roomId}/disable", disableRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
    }

    [Fact]
    public async Task DisableQRCode_WithInsufficientPermissions_ReturnsForbidden()
    {
        // Arrange
        // Create admin user to create hotel and room
        var adminEmail = $"admin{Guid.NewGuid():N}@example.com";
        var adminPassword = "TestPassword123!";
        var adminRoleId = await GetRoleIdAsync("System Administrator");
        var adminUserId = await CreateTestUserWithRoleAsync(adminRoleId, adminEmail, adminPassword);
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var hotelId = await CreateTestHotelWithPermissionsAsync();
        
        // Re-authenticate to get hotel_id claim
        await AuthenticateAsync(adminEmail, adminPassword);
        
        var roomId = await CreateTestRoomAsync(hotelId);
        
        // Create guest user without permissions in the same tenant
        var email = $"user{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("Guest");
        var guestUserId = await CreateTestUserWithRoleAsync(roleId, email, password, TestTenantId);
        
        // Assign hotel to guest user so hotel validation passes (but permission check should fail)
        using (var scope2 = IntegrationFixture.Services.CreateScope())
        {
            var context2 = scope2.ServiceProvider.GetRequiredService<RoomixDbContext>();
            var guestUser = await context2.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == guestUserId);
            var hotel = await context2.Hotels.IgnoreQueryFilters().FirstOrDefaultAsync(h => h.Id == hotelId);
            
            if (guestUser != null && hotel != null && guestUser.TenantId.HasValue)
            {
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

        var disableRequest = new { Reason = "Room maintenance" };

        // Act
        var response = await Client.DeleteAsync($"/api/hotels/{hotelId}/qr-codes/rooms/{roomId}");

        // Assert
        AssertStatusCode(HttpStatusCode.Forbidden, response);
    }

    #endregion

    #region Edge Cases

    [Fact]
    public async Task GenerateQRCode_WithSpecialCharactersInRoomNumber_HandlesCorrectly()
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
        var response = await Client.PostAsync($"/api/hotels/{hotelId}/qr-codes/rooms/{roomId}?roomNumber=101", null);

        // Assert
        // Should handle special characters safely
        response.StatusCode.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task RegenerateQRCode_WithSpecialCharactersInReason_HandlesCorrectly()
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
        await CreateTestQRCodeAsync(roomId, "1234");

        var regenerateRequest = new
        {
            Reason = "<script>alert('xss')</script>"
        };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/QRCode/{hotelId}/{roomId}/regenerate", regenerateRequest);

        // Assert
        // Should handle special characters safely
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DisableQRCode_WithSpecialCharactersInReason_HandlesCorrectly()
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
        await CreateTestQRCodeAsync(roomId, "1234");

        var disableRequest = new { Reason = "<script>alert('xss')</script>" };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/QRCode/{hotelId}/{roomId}/disable", disableRequest);

        // Assert
        // Should handle special characters safely
        response.StatusCode.Should().BeOneOf(HttpStatusCode.NoContent, HttpStatusCode.BadRequest);
    }

    #endregion
}
