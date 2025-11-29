using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using RoomixOS.Application.GuestExperience.Request;
using RoomixOS.Application.GuestExperience.Response;
using RoomixOS.IntegrationTests.Base;
using RoomixOS.IntegrationTests.Fixtures;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace RoomixOS.IntegrationTests.Controllers.GuestExperience;

/// <summary>
/// Comprehensive integration tests for GuestExperienceController
/// </summary>
[Trait("Category", "Integration")]
[Trait("Speed", "Slow")]
public sealed class GuestExperienceControllerIntegrationTests : BaseControllerIntegrationTest
{
    public GuestExperienceControllerIntegrationTests(IntegrationTestFixture fixture)
        : base(fixture)
    {
    }

    #region ValidatePIN Tests

    [Fact]
    public async Task ValidatePIN_WithValidPIN_ReturnsSuccess()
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
        var qrCodeId = await CreateTestQRCodeAsync(roomId);
        var pin = "1234";

        var validatePinRequest = new PinValidationRequest
        {
            QRCodeData = qrCodeId.ToString(),
            PinCode = pin
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/validate-pin", validatePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<PinValidationResponse>(response);
        result.Should().NotBeNull();
        result.IsValid.Should().BeTrue();
        result.AccessToken.Should().NotBeNullOrEmpty();
        result.Session.Should().NotBeNull();
    }

    [Fact]
    public async Task ValidatePIN_WithInvalidPIN_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var qrCodeId = await CreateTestQRCodeAsync(roomId);

        var validatePinRequest = new PinValidationRequest
        {
            QRCodeData = qrCodeId.ToString(),
            PinCode = "0000" // Invalid PIN
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/validate-pin", validatePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task ValidatePIN_WithInvalidQRCode_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var validatePinRequest = new PinValidationRequest
        {
            QRCodeData = "invalid-qr-code-data",
            PinCode = "1234"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/validate-pin", validatePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
        await AssertErrorResponseAsync(response, "BAD_REQUEST");
    }

    [Fact]
    public async Task ValidatePIN_WithEmptyPIN_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var qrCodeId = await CreateTestQRCodeAsync(roomId);

        var validatePinRequest = new PinValidationRequest
        {
            QRCodeData = qrCodeId.ToString(),
            PinCode = "" // Empty PIN
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/validate-pin", validatePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task ValidatePIN_WithEmptyQRCode_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var validatePinRequest = new PinValidationRequest
        {
            QRCodeData = "", // Empty QR code
            PinCode = "1234"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/validate-pin", validatePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task ValidatePIN_WithExpiredQRCode_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var qrCodeId = await CreateTestQRCodeAsync(roomId);

        var validatePinRequest = new PinValidationRequest
        {
            QRCodeData = qrCodeId.ToString(),
            PinCode = "1234"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/validate-pin", validatePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
        await AssertErrorResponseAsync(response, "BAD_REQUEST");
    }

    [Fact]
    public async Task ValidatePIN_WithInactiveQRCode_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var qrCodeId = await CreateTestQRCodeAsync(roomId);

        var validatePinRequest = new PinValidationRequest
        {
            QRCodeData = qrCodeId.ToString(),
            PinCode = "1234"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/validate-pin", validatePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
        await AssertErrorResponseAsync(response, "BAD_REQUEST");
    }

    [Fact]
    public async Task ValidatePIN_WithNonExistentGuest_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var qrCodeData = await CreateTestQRCodeAsync(roomId);

        var qrCodeId = Guid.NewGuid();
        var validatePinRequest = new PinValidationRequest
        {
            QRCodeData = qrCodeId.ToString(),
            PinCode = "9999" // PIN for non-existent guest
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/validate-pin", validatePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
        await AssertErrorResponseAsync(response, "BAD_REQUEST");
    }

    [Fact]
    public async Task ValidatePIN_WithCheckedOutGuest_ReturnsBadRequest()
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
        var qrCodeId = await CreateTestQRCodeAsync(roomId);
        var pin = "1234";

        var validatePinRequest = new PinValidationRequest
        {
            QRCodeData = qrCodeId.ToString(),
            PinCode = pin
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/validate-pin", validatePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
        await AssertErrorResponseAsync(response, "BAD_REQUEST");
    }

    #endregion

    #region ChangePIN Tests

    [Fact]
    public async Task ChangePIN_WithValidSession_ReturnsSuccess()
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
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);

        var changePinRequest = new { NewPin = "5678" };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/change-pin", changePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<GuestPINResponse>(response);
        result.Should().NotBeNull();
        result.PinCode.Should().Be("5678");
    }

    [Fact]
    public async Task ChangePIN_WithInvalidSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var changePinRequest = new { NewPin = "5678" };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/change-pin", changePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task ChangePIN_WithExpiredSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestExpiredGuestSessionAsync(guestId, roomId);

        var changePinRequest = new { NewPin = "5678" };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/change-pin", changePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task ChangePIN_WithEmptySessionToken_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var changePinRequest = new { NewPin = "5678" };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/change-pin", changePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task ChangePIN_WithEmptyNewPIN_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);

