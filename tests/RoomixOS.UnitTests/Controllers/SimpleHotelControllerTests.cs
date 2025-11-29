using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using RoomixOS.Api.Controllers.Hotels;
using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Application.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace RoomixOS.UnitTests.Controllers;

public class SimpleHotelControllerTests
{
    private readonly Mock<IHotelService> _hotelServiceMock;
    private readonly Mock<ILogger<HotelController>> _loggerMock;
    private readonly HotelController _controller;

    public SimpleHotelControllerTests()
    {
        _hotelServiceMock = new Mock<IHotelService>();
        _loggerMock = new Mock<ILogger<HotelController>>();
        _controller = new HotelController(
            _hotelServiceMock.Object,
            _loggerMock.Object);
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

    [Fact]
    public async Task GetAsync_WithValidId_ReturnsOkResult()
    {
        // Arrange
        var hotelId = Guid.NewGuid();
        var expectedHotel = new HotelResponse
        {
            Id = hotelId,
            TenantId = Guid.NewGuid(),
            Code = "HOTEL001",
            Name = "Test Hotel",
            Type = RoomixOS.Domain.Hotels.Enums.HotelType.Hotel,
            TypeName = "Hotel",
            StarRating = 3,
            Status = RoomixOS.Domain.Hotels.Enums.HotelStatus.Active,
            StatusName = "Active",
            IsActive = true,
            FullAddress = "123 Test St, Test City, TC 12345",
            AddressLine1 = "123 Test St",
            City = "Test City",
            State = "TC",
            Country = "Test Country",
            PostalCode = "12345",
            Phone = "+1234567890",
            Email = "test@hotel.com",
            CheckInTime = new TimeOnly(15, 0),
            CheckInTimeFormatted = "3:00 PM",
            CheckOutTime = new TimeOnly(11, 0),
            CheckOutTimeFormatted = "11:00 AM",
            Currency = "USD",
            TimeZone = "America/New_York",
            Services = RoomixOS.Domain.Hotels.Enums.ServiceDepartments.None,
            ServicesList = new List<string>(),
            CreatedAt = DateTime.UtcNow
        };
        var successResult = Result<HotelResponse>.Success(expectedHotel);

        _hotelServiceMock
            .Setup(x => x.GetHotelAsync(hotelId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(successResult);

        // Act
        var result = await _controller.GetAsync(hotelId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(expectedHotel, okResult.Value);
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
        var result = await _controller.GetAsync(hotelId, CancellationToken.None);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.NotNull(notFoundResult.Value);
    }
}
