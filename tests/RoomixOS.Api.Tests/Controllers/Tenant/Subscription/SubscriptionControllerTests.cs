using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Api.Controllers.Tenant.Subscription;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Application.Tenant.Subscription.Request;
using RoomixOS.Application.Tenant.Subscription.Response;
using RoomixOS.Application.Common;
using RoomixOS.Domain.Tenant.Subscription.Enums;
using RoomixOS.TestHelpers.Builders;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace RoomixOS.Api.Tests.Controllers.Tenant.Subscription;

[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class SubscriptionControllerTests
{
    private readonly Mock<ISubscriptionService> _subscriptionServiceMock;
    private readonly Mock<ICurrentUserContext> _currentUserContextMock;
    private readonly Mock<ILogger<SubscriptionController>> _loggerMock;
    private readonly SubscriptionController _controller;

    public SubscriptionControllerTests()
    {
        _subscriptionServiceMock = new Mock<ISubscriptionService>();
        _currentUserContextMock = new Mock<ICurrentUserContext>();
        _loggerMock = new Mock<ILogger<SubscriptionController>>();
        
        _controller = new SubscriptionController(
            _subscriptionServiceMock.Object,
            _currentUserContextMock.Object,
            _loggerMock.Object);
    }

    #region Constructor Tests

    [Fact]
    public void Constructor_WithValidParameters_CreatesInstance()
    {
        // Arrange & Act
        var controller = new SubscriptionController(
            _subscriptionServiceMock.Object,
            _currentUserContextMock.Object,
            _loggerMock.Object);

        // Assert
        Assert.NotNull(controller);
    }

    #endregion

    #region GetCurrentSubscription Tests

    [Fact]
    public async Task GetCurrentSubscription_WithValidTenant_ReturnsOkResult()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var expectedSubscription = new TenantSubscriptionResponseBuilder()
            .WithId(Guid.NewGuid())
            .WithPackageId(Guid.NewGuid())
            .WithPackageName("Premium")
            .WithTier(PackageTier.Premium)
            .WithStatus(SubscriptionStatus.Active)
            .WithEndDate(DateTime.UtcNow.AddMonths(1))
            .Build();
        var successResult = Result<TenantSubscriptionResponse>.Success(expectedSubscription);

        _currentUserContextMock.Setup(x => x.TenantId).Returns(tenantId);
        _subscriptionServiceMock
            .Setup(x => x.GetTenantSubscriptionAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.GetCurrentSubscription();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(expectedSubscription, okResult.Value);
    }

    [Fact]
    public async Task GetCurrentSubscription_WhenSubscriptionNotFound_ReturnsNotFound()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var failureResult = Result<TenantSubscriptionResponse>.NotFound("Subscription not found for tenant");

        _currentUserContextMock.Setup(x => x.TenantId).Returns(tenantId);
        _subscriptionServiceMock
            .Setup(x => x.GetTenantSubscriptionAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.GetCurrentSubscription();

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
    public async Task GetCurrentSubscription_CallsServiceWithCorrectParameters()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var cancellationToken = new CancellationToken();

        _currentUserContextMock.Setup(x => x.TenantId).Returns(tenantId);
        _subscriptionServiceMock
            .Setup(x => x.GetTenantSubscriptionAsync(tenantId, cancellationToken))
            .ReturnsAsync(Result<TenantSubscriptionResponse>.Success(new TenantSubscriptionResponseBuilder().Build()));

        // Act
        await _controller.GetCurrentSubscription(cancellationToken);

        // Assert
        _subscriptionServiceMock.Verify(
            x => x.GetTenantSubscriptionAsync(tenantId, cancellationToken),
            Times.Once);
    }

    #endregion

    #region CheckFeatures Tests

    [Fact]
    public async Task CheckFeatures_WithValidFeaturesList_ReturnsOkResult()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var features = new List<FeatureType> 
        { 
            FeatureType.AdvancedAnalytics,
            FeatureType.MultiHotelManagement 
        };
        var expectedResults = new List<FeatureCheckResponse>
        {
            new FeatureCheckResponse { Feature = FeatureType.AdvancedAnalytics, IsEnabled = true },
            new FeatureCheckResponse { Feature = FeatureType.MultiHotelManagement, IsEnabled = false }
        };

        _currentUserContextMock.Setup(x => x.TenantId).Returns(tenantId);
        _subscriptionServiceMock
            .Setup(x => x.HasFeatureAsync(tenantId, FeatureType.AdvancedAnalytics, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));
        _subscriptionServiceMock
            .Setup(x => x.HasFeatureAsync(tenantId, FeatureType.MultiHotelManagement, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));

        // Act
        var result = await _controller.CheckFeatures(features);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var resultList = Assert.IsType<List<FeatureCheckResponse>>(okResult.Value);
        Assert.Equal(2, resultList.Count);
        Assert.True(resultList[0].IsEnabled);
        Assert.False(resultList[1].IsEnabled);

        VerifyLog(LogLevel.Information, $"Checking {features.Count} features for tenant: {tenantId}");
        VerifyLog(LogLevel.Information, $"Feature check completed for tenant: {tenantId}");
    }

    [Fact]
    public async Task CheckFeatures_WithEmptyFeaturesList_ReturnsBadRequest()
    {
        // Arrange
        var features = new List<FeatureType>();

        // Act
        var result = await _controller.CheckFeatures(features);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Features list cannot be empty", badRequestResult.Value);
    }

    [Fact]
    public async Task CheckFeatures_WithNullFeaturesList_ReturnsBadRequest()
    {
        // Act
        var result = await _controller.CheckFeatures(null!);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Features list cannot be empty", badRequestResult.Value);
    }

    [Fact]
    public async Task CheckFeatures_WhenFeatureCheckFails_ReturnsFeatureAsUnavailable()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var features = new List<FeatureType> { FeatureType.AdvancedAnalytics };

        _currentUserContextMock.Setup(x => x.TenantId).Returns(tenantId);
        _subscriptionServiceMock
            .Setup(x => x.HasFeatureAsync(tenantId, FeatureType.AdvancedAnalytics, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Failure("Feature check failed"));

        // Act
        var result = await _controller.CheckFeatures(features);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var resultList = Assert.IsType<List<FeatureCheckResponse>>(okResult.Value);
        Assert.Single(resultList);
        Assert.False(resultList[0].IsEnabled);
    }

    #endregion

    #region GetTenantFeatures Tests

    [Fact]
    public async Task GetTenantFeatures_ReturnsOkResult()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var expectedFeatures = new List<FeatureCheckResponse>
        {
            new FeatureCheckResponse { Feature = FeatureType.BasicAnalytics, IsEnabled = true },
            new FeatureCheckResponse { Feature = FeatureType.AdvancedAnalytics, IsEnabled = false }
        };
        var successResult = Result<IEnumerable<FeatureCheckResponse>>.Success(expectedFeatures);

        _currentUserContextMock.Setup(x => x.TenantId).Returns(tenantId);
        _subscriptionServiceMock
            .Setup(x => x.GetTenantFeaturesAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.GetTenantFeatures();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(expectedFeatures, okResult.Value);
    }

    [Fact]
    public async Task GetTenantFeatures_WhenServiceFails_ReturnsFailureResult()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var failureResult = Result<IEnumerable<FeatureCheckResponse>>.Failure("Failed to retrieve tenant features");

        _currentUserContextMock.Setup(x => x.TenantId).Returns(tenantId);
        _subscriptionServiceMock
            .Setup(x => x.GetTenantFeaturesAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.GetTenantFeatures();

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task GetTenantFeatures_CallsServiceWithCorrectParameters()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var cancellationToken = new CancellationToken();

        _currentUserContextMock.Setup(x => x.TenantId).Returns(tenantId);
        _subscriptionServiceMock
            .Setup(x => x.GetTenantFeaturesAsync(tenantId, cancellationToken))
            .ReturnsAsync(Result<IEnumerable<FeatureCheckResponse>>.Success(new List<FeatureCheckResponse>()));

        // Act
        await _controller.GetTenantFeatures(cancellationToken);

        // Assert
        _subscriptionServiceMock.Verify(
            x => x.GetTenantFeaturesAsync(tenantId, cancellationToken),
            Times.Once);
    }

    #endregion

    #region GetSubscriptionStatus Tests

    [Fact]
    public async Task GetSubscriptionStatus_WhenActive_ReturnsTrue()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var successResult = Result<bool>.Success(true);

        _currentUserContextMock.Setup(x => x.TenantId).Returns(tenantId);
        _subscriptionServiceMock
            .Setup(x => x.IsSubscriptionActiveAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.GetSubscriptionStatus();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.True((bool)okResult.Value!);

        VerifyLog(LogLevel.Information, $"Checking subscription status for tenant: {tenantId}");
    }

    [Fact]
    public async Task GetSubscriptionStatus_WhenInactive_ReturnsFalse()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var successResult = Result<bool>.Success(false);

        _currentUserContextMock.Setup(x => x.TenantId).Returns(tenantId);
        _subscriptionServiceMock
            .Setup(x => x.IsSubscriptionActiveAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.GetSubscriptionStatus();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.False((bool)okResult.Value!);
    }

    [Fact]
    public async Task GetSubscriptionStatus_WhenServiceFails_ReturnsFailureResult()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var failureResult = Result<bool>.Failure("Failed to check subscription status");

        _currentUserContextMock.Setup(x => x.TenantId).Returns(tenantId);
        _subscriptionServiceMock
            .Setup(x => x.IsSubscriptionActiveAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.GetSubscriptionStatus();

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequestResult.Value);
    }

    #endregion

    #region PurchaseSubscriptionAsync Tests

    [Fact]
    public async Task PurchaseSubscriptionAsync_WithValidRequest_ReturnsOkResult()
    {
        // Arrange
        var request = new PurchaseSubscriptionRequest
        {
            PackageTier = PackageTier.Premium,
        };
        var expectedResponse = new SubscriptionPurchaseResponse
        {
            Success = true,
            TransactionId = Guid.NewGuid().ToString(),
            Message = "Subscription purchased successfully",
            Subscription = new TenantSubscriptionResponseBuilder().Build()
        };
        var successResult = Result<SubscriptionPurchaseResponse>.Success(expectedResponse);

        _subscriptionServiceMock
            .Setup(x => x.PurchaseSubscriptionForUserAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.PurchaseSubscriptionAsync(request);

        // Assert
        var createdResult = Assert.IsType<CreatedResult>(result.Result);
        Assert.Equal(expectedResponse, createdResult.Value);

        VerifyLog(LogLevel.Information, $"Received subscription purchase request from user, Package: {request.PackageTier}");
        VerifyLog(LogLevel.Information, "Subscription purchased successfully for user");
    }

    [Fact]
    public async Task PurchaseSubscriptionAsync_WhenServiceFails_ReturnsBadRequest()
    {
        // Arrange
        var request = new PurchaseSubscriptionRequest
        {
            PackageTier = PackageTier.Professional,
        };
        var failureResult = Result<SubscriptionPurchaseResponse>.BadRequest("Payment method is invalid");

        _subscriptionServiceMock
            .Setup(x => x.PurchaseSubscriptionForUserAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.PurchaseSubscriptionAsync(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task PurchaseSubscriptionAsync_CallsServiceWithCorrectParameters()
    {
        // Arrange
        var request = new PurchaseSubscriptionRequest
        {
            PackageTier = PackageTier.Enterprise,

        };
        var cancellationToken = new CancellationToken();

        _subscriptionServiceMock
            .Setup(x => x.PurchaseSubscriptionForUserAsync(request, cancellationToken))
            .ReturnsAsync(Result<SubscriptionPurchaseResponse>.Success(new SubscriptionPurchaseResponse
            {
                Success = true,
                Subscription = new TenantSubscriptionResponseBuilder().Build()
            }));

        // Act
        await _controller.PurchaseSubscriptionAsync(request, cancellationToken);

        // Assert
        _subscriptionServiceMock.Verify(
            x => x.PurchaseSubscriptionForUserAsync(request, cancellationToken),
            Times.Once);
    }

    #endregion

    #region Service Interaction Verification Tests

    [Fact]
    public async Task AllMethods_UseTenantIdFromCurrentUserContext()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        _currentUserContextMock.Setup(x => x.TenantId).Returns(tenantId);

        _subscriptionServiceMock
            .Setup(x => x.GetTenantSubscriptionAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<TenantSubscriptionResponse>.Success(new TenantSubscriptionResponse()));

        _subscriptionServiceMock
            .Setup(x => x.IsSubscriptionActiveAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));

        // Act
        await _controller.GetCurrentSubscription();
        await _controller.GetSubscriptionStatus();

        // Assert
        _subscriptionServiceMock.Verify(
            x => x.GetTenantSubscriptionAsync(tenantId, It.IsAny<CancellationToken>()),
            Times.Once);
        _subscriptionServiceMock.Verify(
            x => x.IsSubscriptionActiveAsync(tenantId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region Error Handling Tests

    [Fact]
    public async Task Methods_WhenServiceThrowsException_PropagatesException()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var exception = new InvalidOperationException("Service error");

        _currentUserContextMock.Setup(x => x.TenantId).Returns(tenantId);
        _subscriptionServiceMock
            .Setup(x => x.GetTenantSubscriptionAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _controller.GetCurrentSubscription());
    }

    #endregion

    #region Helper Methods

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
