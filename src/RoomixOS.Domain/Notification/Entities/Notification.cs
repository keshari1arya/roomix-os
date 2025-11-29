using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.Notifications.Entities;

public class Notification : BaseTenantEntity
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public bool IsRead { get; set; } = false;
    public Guid? RecipientUserId { get; set; }
    public string? RecipientRole { get; set; }
    public Guid? HotelId { get; set; }
    public string? MetadataJson { get; set; }
}
