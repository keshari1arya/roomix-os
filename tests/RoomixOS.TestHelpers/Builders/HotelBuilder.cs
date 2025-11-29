using RoomixOS.Domain.Hotels.Entities;
using RoomixOS.Domain.Hotels.Enums;

namespace RoomixOS.Tests.Helpers.Builders;

/// <summary>
/// Builder for creating Hotel test instances
/// </summary>
public class HotelBuilder
{
    private readonly Hotel _hotel;

    public HotelBuilder()
    {
        _hotel = new Hotel
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            Name = "Test Hotel",
            Code = "TEST",
            Description = "Test hotel description",
            Type = HotelType.Hotel,
            Status = HotelStatus.Active,
            StarRating = 4,
            IsActive = true,
            AddressLine1 = "123 Test Street",
            AddressLine2 = null,
            City = "Test City",
            State = "Test State",
            PostalCode = "12345",
            Country = "Test Country",
            Phone = "+1234567890",
            Phone2 = null,
            Email = "test@hotel.com",
            Website = "https://testhotel.com",
            CheckInTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(15)),
            CheckOutTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(11)),
            TimeZone = "UTC",
            Currency = "USD",
            Services = ServiceDepartments.None,
            ManagerName = "Test Manager",
            ManagerEmail = "manager@testhotel.com",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedBy = Guid.NewGuid(),
            DeletedAt = null,
            DeletedBy = null
        };
    }

    public HotelBuilder WithId(Guid id)
    {
        _hotel.Id = id;
        return this;
    }

    public HotelBuilder WithTenantId(Guid tenantId)
    {
        _hotel.TenantId = tenantId;
        return this;
    }

    public HotelBuilder WithName(string name)
    {
        _hotel.Name = name;
        return this;
    }

    public HotelBuilder WithCode(string code)
    {
        _hotel.Code = code;
        return this;
    }

    public HotelBuilder WithDescription(string description)
    {
        _hotel.Description = description;
        return this;
    }

    public HotelBuilder WithAddressLine1(string addressLine1)
    {
        _hotel.AddressLine1 = addressLine1;
        return this;
    }

    public HotelBuilder WithAddressLine2(string? addressLine2)
    {
        _hotel.AddressLine2 = addressLine2;
        return this;
    }

    public HotelBuilder WithCity(string city)
    {
        _hotel.City = city;
        return this;
    }

    public HotelBuilder WithState(string state)
    {
        _hotel.State = state;
        return this;
    }

    public HotelBuilder WithPostalCode(string postalCode)
    {
        _hotel.PostalCode = postalCode;
        return this;
    }

    public HotelBuilder WithCountry(string country)
    {
        _hotel.Country = country;
        return this;
    }

    public HotelBuilder WithPhone(string phone)
    {
        _hotel.Phone = phone;
        return this;
    }

    public HotelBuilder WithEmail(string email)
    {
        _hotel.Email = email;
        return this;
    }

    public HotelBuilder WithWebsite(string website)
    {
        _hotel.Website = website;
        return this;
    }

    public HotelBuilder WithCheckInTime(TimeOnly checkInTime)
    {
        _hotel.CheckInTime = checkInTime;
        return this;
    }

    public HotelBuilder WithCheckOutTime(TimeOnly checkOutTime)
    {
        _hotel.CheckOutTime = checkOutTime;
        return this;
    }

    public HotelBuilder WithTimeZone(string timeZone)
    {
        _hotel.TimeZone = timeZone;
        return this;
    }

    public HotelBuilder WithCurrency(string currency)
    {
        _hotel.Currency = currency;
        return this;
    }

    public HotelBuilder WithStarRating(int starRating)
    {
        _hotel.StarRating = starRating;
        return this;
    }

    public HotelBuilder WithIsActive(bool isActive)
    {
        _hotel.IsActive = isActive;
        return this;
    }

    public HotelBuilder WithServices(ServiceDepartments services)
    {
        _hotel.Services = services;
        return this;
    }

    public HotelBuilder WithCreatedBy(Guid createdBy)
    {
        _hotel.CreatedBy = createdBy;
        return this;
    }

    public HotelBuilder WithUpdatedBy(Guid updatedBy)
    {
        _hotel.UpdatedBy = updatedBy;
        return this;
    }

    public HotelBuilder WithDeletedAt(DateTime? deletedAt)
    {
        _hotel.DeletedAt = deletedAt;
        return this;
    }

    public HotelBuilder WithDeletedBy(Guid? deletedBy)
    {
        _hotel.DeletedBy = deletedBy;
        return this;
    }

    public Hotel Build()
    {
        return _hotel;
    }
}
