using RoomixOS.Application.Hotels.Response;
using RoomixOS.Domain.Hotels.Enums;

namespace RoomixOS.TestHelpers.Builders;

/// <summary>
/// Test data builder for creating HotelResponse objects with valid defaults
/// </summary>
public class HotelResponseBuilder
{
    private Guid _id = Guid.NewGuid();
    private Guid _tenantId = Guid.NewGuid();
    private string _name = "Test Hotel";
    private string? _description = "A luxurious test hotel";
    private string _code = "TEST001";
    private HotelType _type = HotelType.Hotel;
    private string _typeName = "Hotel";
    private int _starRating = 4;
    private HotelStatus _status = HotelStatus.Active;
    private string _statusName = "Active";
    private bool _isActive = true;
    private string _fullAddress = "123 Test Street, Test City, TS 12345, Test Country";
    private string _addressLine1 = "123 Test Street";
    private string? _addressLine2 = null;
    private string _city = "Test City";
    private string _state = "TS";
    private string _country = "Test Country";
    private string _postalCode = "12345";
    private decimal? _latitude = 40.7128m;
    private decimal? _longitude = -74.0060m;
    private string _phone = "+1-555-0123";
    private string? _phone2 = null;
    private string _email = "info@testhotel.com";
    private string? _website = "https://www.testhotel.com";
    private TimeOnly _checkInTime = new(15, 0); // 3:00 PM
    private string _checkInTimeFormatted = "15:00";
    private TimeOnly _checkOutTime = new(11, 0); // 11:00 AM
    private string _checkOutTimeFormatted = "11:00";
    private string _currency = "USD";
    private string _timeZone = "America/New_York";
    private ServiceDepartments _services = ServiceDepartments.Restaurant | ServiceDepartments.Spa | ServiceDepartments.Transport;
    private List<string> _servicesList = ["Restaurant", "Spa", "Transport"];
    private string? _managerName = "John Manager";
    private string? _managerEmail = "manager@testhotel.com";
    private string? _managerPhone = "+1-555-0199";
    private int _totalRooms = 100;
    private int _availableRooms = 75;
    private int _occupiedRooms = 25;
    private decimal _occupancyRate = 25.0m;
    private DateTime _createdAt = DateTime.UtcNow.AddDays(-30);
    private DateTime? _updatedAt = DateTime.UtcNow.AddDays(-1);
    private DateTime? _activatedAt = DateTime.UtcNow.AddDays(-25);
    private Guid? _createdBy = Guid.NewGuid();
    private Guid? _updatedBy = Guid.NewGuid();

    public HotelResponseBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    public HotelResponseBuilder WithTenantId(Guid tenantId)
    {
        _tenantId = tenantId;
        return this;
    }

    public HotelResponseBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public HotelResponseBuilder WithDescription(string? description)
    {
        _description = description;
        return this;
    }

    public HotelResponseBuilder WithCode(string code)
    {
        _code = code;
        return this;
    }

    public HotelResponseBuilder WithType(HotelType type)
    {
        _type = type;
        _typeName = type.ToString();
        return this;
    }

    public HotelResponseBuilder WithStarRating(int starRating)
    {
        _starRating = starRating;
        return this;
    }

    public HotelResponseBuilder WithStatus(HotelStatus status)
    {
        _status = status;
        _statusName = status.ToString();
        return this;
    }

    public HotelResponseBuilder WithIsActive(bool isActive)
    {
        _isActive = isActive;
        return this;
    }

    public HotelResponseBuilder WithAddress(string addressLine1, string city, string state, string country, string postalCode)
    {
        _addressLine1 = addressLine1;
        _city = city;
        _state = state;
        _country = country;
        _postalCode = postalCode;
        _fullAddress = $"{addressLine1}, {city}, {state} {postalCode}, {country}";
        return this;
    }

    public HotelResponseBuilder WithPhone(string phone)
    {
        _phone = phone;
        return this;
    }

    public HotelResponseBuilder WithEmail(string email)
    {
        _email = email;
        return this;
    }

    public HotelResponseBuilder WithCurrency(string currency)
    {
        _currency = currency;
        return this;
    }

