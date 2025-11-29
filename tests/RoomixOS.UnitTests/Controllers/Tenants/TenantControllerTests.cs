using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Api.Controllers.Tenants;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Tenant.Interfaces;
using RoomixOS.Application.Tenant.Request;
using RoomixOS.Application.Tenant.Response;
using RoomixOS.Application.Common;
using RoomixOS.TestHelpers.Mocks;
using RoomixOS.Domain.Tenant.Enums;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using RoomixOS.Application.Auth.Response;

namespace RoomixOS.UnitTests.Controllers.Tenants;

public class TenantControllerTests
{
    private readonly Mock<ITenantService> _tenantServiceMock;
    private readonly Mock<ILogger<TenantController>> _loggerMock;
    private readonly MockCurrentUserContext _currentUserContext;
    private readonly TenantController _controller;

    public TenantControllerTests()
    {
        _tenantServiceMock = new Mock<ITenantService>();
        _loggerMock = new Mock<ILogger<TenantController>>();
        _currentUserContext = new MockCurrentUserContext();
        _controller = new TenantController(
            _tenantServiceMock.Object,
            _loggerMock.Object);
    }

    #region Constructor Tests

    [Fact]
    public void Constructor_WithNullTenantService_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new TenantController(null!, _loggerMock.Object));
    }

    [Fact]
    public void Constructor_WithNullLogger_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new TenantController(_tenantServiceMock.Object, null!));
    }

    [Fact]
    public void Constructor_WithValidParameters_CreatesInstance()
    {
        // Arrange & Act
        var controller = new TenantController(
            _tenantServiceMock.Object,
            _loggerMock.Object);

        // Assert
        Assert.NotNull(controller);
    }

    #endregion

    #region GetAsync Tests

    [Fact]
    public async Task GetAsync_WithValidId_ReturnsOkResult()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var expectedTenant = CreateSampleTenantResponse("Test Hotel Group", "testhotel.com", tenantId);
        var successResult = Result<TenantResponse>.Success(expectedTenant);

        _tenantServiceMock
            .Setup(x => x.GetTenantAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.GetAsync(tenantId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(expectedTenant, okResult.Value);

        VerifyLog(LogLevel.Information, $"Getting hotel group: {tenantId}");
    }

    [Fact]
    public async Task GetAsync_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var failureResult = Result<TenantResponse>.NotFound($"Tenant with ID {tenantId} not found");

        _tenantServiceMock
            .Setup(x => x.GetTenantAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.GetAsync(tenantId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
    public async Task GetAsync_CallsServiceWithCorrectParameters()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var cancellationToken = new CancellationToken();

        _tenantServiceMock
            .Setup(x => x.GetTenantAsync(tenantId, cancellationToken))
            .ReturnsAsync(Result<TenantResponse>.Success(CreateSampleTenantResponse()));

        // Act
        await _controller.GetAsync(tenantId, cancellationToken);

        // Assert
        _tenantServiceMock.Verify(
            x => x.GetTenantAsync(tenantId, cancellationToken),
            Times.Once);
    }

    #endregion

    #region GetMyTenantAsync Tests

    [Fact]
    public async Task GetMyTenantAsync_ReturnsOkResult()
    {
        // Arrange
        var expectedTenant = CreateSampleTenantResponse("My Hotel Group", "myhotel.com");
        var successResult = Result<TenantResponse>.Success(expectedTenant);

        _tenantServiceMock
            .Setup(x => x.GetMyTenantAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.GetMyTenantAsync(CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(expectedTenant, okResult.Value);
    }

    [Fact]
    public async Task GetMyTenantAsync_WhenUserHasNoTenant_ReturnsNotFound()
    {
        // Arrange
        var failureResult = Result<TenantResponse>.NotFound("User has no associated tenant");

        _tenantServiceMock
            .Setup(x => x.GetMyTenantAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.GetMyTenantAsync();

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
    public async Task GetMyTenantAsync_CallsServiceWithCorrectParameters()
    {
        // Arrange
        var cancellationToken = new CancellationToken();

        _tenantServiceMock
            .Setup(x => x.GetMyTenantAsync(cancellationToken))
            .ReturnsAsync(Result<TenantResponse>.Success(CreateSampleTenantResponse()));

        // Act
        await _controller.GetMyTenantAsync(cancellationToken);

        // Assert
        _tenantServiceMock.Verify(
            x => x.GetMyTenantAsync(cancellationToken),
            Times.Once);
    }

    #endregion

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_WithDefaultParameters_ReturnsOkResult()
    {
        // Arrange
        var expectedTenants = new List<TenantResponse>
        {
            CreateSampleTenantResponse("Hotel Group 1", "hotel1.com"),
            CreateSampleTenantResponse("Hotel Group 2", "hotel2.com")
        };
        var successResult = Result<IEnumerable<TenantResponse>>.Success(expectedTenants);

        _tenantServiceMock
            .Setup(x => x.GetAllTenantsAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.GetAllAsync();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(expectedTenants, okResult.Value);

        VerifyLog(LogLevel.Information, "Getting all hotel groups - Page: 1, PageSize: 10");
    }

    [Fact]
    public async Task GetAllAsync_WithCustomPagination_CallsServiceWithCorrectParameters()
    {
        // Arrange
        var page = 2;
        var pageSize = 20;
        var cancellationToken = new CancellationToken();

        _tenantServiceMock
            .Setup(x => x.GetAllTenantsAsync(page, pageSize, cancellationToken))
            .ReturnsAsync(Result<IEnumerable<TenantResponse>>.Success(new List<TenantResponse>()));

        // Act
        await _controller.GetAllAsync(page, pageSize, cancellationToken);

        // Assert
        _tenantServiceMock.Verify(
            x => x.GetAllTenantsAsync(page, pageSize, cancellationToken),
            Times.Once);

        VerifyLog(LogLevel.Information, $"Getting all hotel groups - Page: {page}, PageSize: {pageSize}");
    }

    [Fact]
    public async Task GetAllAsync_WhenServiceFails_ReturnsFailureResult()
    {
        // Arrange
        var failureResult = Result<IEnumerable<TenantResponse>>.BadRequest("Failed to retrieve tenants");

        _tenantServiceMock
            .Setup(x => x.GetAllTenantsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.GetAllAsync();

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequestResult.Value);
    }

    #endregion

    #region UpdateAsync Tests

    [Fact]
    public async Task UpdateAsync_WithValidRequest_ReturnsOkResult()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var request = new UpdateTenantRequest
        {
            Name = "Updated Hotel Group",
            LegalName = "Updated Hotel Group LLC"
        };
        var updatedTenant = CreateSampleTenantResponse(request.Name, "testhotel.com", tenantId);
        var successResult = Result<TenantResponse>.Success(updatedTenant);

        _tenantServiceMock
            .Setup(x => x.UpdateTenantAsync(tenantId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.UpdateAsync(tenantId, request, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(updatedTenant, okResult.Value);

        VerifyLog(LogLevel.Information, $"Updating hotel group: {tenantId}");
    }

    [Fact]
    public async Task UpdateAsync_WhenTenantNotFound_ReturnsNotFound()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var request = new UpdateTenantRequest { Name = "Updated Hotel Group" };
        var failureResult = Result<TenantResponse>.NotFound($"Tenant with ID {tenantId} not found");

        _tenantServiceMock
            .Setup(x => x.UpdateTenantAsync(tenantId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.UpdateAsync(tenantId, request);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
    public async Task UpdateAsync_CallsServiceWithCorrectParameters()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var request = new UpdateTenantRequest { Name = "Test Hotel Group" };
        var cancellationToken = new CancellationToken();

        _tenantServiceMock
            .Setup(x => x.UpdateTenantAsync(tenantId, request, cancellationToken))
            .ReturnsAsync(Result<TenantResponse>.Success(CreateSampleTenantResponse()));

        // Act
        await _controller.UpdateAsync(tenantId, request, cancellationToken);

        // Assert
        _tenantServiceMock.Verify(
            x => x.UpdateTenantAsync(tenantId, request, cancellationToken),
            Times.Once);
    }

    #endregion

    #region ActivateAsync Tests

    [Fact]
    public async Task ActivateAsync_WithValidId_ReturnsOkResult()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var activatedTenant = CreateSampleTenantResponse("Test Hotel Group", "testhotel.com", tenantId, isActive: true);
        var successResult = Result<TenantResponse>.Success(activatedTenant);

        _tenantServiceMock
            .Setup(x => x.ActivateTenantAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.ActivateAsync(tenantId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(activatedTenant, okResult.Value);

        VerifyLog(LogLevel.Information, $"Activating hotel group: {tenantId}");
    }

    [Fact]
    public async Task ActivateAsync_WhenTenantNotFound_ReturnsNotFound()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var failureResult = Result<TenantResponse>.NotFound($"Tenant with ID {tenantId} not found");

        _tenantServiceMock
            .Setup(x => x.ActivateTenantAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.ActivateAsync(tenantId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
    public async Task ActivateAsync_CallsServiceWithCorrectParameters()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var cancellationToken = new CancellationToken();

        _tenantServiceMock
            .Setup(x => x.ActivateTenantAsync(tenantId, cancellationToken))
            .ReturnsAsync(Result<TenantResponse>.Success(CreateSampleTenantResponse()));

        // Act
        await _controller.ActivateAsync(tenantId, cancellationToken);

        // Assert
        _tenantServiceMock.Verify(
            x => x.ActivateTenantAsync(tenantId, cancellationToken),
            Times.Once);
    }

    #endregion

    #region SuspendAsync Tests

    [Fact]
    public async Task SuspendAsync_WithValidId_ReturnsOkResult()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var reason = "Policy violation";
        var suspendedTenant = CreateSampleTenantResponse("Test Hotel Group", "testhotel.com", tenantId, isActive: false);
        var successResult = Result<TenantResponse>.Success(suspendedTenant);

        _tenantServiceMock
            .Setup(x => x.SuspendTenantAsync(tenantId, reason, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.SuspendAsync(tenantId, reason, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(suspendedTenant, okResult.Value);

        VerifyLog(LogLevel.Information, $"Suspending hotel group: {tenantId}, Reason: {reason}");
    }

    [Fact]
    public async Task SuspendAsync_WithDefaultReason_UsesDefaultReason()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var expectedReason = "Administrative action";

        _tenantServiceMock
            .Setup(x => x.SuspendTenantAsync(tenantId, expectedReason, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<TenantResponse>.Success(CreateSampleTenantResponse()));

        // Act
        await _controller.SuspendAsync(tenantId);

        // Assert
        _tenantServiceMock.Verify(
            x => x.SuspendTenantAsync(tenantId, expectedReason, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task SuspendAsync_WhenTenantNotFound_ReturnsNotFound()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var failureResult = Result<TenantResponse>.NotFound($"Tenant with ID {tenantId} not found");

        _tenantServiceMock
            .Setup(x => x.SuspendTenantAsync(tenantId, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.SuspendAsync(tenantId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.NotNull(notFoundResult.Value);
    }

    #endregion

    #region UpdateOnboardingProgressAsync Tests

    [Fact]
    public async Task UpdateOnboardingProgressAsync_WithValidProgress_ReturnsOkResult()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var progress = 75;
        var updatedTenant = CreateSampleTenantResponse("Test Hotel Group", "testhotel.com", tenantId, onboardingProgress: progress);
        var successResult = Result<TenantResponse>.Success(updatedTenant);

        _tenantServiceMock
            .Setup(x => x.UpdateOnboardingProgressAsync(tenantId, progress, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.UpdateOnboardingProgressAsync(tenantId, progress, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(updatedTenant, okResult.Value);

        VerifyLog(LogLevel.Information, $"Updating onboarding progress for hotel group: {tenantId}, Progress: {progress}%");
    }

    [Fact]
    public async Task UpdateOnboardingProgressAsync_WithInvalidProgress_ReturnsBadRequest()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var progress = 150; // Invalid progress > 100
        var failureResult = Result<TenantResponse>.BadRequest("Progress must be between 0 and 100");

        _tenantServiceMock
            .Setup(x => x.UpdateOnboardingProgressAsync(tenantId, progress, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.UpdateOnboardingProgressAsync(tenantId, progress);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task UpdateOnboardingProgressAsync_WhenTenantNotFound_ReturnsNotFound()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var progress = 50;
        var failureResult = Result<TenantResponse>.NotFound($"Tenant with ID {tenantId} not found");

        _tenantServiceMock
            .Setup(x => x.UpdateOnboardingProgressAsync(tenantId, progress, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.UpdateOnboardingProgressAsync(tenantId, progress);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
    public async Task UpdateOnboardingProgressAsync_CallsServiceWithCorrectParameters()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var progress = 80;
        var cancellationToken = new CancellationToken();

        _tenantServiceMock
            .Setup(x => x.UpdateOnboardingProgressAsync(tenantId, progress, cancellationToken))
            .ReturnsAsync(Result<TenantResponse>.Success(CreateSampleTenantResponse()));

        // Act
        await _controller.UpdateOnboardingProgressAsync(tenantId, progress, cancellationToken);

        // Assert
        _tenantServiceMock.Verify(
            x => x.UpdateOnboardingProgressAsync(tenantId, progress, cancellationToken),
            Times.Once);
    }

    #endregion

    #region Helper Methods

    private static TenantResponse CreateSampleTenantResponse(
        string name = "Test Hotel Group",
        string domain = "testhotel.com",
        Guid? id = null,
        bool isActive = true,
        int onboardingProgress = 50)
    {
        return new TenantResponse
        {
            Id = id ?? Guid.NewGuid(),
            Name = name,
            Domain = domain,
            LegalName = $"{name} LLC",
            BusinessNumber = "123-456-789",
            ContactEmail = $"contact@{domain}",
            ContactPhone = "+1234567890",
            HeadquartersAddress = "123 Business Ave",
            HeadquartersCity = "Test City",
            HeadquartersState = "TS",
            HeadquartersCountry = "Test Country",
            HeadquartersPostalCode = "12345",
            Website = $"https://{domain}",
            IndustryType = "Hospitality",
            PropertyCount = 5,
            BrandLogoUrl = "",
            BrandColorPrimary = "#000000",
            BrandColorSecondary = "#FFFFFF",
            Status = TenantStatus.Active,
            IsActive = isActive,
            ActivatedAt = DateTime.UtcNow,
            OnboardingProgress = onboardingProgress,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    private void VerifyLog(LogLevel logLevel, string expectedMessage)
    {
        _loggerMock.Verify(
            x => x.Log(
                logLevel,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains(expectedMessage)),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    #endregion
}
