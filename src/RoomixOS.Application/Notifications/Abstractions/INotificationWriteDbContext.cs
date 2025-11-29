using Microsoft.EntityFrameworkCore;
using RoomixOS.Domain.Notifications.Entities;
using RoomixOS.Application.Common.Abstractions;

namespace RoomixOS.Application.Notifications.Abstractions;

/// <summary>
/// Notification module specific write database context interface
/// Provides DbSet access to Notification entities for write operations
/// </summary>
public interface INotificationWriteDbContext : IBaseWriteDbContext
{
    // Notification entities
    DbSet<Notification> Notifications { get; }
    DbSet<NotificationTemplate> NotificationTemplates { get; }
}
