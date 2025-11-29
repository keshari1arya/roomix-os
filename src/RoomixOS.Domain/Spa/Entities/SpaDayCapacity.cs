using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.Spa.Entities;

public sealed class SpaDayCapacity : BaseTenantEntity
{
    public Guid HotelId { get; set; }
    public DateOnly Date { get; set; }
    public int MaxTherapists { get; set; }
    public bool IsClosed { get; set; }
}


