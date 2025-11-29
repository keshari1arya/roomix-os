using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.Spa.Entities;

public class SpaSettings : BaseTenantEntity
{
    public Guid HotelId { get; set; }
    public int DefaultMaxTherapists { get; set; } = 4;
    public int BookingLeadTimeHours { get; set; } = 2;
    public int CancellationWindowHours { get; set; } = 24;
}



