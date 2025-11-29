using RoomixOS.Application.Hotels.Request;
using RoomixOS.Domain.Hotels.Enums;

namespace RoomixOS.TestHelpers.Builders;

/// <summary>
/// Test data builder for creating CreateHotelRequest objects with valid defaults
/// </summary>
public class CreateHotelRequestBuilder
{
    private string _name = "Test Hotel";
    private string? _description = "A test hotel description";
    private string _code = "TEST001";
    private HotelType _type = HotelType.Hotel;
    private int _starRating = 4;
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
    private TimeOnly _checkOutTime = new(11, 0); // 11:00 AM
    private string _currency = "USD";
    private string _timeZone = "America/New_York";
    private ServiceDepartments _services = ServiceDepartments.Restaurant | ServiceDepartments.Spa;
    private string? _managerName = "John Manager";
    private string? _managerEmail = "manager@testhotel.com";
    private string? _managerPhone = "+1-555-0199";

    public CreateHotelRequestBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public CreateHotelRequestBuilder WithDescription(string? description)
    {
        _description = description;
        return this;
    }

    public CreateHotelRequestBuilder WithCode(string code)
    {
        _code = code;
        return this;
    }

    public CreateHotelRequestBuilder WithType(HotelType type)
    {
        _type = type;
        return this;
    }

    public CreateHotelRequestBuilder WithStarRating(int starRating)
    {
        _starRating = starRating;
        return this;
    }

    public CreateHotelRequestBuilder WithAddress(string addressLine1, string city, string state, string country, string postalCode)
    {
        _addressLine1 = addressLine1;
        _city = city;
        _state = state;
        _country = country;
        _postalCode = postalCode;
        return this;
    }

    public CreateHotelRequestBuilder WithPhone(string phone)
    {
        _phone = phone;
        return this;
    }

    public CreateHotelRequestBuilder WithEmail(string email)
    {
        _email = email;
        return this;
    }

    public CreateHotelRequestBuilder WithCurrency(string currency)
    {
        _currency = currency;
        return this;
    }

    public CreateHotelRequestBuilder WithTimeZone(string timeZone)
    {
        _timeZone = timeZone;
        return this;
    }

    public CreateHotelRequestBuilder WithServices(ServiceDepartments services)
    {
        _services = services;
        return this;
    }

    public CreateHotelRequest Build()
    {
        return new CreateHotelRequest
        {
            Name = _name,
            Description = _description,
            Code = _code,
            Type = _type,
            StarRating = _starRating,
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
            CheckOutTime = _checkOutTime,
            Currency = _currency,
            TimeZone = _timeZone,
            Services = _services,
            ManagerName = _managerName,
            ManagerEmail = _managerEmail,
            ManagerPhone = _managerPhone
        };
    }

    /// <summary>
    /// Creates a luxury hotel request
    /// </summary>
    public static CreateHotelRequest LuxuryHotelRequest() =>
        new CreateHotelRequestBuilder()
            .WithName("Luxury Grand Hotel")
            .WithDescription("A premium 5-star luxury hotel")
            .WithStarRating(5)
            .WithServices(ServiceDepartments.Restaurant | ServiceDepartments.Spa | ServiceDepartments.Transport)
            .Build();

    /// <summary>
    /// Creates a budget hotel request
    /// </summary>
    public static CreateHotelRequest BudgetHotelRequest() =>
        new CreateHotelRequestBuilder()
            .WithName("Budget Inn")
            .WithDescription("An affordable budget hotel")
            .WithStarRating(2)
            .WithServices(ServiceDepartments.Housekeeping)
            .Build();
}
