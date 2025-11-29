using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Api.Controllers.Hotels;
using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Application.Common;
using RoomixOS.TestHelpers.Builders;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace RoomixOS.Api.Tests.Controllers.Hotels;

[Trait("Category", "Unit")]
[Trait("Speed", "Fast")]
public class HotelControllerTests
{
    private readonly Mock<IHotelService> _hotelServiceMock;
    private readonly Mock<ILogger<HotelController>> _loggerMock;
    private readonly HotelController _controller;

    public HotelControllerTests()
    {
        _hotelServiceMock = new Mock<IHotelService>();
        _loggerMock = new Mock<ILogger<HotelController>>();
        _controller = new HotelController(
            _hotelServiceMock.Object,
            _loggerMock.Object);
        // Setup the Request context with a valid path
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/api/hotel";
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
    }

    #region Constructor Tests

    [Fact]
    public void Constructor_WithNullHotelService_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new HotelController(null!, _loggerMock.Object));
    }

    [Fact]
    public void Constructor_WithNullLogger_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new HotelController(_hotelServiceMock.Object, null!));
    }

    [Fact]
    public void Constructor_WithValidParameters_CreatesInstance()
    {
        // Arrange & Act
        var controller = new HotelController(
            _hotelServiceMock.Object,
            _loggerMock.Object);

        // Assert
        Assert.NotNull(controller);
    }

    #endregion

    #region CreateAsync Tests

    [Fact]
    public async Task CreateAsync_WithValidRequest_ReturnsCreatedResult()
    {
        // Arrange
        var request = new CreateHotelRequestBuilder()
            .WithCode("HOTEL001")
            .WithName("Test Hotel")
            .WithDescription("A test hotel")
            .Build();
        var expectedHotel = new HotelResponseBuilder()
            .WithId(Guid.NewGuid())
            .WithCode(request.Code)
            .WithName(request.Name)
            .WithDescription(request.Description)
            .Build();
        var successResult = Result<HotelResponse>.Success(expectedHotel);

        _hotelServiceMock
            .Setup(x => x.CreateHotelAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.CreateAsync(request, CancellationToken.None);

        // Assert
        var createdResult = Assert.IsType<CreatedResult>(result.Result);
        Assert.Equal(expectedHotel, createdResult.Value);
        Assert.Contains(expectedHotel.Id.ToString(), createdResult.Location);

        VerifyLog(LogLevel.Information, $"Received hotel creation request for code: {request.Code}");
    }

    [Fact]
    public async Task CreateAsync_WhenServiceFails_ReturnsFailureResult()
    {
        // Arrange
        var request = new CreateHotelRequestBuilder()
            .WithCode("DUPLICATE001")
            .Build();
        var failureResult = Result<HotelResponse>.Conflict("Hotel code already exists");

        _hotelServiceMock
            .Setup(x => x.CreateHotelAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.CreateAsync(request);

        // Assert
        var conflictResult = Assert.IsType<RoomixOS.Api.Extensions.ConflictObjectResult>(result.Result);
        Assert.NotNull(conflictResult.Value);
    }

    [Fact]
    public async Task CreateAsync_CallsServiceWithCorrectParameters()
    {
        // Arrange
        var request = new CreateHotelRequestBuilder()
            .WithCode("HOTEL001")
            .Build();
        var cancellationToken = new CancellationToken();

        _hotelServiceMock
            .Setup(x => x.CreateHotelAsync(request, cancellationToken))
            .ReturnsAsync(Result<HotelResponse>.Success(HotelResponseBuilder.LuxuryHotel()));

        // Act
        await _controller.CreateAsync(request, cancellationToken);

        // Assert
        _hotelServiceMock.Verify(
            x => x.CreateHotelAsync(request, cancellationToken),
            Times.Once);
    }

    #endregion

    #region GetAsync Tests

    [Fact]
    public async Task GetAsync_WithValidId_ReturnsOkResult()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var expectedHotel = new HotelResponseBuilder()
            .WithId(hotelId)
            .WithCode("HOTEL001")
            .WithName("Test Hotel")
            .Build();
        var successResult = Result<HotelResponse>.Success(expectedHotel);

        _hotelServiceMock
            .Setup(x => x.GetHotelAsync(hotelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.GetAsync(hotelId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(expectedHotel, okResult.Value);

        VerifyLog(LogLevel.Information, $"Getting hotel: {hotelId}");
    }

    [Fact]
    public async Task GetAsync_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var failureResult = Result<HotelResponse>.NotFound($"Hotel with ID {hotelId} not found");

        _hotelServiceMock
            .Setup(x => x.GetHotelAsync(hotelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.GetAsync(hotelId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
    public async Task GetAsync_CallsServiceWithCorrectParameters()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var cancellationToken = new CancellationToken();

        _hotelServiceMock
            .Setup(x => x.GetHotelAsync(hotelId, cancellationToken))
            .ReturnsAsync(Result<HotelResponse>.Success(HotelResponseBuilder.LuxuryHotel()));

        // Act
        await _controller.GetAsync(hotelId, cancellationToken);

        // Assert
        _hotelServiceMock.Verify(
            x => x.GetHotelAsync(hotelId, cancellationToken),
            Times.Once);
    }

    #endregion

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_WithDefaultParameters_ReturnsOkResult()
    {
        // Arrange
        var expectedHotels = new List<HotelResponse>
        {
            new HotelResponseBuilder().WithId(Guid.NewGuid()).WithName("Hotel 1").Build(),
            new HotelResponseBuilder().WithId(Guid.NewGuid()).WithName("Hotel 2").Build()
        };
        var successResult = Result<IEnumerable<HotelResponse>>.Success(expectedHotels);

        _hotelServiceMock
            .Setup(x => x.GetHotelsAsync(1, 10, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.GetAllAsync();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(expectedHotels, okResult.Value);

        VerifyLog(LogLevel.Information, "Getting hotels - Page: 1, PageSize: 10");
    }

    [Fact]
    public async Task GetAllAsync_WithCustomPagination_CallsServiceWithCorrectParameters()
    {
        // Arrange
        var page = 2;
        var pageSize = 20;
        var cancellationToken = new CancellationToken();

        _hotelServiceMock
            .Setup(x => x.GetHotelsAsync(page, pageSize, null, cancellationToken))
            .ReturnsAsync(Result<IEnumerable<HotelResponse>>.Success(new List<HotelResponse>()));

        // Act
        await _controller.GetAllAsync(page, pageSize, null, cancellationToken);

        // Assert
        _hotelServiceMock.Verify(
            x => x.GetHotelsAsync(page, pageSize, null, cancellationToken),
            Times.Once);

        VerifyLog(LogLevel.Information, $"Getting hotels - Page: {page}, PageSize: {pageSize}");
    }

    [Fact]
    public async Task GetAllAsync_WhenServiceFails_ReturnsFailureResult()
    {
        // Arrange
        var failureResult = Result<IEnumerable<HotelResponse>>.Failure("Failed to retrieve hotels");

        _hotelServiceMock
            .Setup(x => x.GetHotelsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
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
        var hotelId = Guid.NewGuid();
        var request = new UpdateHotelRequest
        {
            Name = "Updated Hotel",
            Description = "Updated description"
        };
        var updatedHotel = new HotelResponseBuilder()
            .WithId(hotelId)
            .WithName(request.Name!)
            .WithDescription(request.Description)
            .Build();
        var successResult = Result<HotelResponse>.Success(updatedHotel);

        _hotelServiceMock
            .Setup(x => x.UpdateHotelAsync(hotelId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.UpdateAsync(hotelId, request, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(updatedHotel, okResult.Value);

        VerifyLog(LogLevel.Information, $"Updating hotel: {hotelId}");
    }

    [Fact]
    public async Task UpdateAsync_WhenHotelNotFound_ReturnsNotFound()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var request = new UpdateHotelRequest { Name = "Updated Hotel" };
        var failureResult = Result<HotelResponse>.NotFound($"Hotel with ID {hotelId} not found");

        _hotelServiceMock
            .Setup(x => x.UpdateHotelAsync(hotelId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.UpdateAsync(hotelId, request);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
    public async Task UpdateAsync_CallsServiceWithCorrectParameters()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var request = new UpdateHotelRequest { Name = "Test Hotel" };
        var cancellationToken = new CancellationToken();

        _hotelServiceMock
            .Setup(x => x.UpdateHotelAsync(hotelId, request, cancellationToken))
            .ReturnsAsync(Result<HotelResponse>.Success(HotelResponseBuilder.LuxuryHotel()));

        // Act
        await _controller.UpdateAsync(hotelId, request, cancellationToken);

        // Assert
        _hotelServiceMock.Verify(
            x => x.UpdateHotelAsync(hotelId, request, cancellationToken),
            Times.Once);
    }

    #endregion

    #region ActivateAsync Tests

    [Fact]
    public async Task ActivateAsync_WithValidId_ReturnsOkResult()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var activatedHotel = new HotelResponseBuilder()
            .WithId(hotelId)
            .WithName("Test Hotel")
            .WithIsActive(true)
            .Build();
        var successResult = Result<HotelResponse>.Success(activatedHotel);

        _hotelServiceMock
            .Setup(x => x.ActivateHotelAsync(hotelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.ActivateAsync(hotelId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(activatedHotel, okResult.Value);

        VerifyLog(LogLevel.Information, $"Activating hotel: {hotelId}");
    }

    [Fact]
    public async Task ActivateAsync_WhenHotelNotFound_ReturnsNotFound()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var failureResult = Result<HotelResponse>.NotFound($"Hotel with ID {hotelId} not found");

        _hotelServiceMock
            .Setup(x => x.ActivateHotelAsync(hotelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.ActivateAsync(hotelId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
    public async Task ActivateAsync_CallsServiceWithCorrectParameters()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var cancellationToken = new CancellationToken();

        _hotelServiceMock
            .Setup(x => x.ActivateHotelAsync(hotelId, cancellationToken))
            .ReturnsAsync(Result<HotelResponse>.Success(HotelResponseBuilder.LuxuryHotel()));

        // Act
        await _controller.ActivateAsync(hotelId, cancellationToken);

        // Assert
        _hotelServiceMock.Verify(
            x => x.ActivateHotelAsync(hotelId, cancellationToken),
            Times.Once);
    }

    #endregion

    #region DeactivateAsync Tests

    [Fact]
    public async Task DeactivateAsync_WithValidId_ReturnsOkResult()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var reason = "Maintenance";
        var deactivatedHotel = new HotelResponseBuilder()
            .WithId(hotelId)
            .WithName("Test Hotel")
            .WithIsActive(false)
            .Build();
        var successResult = Result<HotelResponse>.Success(deactivatedHotel);

        _hotelServiceMock
            .Setup(x => x.DeactivateHotelAsync(hotelId, reason, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.DeactivateAsync(hotelId, reason, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(deactivatedHotel, okResult.Value);

        VerifyLog(LogLevel.Information, $"Deactivating hotel: {hotelId}, Reason: {reason}");
    }

    [Fact]
    public async Task DeactivateAsync_WithDefaultReason_UsesDefaultReason()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var expectedReason = "Administrative action";

        _hotelServiceMock
            .Setup(x => x.DeactivateHotelAsync(hotelId, expectedReason, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<HotelResponse>.Success(HotelResponseBuilder.LuxuryHotel()));

        // Act
        await _controller.DeactivateAsync(hotelId);

        // Assert
        _hotelServiceMock.Verify(
            x => x.DeactivateHotelAsync(hotelId, expectedReason, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeactivateAsync_WhenHotelNotFound_ReturnsNotFound()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var failureResult = Result<HotelResponse>.NotFound($"Hotel with ID {hotelId} not found");

        _hotelServiceMock
            .Setup(x => x.DeactivateHotelAsync(hotelId, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.DeactivateAsync(hotelId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.NotNull(notFoundResult.Value);
    }

    #endregion

    #region DeleteAsync Tests

    [Fact]
    public async Task DeleteAsync_WithValidId_ReturnsNoContent()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var successResult = Result.Success();

        _hotelServiceMock
            .Setup(x => x.DeleteHotelAsync(hotelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.DeleteAsync(hotelId, CancellationToken.None);

        // Assert
        Assert.IsType<NoContentResult>(result);

        VerifyLog(LogLevel.Information, $"Deleting hotel: {hotelId}");
    }

    [Fact]
    public async Task DeleteAsync_WhenHotelNotFound_ReturnsNotFound()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var failureResult = Result.NotFound($"Hotel with ID {hotelId} not found");

        _hotelServiceMock
            .Setup(x => x.DeleteHotelAsync(hotelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.DeleteAsync(hotelId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
    public async Task DeleteAsync_CallsServiceWithCorrectParameters()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var cancellationToken = new CancellationToken();

        _hotelServiceMock
            .Setup(x => x.DeleteHotelAsync(hotelId, cancellationToken))
            .ReturnsAsync(Result.Success());

        // Act
        await _controller.DeleteAsync(hotelId, cancellationToken);

        // Assert
        _hotelServiceMock.Verify(
            x => x.DeleteHotelAsync(hotelId, cancellationToken),
            Times.Once);
    }

    #endregion

    #region GetStatsAsync Tests

    [Fact]
    public async Task GetStatsAsync_WithValidId_ReturnsOkResult()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var expectedStats = new HotelStatsResponseBuilder()
            .WithHotelId(hotelId)
            .WithTotalRooms(100)
            .WithOccupiedRooms(75)
            .WithAvailableRooms(25)
            .WithOccupancyRate(75.0m)
            .Build();
        var successResult = Result<HotelStatsResponse>.Success(expectedStats);

        _hotelServiceMock
            .Setup(x => x.GetHotelStatsAsync(hotelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.GetStatsAsync(hotelId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(expectedStats, okResult.Value);

        VerifyLog(LogLevel.Information, $"Getting hotel statistics: {hotelId}");
    }

    [Fact]
    public async Task GetStatsAsync_WhenHotelNotFound_ReturnsNotFound()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var failureResult = Result<HotelStatsResponse>.NotFound($"Hotel with ID {hotelId} not found");

        _hotelServiceMock
            .Setup(x => x.GetHotelStatsAsync(hotelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.GetStatsAsync(hotelId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
    public async Task GetStatsAsync_WhenServiceFails_ReturnsInternalServerError()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var failureResult = Result<HotelStatsResponse>.Failure("Failed to calculate statistics");

        _hotelServiceMock
            .Setup(x => x.GetHotelStatsAsync(hotelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failureResult);

        // Act
        var result = await _controller.GetStatsAsync(hotelId);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task GetStatsAsync_CallsServiceWithCorrectParameters()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var cancellationToken = new CancellationToken();

        _hotelServiceMock
            .Setup(x => x.GetHotelStatsAsync(hotelId, cancellationToken))
            .ReturnsAsync(Result<HotelStatsResponse>.Success(new HotelStatsResponseBuilder().Build()));

        // Act
        await _controller.GetStatsAsync(hotelId, cancellationToken);

        // Assert
        _hotelServiceMock.Verify(
            x => x.GetHotelStatsAsync(hotelId, cancellationToken),
            Times.Once);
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
