using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Tests.Helpers.Builders;

/// <summary>
/// Builder for creating GuestLoginSession test instances
/// </summary>
public class GuestLoginSessionBuilder
{
    private readonly GuestLoginSession _session;

    public GuestLoginSessionBuilder()
    {
        _session = new GuestLoginSession
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            GuestId = Guid.NewGuid(),
            HotelId = Guid.NewGuid(),
            Status = SessionStatus.Active,
            IsTerminated = false,
            ExpiresAt = DateTime.UtcNow.AddHours(1),
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = Guid.NewGuid(),
            DeletedAt = null,
            DeletedBy = null
        };
    }

    public GuestLoginSessionBuilder WithId(Guid id)
    {
        _session.Id = id;
        return this;
    }

    public GuestLoginSessionBuilder WithTenantId(Guid tenantId)
    {
        _session.TenantId = tenantId;
        return this;
    }

    public GuestLoginSessionBuilder WithGuestId(Guid guestId)
    {
        _session.GuestId = guestId;
        return this;
    }

    public GuestLoginSessionBuilder WithHotelId(Guid hotelId)
    {
        _session.HotelId = hotelId;
        return this;
    }

    public GuestLoginSessionBuilder WithStatus(SessionStatus status)
    {
        _session.Status = status;
        return this;
    }

    public GuestLoginSessionBuilder WithIsTerminated(bool isTerminated)
    {
        _session.IsTerminated = isTerminated;
        return this;
    }

    public GuestLoginSessionBuilder WithExpiresAt(DateTime expiresAt)
    {
        _session.ExpiresAt = expiresAt;
        return this;
    }

    public GuestLoginSessionBuilder WithCreatedBy(Guid createdBy)
    {
        _session.CreatedBy = createdBy;
        return this;
    }

    public GuestLoginSessionBuilder WithUpdatedBy(Guid updatedBy)
    {
        _session.UpdatedBy = updatedBy;
        return this;
    }

    public GuestLoginSessionBuilder WithDeletedAt(DateTime? deletedAt)
    {
        _session.DeletedAt = deletedAt;
        return this;
    }

    public GuestLoginSessionBuilder WithDeletedBy(Guid? deletedBy)
    {
        _session.DeletedBy = deletedBy;
        return this;
    }

    public GuestLoginSession Build()
    {
        return _session;
    }
}
