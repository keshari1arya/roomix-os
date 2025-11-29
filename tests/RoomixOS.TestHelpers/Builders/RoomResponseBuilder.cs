using RoomixOS.Application.Hotels.Response;
using RoomixOS.Domain.Hotels.Enums;

namespace RoomixOS.TestHelpers.Builders;

/// <summary>
/// Test data builder for creating RoomResponse objects with valid defaults
/// </summary>
public class RoomResponseBuilder
{
    private Guid _id = Guid.NewGuid();
    private Guid _hotelId = Guid.NewGuid();
    private string _roomNumber = "101";
    private int _floor = 1;
    private RoomType _type = RoomType.Standard;
    private RoomStatus _status = RoomStatus.Available;
    private decimal _baseRate = 100.00m;
    private int _maxOccupancy = 2;
    private int _size = 25; // Room size in square feet/meters
    private string _description = "Standard room with basic amenities";
    private List<RoomAmenity> _amenities = new() { RoomAmenity.WiFi, RoomAmenity.AirConditioning };
    private bool _isSmokingAllowed = false;
    private bool _hasBalcony = false;
    private bool _hasView = false;
    private string? _specialInstructions = null;
    private DateTime _createdAt = DateTime.UtcNow.AddDays(-30);
    private DateTime _updatedAt = DateTime.UtcNow.AddDays(-1);
    private bool _isActive = true;
    private string _hotelName = "Test Hotel";
    private string _hotelCode = "TH001";

    public RoomResponseBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    public RoomResponseBuilder WithHotelId(Guid hotelId)
    {
        _hotelId = hotelId;
        return this;
    }

    public RoomResponseBuilder WithRoomNumber(string roomNumber)
    {
        _roomNumber = roomNumber;
        return this;
    }

    public RoomResponseBuilder WithFloor(int floor)
    {
        _floor = floor;
        return this;
    }

    public RoomResponseBuilder WithType(RoomType type)
    {
        _type = type;
        return this;
    }

    public RoomResponseBuilder WithStatus(RoomStatus status)
    {
        _status = status;
        return this;
    }

    public RoomResponseBuilder WithBaseRate(decimal baseRate)
    {
        _baseRate = baseRate;
        return this;
    }

    public RoomResponseBuilder WithMaxOccupancy(int maxOccupancy)
    {
        _maxOccupancy = maxOccupancy;
        return this;
    }

    public RoomResponseBuilder WithSize(int size)
    {
        _size = size;
        return this;
    }

    public RoomResponseBuilder WithDescription(string description)
    {
        _description = description;
        return this;
    }

    public RoomResponseBuilder WithAmenities(List<RoomAmenity> amenities)
    {
        _amenities = amenities;
        return this;
    }

    public RoomResponseBuilder WithIsSmokingAllowed(bool isSmokingAllowed)
    {
        _isSmokingAllowed = isSmokingAllowed;
        return this;
    }

    public RoomResponseBuilder WithHasBalcony(bool hasBalcony)
    {
        _hasBalcony = hasBalcony;
        return this;
    }

    public RoomResponseBuilder WithHasView(bool hasView)
    {
        _hasView = hasView;
        return this;
    }

    public RoomResponseBuilder WithSpecialInstructions(string? specialInstructions)
    {
        _specialInstructions = specialInstructions;
        return this;
    }

    public RoomResponseBuilder WithIsActive(bool isActive)
    {
        _isActive = isActive;
        return this;
    }

    public RoomResponseBuilder WithHotelName(string hotelName)
    {
        _hotelName = hotelName;
        return this;
    }

    public RoomResponseBuilder WithHotelCode(string hotelCode)
    {
        _hotelCode = hotelCode;
        return this;
    }

    public RoomResponseBuilder Available()
    {
        _status = RoomStatus.Available;
        return this;
    }

    public RoomResponseBuilder Occupied()
    {
        _status = RoomStatus.Occupied;
        return this;
    }

    public RoomResponseBuilder OutOfOrder()
    {
        _status = RoomStatus.OutOfOrder;
        return this;
    }

    /// <summary>
    /// Creates a default RoomResponseBuilder instance
    /// </summary>
    public static RoomResponseBuilder Default() =>
        new RoomResponseBuilder();

    public RoomResponse Build()
    {
        return new RoomResponse
        {
            Id = _id,
            HotelId = _hotelId,
            RoomNumber = _roomNumber,
            Floor = _floor,
            Type = _type,
            Status = _status,
            BaseRate = _baseRate,
            MaxOccupancy = _maxOccupancy,
            Size = _size,
            Description = _description,
            Amenities = _amenities,
            IsSmokingAllowed = _isSmokingAllowed,
            HasBalcony = _hasBalcony,
            HasView = _hasView,
            SpecialInstructions = _specialInstructions,
            CreatedAt = _createdAt,
            UpdatedAt = _updatedAt,
            IsActive = _isActive,
            HotelName = _hotelName,
            HotelCode = _hotelCode
        };
    }

    /// <summary>
    /// Creates a standard available room
    /// </summary>
    public static RoomResponse AvailableRoom() =>
        new RoomResponseBuilder()
            .WithRoomNumber("101")
            .WithStatus(RoomStatus.Available)
            .Build();

    /// <summary>
    /// Creates an occupied room
    /// </summary>
    public static RoomResponse OccupiedRoom() =>
        new RoomResponseBuilder()
            .WithRoomNumber("102")
            .WithStatus(RoomStatus.Occupied)
            .Build();

    /// <summary>
    /// Creates a room that's out of order
    /// </summary>
    public static RoomResponse OutOfOrderRoom() =>
        new RoomResponseBuilder()
            .WithRoomNumber("103")
            .WithStatus(RoomStatus.OutOfOrder)
            .WithSpecialInstructions("AC unit needs repair")
            .Build();

    /// <summary>
    /// Creates a list of default rooms
    /// </summary>
    public static List<RoomResponse> DefaultRooms() =>
        new List<RoomResponse>
        {
            AvailableRoom(),
            OccupiedRoom()
        };
}