    public HotelResponseBuilder WithServices(ServiceDepartments services)
    {
        _services = services;
        _servicesList = GetServicesList(services);
        return this;
    }

    public HotelResponseBuilder WithRoomStats(int totalRooms, int availableRooms, int occupiedRooms)
    {
        _totalRooms = totalRooms;
        _availableRooms = availableRooms;
        _occupiedRooms = occupiedRooms;
        _occupancyRate = totalRooms > 0 ? (decimal)occupiedRooms / totalRooms * 100 : 0;
        return this;
    }

    public HotelResponse Build()
    {
        return new HotelResponse
        {
            Id = _id,
            TenantId = _tenantId,
            Name = _name,
            Description = _description,
            Code = _code,
            Type = _type,
            TypeName = _typeName,
            StarRating = _starRating,
            Status = _status,
            StatusName = _statusName,
            IsActive = _isActive,
            FullAddress = _fullAddress,
            AddressLine1 = _addressLine1,
            AddressLine2 = _addressLine2,
            City = _city,
            State = _state,
            Country = _country,
            PostalCode = _postalCode,
            Latitude = _latitude,
            Longitude = _longitude,
            Phone = _phone,
            Phone2 = _phone2,
            Email = _email,
            Website = _website,
            CheckInTime = _checkInTime,
            CheckInTimeFormatted = _checkInTimeFormatted,
            CheckOutTime = _checkOutTime,
            CheckOutTimeFormatted = _checkOutTimeFormatted,
            Currency = _currency,
            TimeZone = _timeZone,
            Services = _services,
            ServicesList = _servicesList,
            ManagerName = _managerName,
            ManagerEmail = _managerEmail,
            ManagerPhone = _managerPhone,
            TotalRooms = _totalRooms,
            AvailableRooms = _availableRooms,
            OccupiedRooms = _occupiedRooms,
            OccupancyRate = _occupancyRate,
            CreatedAt = _createdAt,
            UpdatedAt = _updatedAt,
            ActivatedAt = _activatedAt,
            CreatedBy = _createdBy,
            UpdatedBy = _updatedBy
        };
    }

    private static List<string> GetServicesList(ServiceDepartments services)
    {
        var servicesList = new List<string>();

        if (services.HasFlag(ServiceDepartments.Restaurant))
            servicesList.Add("Restaurant");
        if (services.HasFlag(ServiceDepartments.Spa))
            servicesList.Add("Spa");
        if (services.HasFlag(ServiceDepartments.Transport))
            servicesList.Add("Transport");
        if (services.HasFlag(ServiceDepartments.Housekeeping))
            servicesList.Add("Housekeeping");
        if (services.HasFlag(ServiceDepartments.Maintenance))
            servicesList.Add("Maintenance");
        if (services.HasFlag(ServiceDepartments.Laundry))
            servicesList.Add("Laundry");
        if (services.HasFlag(ServiceDepartments.Minibar))
            servicesList.Add("Minibar");

        return servicesList;
    }

    /// <summary>
    /// Creates a luxury hotel with full services
    /// </summary>
    public static HotelResponse LuxuryHotel() =>
        new HotelResponseBuilder()
            .WithName("Grand Luxury Hotel")
            .WithDescription("A 5-star luxury hotel with world-class amenities")
            .WithStarRating(5)
            .WithServices(ServiceDepartments.Restaurant | ServiceDepartments.Spa | ServiceDepartments.Transport | ServiceDepartments.Laundry)
            .WithRoomStats(200, 150, 50)
            .Build();

    /// <summary>
    /// Creates a budget hotel with basic services
    /// </summary>
    public static HotelResponse BudgetHotel() =>
        new HotelResponseBuilder()
            .WithName("Budget Inn")
            .WithDescription("Affordable accommodation with basic amenities")
            .WithStarRating(2)
            .WithServices(ServiceDepartments.Housekeeping)
            .WithRoomStats(50, 40, 10)
            .Build();

    /// <summary>
    /// Creates a list of default hotels
    /// </summary>
    public static List<HotelResponse> DefaultHotels() =>
        new List<HotelResponse>
        {
            LuxuryHotel(),
            BudgetHotel()
        };
}