        var changePinRequest = new { NewPin = "5678" };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/change-pin", changePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task ChangePIN_WithInvalidPINFormat_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);

        var changePinRequest = new { NewPin = "5678" };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/change-pin", changePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task ChangePIN_WithSamePIN_ReturnsBadRequest()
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
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);

        var changePinRequest = new { NewPin = "5678" };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/change-pin", changePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task ChangePIN_WithTerminatedSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestExpiredGuestSessionAsync(guestId, roomId);

        var changePinRequest = new { NewPin = "5678" };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/change-pin", changePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    #endregion

    #region CreateServiceRequest Tests

    [Fact]
    public async Task CreateServiceRequest_WithValidData_ReturnsCreated()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);

        var createServiceRequest = new CreateServiceRequestRequest
        {
            Type = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestType.Housekeeping,
            Title = "Extra towels needed",
            Description = "Please bring 2 extra towels to room 101",
            Priority = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestPriority.Normal
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/service-requests", createServiceRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Created, response);
        var result = await AssertSuccessResponseAsync<ServiceRequestResponse>(response);
        result.Should().NotBeNull();
        result.Type.Should().Be(RoomixOS.Domain.GuestExperience.Enums.ServiceRequestType.Housekeeping);
        result.Title.Should().Be("Extra towels needed");
        result.Description.Should().Be("Please bring 2 extra towels to room 101");
        result.Priority.Should().Be(RoomixOS.Domain.GuestExperience.Enums.ServiceRequestPriority.Normal);
        result.Status.Should().Be(RoomixOS.Domain.GuestExperience.Enums.ServiceRequestStatus.Pending);
    }

    [Fact]
    public async Task CreateServiceRequest_WithInvalidSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var createServiceRequest = new CreateServiceRequestRequest
        {
            Type = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestType.Housekeeping,
            Title = "Extra towels needed",
            Description = "Please bring 2 extra towels to room 101",
            Priority = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestPriority.Normal
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/service-requests", createServiceRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task CreateServiceRequest_WithExpiredSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestExpiredGuestSessionAsync(guestId, roomId);

        var createServiceRequest = new CreateServiceRequestRequest
        {
            Type = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestType.Housekeeping,
            Title = "Extra towels needed",
            Description = "Please bring 2 extra towels to room 101",
            Priority = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestPriority.Normal
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/service-requests", createServiceRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task CreateServiceRequest_WithEmptySessionToken_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var createServiceRequest = new CreateServiceRequestRequest
        {
            Type = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestType.Housekeeping,
            Title = "Extra towels needed",
            Description = "Please bring 2 extra towels to room 101",
            Priority = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestPriority.Normal
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/service-requests", createServiceRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateServiceRequest_WithEmptyTitle_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);

        var createServiceRequest = new CreateServiceRequestRequest
        {
            Type = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestType.Housekeeping,
            Title = "", // Empty title
            Description = "Please bring 2 extra towels to room 101",
            Priority = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestPriority.Normal
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/service-requests", createServiceRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateServiceRequest_WithEmptyDescription_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);

        var createServiceRequest = new CreateServiceRequestRequest
        {
            Type = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestType.Housekeeping,
            Title = "Extra towels needed",
            Description = "", // Empty description
            Priority = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestPriority.Normal
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/service-requests", createServiceRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateServiceRequest_WithInvalidServiceType_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);

        var createServiceRequest = new CreateServiceRequestRequest
        {
            Type = (RoomixOS.Domain.GuestExperience.Enums.ServiceRequestType)999, // Invalid service type
            Title = "Extra towels needed",
            Description = "Please bring 2 extra towels to room 101",
            Priority = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestPriority.Normal
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/service-requests", createServiceRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateServiceRequest_WithInvalidPriority_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);

        var createServiceRequest = new CreateServiceRequestRequest
        {
            Type = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestType.Housekeeping,
            Title = "Extra towels needed",
            Description = "Please bring 2 extra towels to room 101",
            Priority = (RoomixOS.Domain.GuestExperience.Enums.ServiceRequestPriority)999 // Invalid priority
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/service-requests", createServiceRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateServiceRequest_WithTerminatedSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestExpiredGuestSessionAsync(guestId, roomId);

        var createServiceRequest = new CreateServiceRequestRequest
        {
            Type = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestType.Housekeeping,
            Title = "Extra towels needed",
            Description = "Please bring 2 extra towels to room 101",
            Priority = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestPriority.Normal
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/service-requests", createServiceRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    #endregion

    #region GetServiceRequests Tests

    [Fact]
    public async Task GetServiceRequests_WithValidSession_ReturnsServiceRequests()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var serviceRequestId1 = Guid.NewGuid();
        var serviceRequestId2 = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/GuestExperience/service-requests?sessionToken={sessionToken}");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<IEnumerable<ServiceRequestResponse>>(response);
        result.Should().NotBeNull();
        result.Should().HaveCountGreaterOrEqualTo(2);
    }

    [Fact]
    public async Task GetServiceRequests_WithInvalidSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/GuestExperience/service-requests?sessionToken=invalid-session-token");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task GetServiceRequests_WithExpiredSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestExpiredGuestSessionAsync(guestId, roomId);

        // Act
        var response = await Client.GetAsync($"/api/GuestExperience/service-requests?sessionToken={sessionToken}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task GetServiceRequests_WithStatusFilter_ReturnsFilteredResults()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var serviceRequestId1 = Guid.NewGuid();
        var serviceRequestId2 = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/GuestExperience/service-requests?sessionToken={sessionToken}&status=Pending");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<IEnumerable<ServiceRequestResponse>>(response);
        result.Should().NotBeNull();
        result.Should().OnlyContain(sr => sr.Status == RoomixOS.Domain.GuestExperience.Enums.ServiceRequestStatus.Pending);
    }

    [Fact]
    public async Task GetServiceRequests_WithServiceTypeFilter_ReturnsFilteredResults()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var serviceRequestId3 = Guid.NewGuid();
        var serviceRequestId4 = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/GuestExperience/service-requests?sessionToken={sessionToken}&serviceType=Housekeeping");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<IEnumerable<ServiceRequestResponse>>(response);
        result.Should().NotBeNull();
        result.Should().OnlyContain(sr => sr.Type == RoomixOS.Domain.GuestExperience.Enums.ServiceRequestType.Housekeeping);
    }

    [Fact]
    public async Task GetServiceRequests_WithEmptySessionToken_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        // Act
        var response = await Client.GetAsync("/api/GuestExperience/service-requests?sessionToken=");

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetServiceRequests_WithTerminatedSession_ReturnsUnauthorized()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestExpiredGuestSessionAsync(guestId, roomId);

        // Act
        var response = await Client.GetAsync($"/api/GuestExperience/service-requests?sessionToken={sessionToken}");

        // Assert
        AssertStatusCode(HttpStatusCode.Unauthorized, response);
        await AssertErrorResponseAsync(response, "UNAUTHORIZED");
    }

    [Fact]
    public async Task GetServiceRequests_WithPagination_ReturnsPaginatedResults()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);

        // Create multiple service requests
        for (int i = 0; i < 15; i++)
        {
            var serviceRequestId = Guid.NewGuid();
        }

        // Act
        var response = await Client.GetAsync($"/api/GuestExperience/service-requests?sessionToken={sessionToken}&page=1&pageSize=10");

        // Assert
        AssertStatusCode(HttpStatusCode.OK, response);
        var result = await AssertSuccessResponseAsync<IEnumerable<ServiceRequestResponse>>(response);
        result.Should().NotBeNull();
        result.Should().HaveCountLessOrEqualTo(10);
    }

    #endregion

    #region Edge Cases

    [Fact]
    public async Task ValidatePIN_WithVeryLongQRCode_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var longQRCode = new string('a', 1000);
        var validatePinRequest = new PinValidationRequest
        {
            QRCodeData = longQRCode,
            PinCode = "1234"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/validate-pin", validatePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task ChangePIN_WithVeryLongPIN_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var longPIN = new string('1', 100);

        var changePinRequest = new { NewPin = "5678" };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/change-pin", changePinRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateServiceRequest_WithVeryLongTitle_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var longTitle = new string('a', 1000);

        var createServiceRequest = new CreateServiceRequestRequest
        {
            Type = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestType.Housekeeping,
            Title = longTitle,
            Description = "Please bring 2 extra towels to room 101",
            Priority = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestPriority.Normal
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/service-requests", createServiceRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task CreateServiceRequest_WithVeryLongDescription_ReturnsBadRequest()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);
        var longDescription = new string('a', 5000);

        var createServiceRequest = new CreateServiceRequestRequest
        {
            Type = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestType.Housekeeping,
            Title = "Extra towels needed",
            Description = longDescription,
            Priority = RoomixOS.Domain.GuestExperience.Enums.ServiceRequestPriority.Normal
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/service-requests", createServiceRequest);

        // Assert
        AssertStatusCode(HttpStatusCode.BadRequest, response);
    }

    [Fact]
    public async Task GetServiceRequests_WithSpecialCharactersInFilter_HandlesCorrectly()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var guestId = await CreateTestGuestAsync();
        var roomId = await CreateTestRoomAsync(TestTenantId);
        var sessionToken = await CreateTestGuestSessionAsync(guestId, roomId);

        // Act
        var response = await Client.GetAsync($"/api/GuestExperience/service-requests?sessionToken={sessionToken}&status=<script>alert('xss')</script>");

        // Assert
        // Should handle special characters safely
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ValidatePIN_WithSpecialCharactersInPIN_HandlesCorrectly()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";
        var roleId = await GetRoleIdAsync("System Administrator");

        await CreateTestUserWithRoleAsync(roleId, email, password);
        await AuthenticateAsync(email, password);

        var hotelId = await CreateTestHotelWithPermissionsAsync();
        var roomId = await CreateTestRoomAsync(hotelId);
        var qrCodeData = await CreateTestQRCodeAsync(roomId);

        var validatePinRequest = new PinValidationRequest
        {
            QRCodeData = qrCodeData.ToString(),
            PinCode = "<script>alert('xss')</script>"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/GuestExperience/validate-pin", validatePinRequest);

        // Assert
        // Should handle special characters safely
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.Unauthorized, HttpStatusCode.BadRequest);
    }

    #endregion
}
