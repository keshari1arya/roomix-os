using RoomixOS.Domain.Common;
using RoomixOS.Domain.Notifications.Enums;

namespace RoomixOS.Domain.Notifications.Entities;

public class NotificationTemplate : BaseAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public NotificationTemplateType Type { get; set; } = NotificationTemplateType.Email;
}
