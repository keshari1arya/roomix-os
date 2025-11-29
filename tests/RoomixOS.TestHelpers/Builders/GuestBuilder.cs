using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Tests.Helpers.Builders;

/// <summary>
/// Builder for creating Guest test instances
/// </summary>
public class GuestBuilder
{
    private readonly Guest _guest;

    public GuestBuilder()
    {
        _guest = new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            HotelId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            RoomNumber = "101",
            FirstName = "Test",
            LastName = "Guest",
            Email = "test@guest.com",
            PhoneNumber = "+1234567890",
            PreferredLanguage = "en",
            CheckInDate = DateTime.UtcNow,
            CheckOutDate = DateTime.UtcNow.AddDays(1),
            IsCheckedIn = true,
            CheckinPin = "1234",
            Status = GuestStatus.CheckedIn,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = Guid.NewGuid(),
            DeletedAt = null,
            DeletedBy = null
        };
    }

    public GuestBuilder WithId(Guid id)
    {
        _guest.Id = id;
        return this;
    }

    public GuestBuilder WithTenantId(Guid tenantId)
    {
        _guest.TenantId = tenantId;
        return this;
    }

    public GuestBuilder WithHotelId(Guid hotelId)
    {
        _guest.HotelId = hotelId;
        return this;
    }

    public GuestBuilder WithRoomId(Guid roomId)
    {
        _guest.RoomId = roomId;
        return this;
    }

    public GuestBuilder WithRoomNumber(string roomNumber)
    {
        _guest.RoomNumber = roomNumber;
        return this;
    }

    public GuestBuilder WithFirstName(string firstName)
    {
        _guest.FirstName = firstName;
        return this;
    }

    public GuestBuilder WithLastName(string lastName)
    {
        _guest.LastName = lastName;
        return this;
    }

    public GuestBuilder WithEmail(string email)
    {
        _guest.Email = email;
        return this;
    }

    public GuestBuilder WithPhoneNumber(string phoneNumber)
    {
        _guest.PhoneNumber = phoneNumber;
        return this;
    }

    public GuestBuilder WithPreferredLanguage(string preferredLanguage)
    {
        _guest.PreferredLanguage = preferredLanguage;
        return this;
    }

    public GuestBuilder WithCheckInDate(DateTime checkInDate)
    {
        _guest.CheckInDate = checkInDate;
        return this;
    }

    public GuestBuilder WithCheckOutDate(DateTime checkOutDate)
    {
        _guest.CheckOutDate = checkOutDate;
        return this;
    }

    public GuestBuilder WithIsCheckedIn(bool isCheckedIn)
    {
        _guest.IsCheckedIn = isCheckedIn;
        return this;
    }

    public GuestBuilder WithCheckinPin(string checkinPin)
    {
        _guest.CheckinPin = checkinPin;
        return this;
    }

    public GuestBuilder WithStatus(GuestStatus status)
    {
        _guest.Status = status;
        return this;
    }

    public GuestBuilder WithCreatedBy(Guid createdBy)
    {
        _guest.CreatedBy = createdBy;
        return this;
    }

    public GuestBuilder WithUpdatedBy(Guid updatedBy)
    {
        _guest.UpdatedBy = updatedBy;
        return this;
    }

    public GuestBuilder WithDeletedAt(DateTime? deletedAt)
    {
        _guest.DeletedAt = deletedAt;
        return this;
    }

    public GuestBuilder WithDeletedBy(Guid? deletedBy)
    {
        _guest.DeletedBy = deletedBy;
        return this;
    }

    public Guest Build()
    {
        return _guest;
    }
}
