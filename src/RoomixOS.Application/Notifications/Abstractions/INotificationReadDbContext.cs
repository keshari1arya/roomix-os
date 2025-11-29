using Microsoft.EntityFrameworkCore;
using RoomixOS.Domain.Notifications.Entities;
using RoomixOS.Application.Common.Abstractions;

namespace RoomixOS.Application.Notifications.Abstractions;

/// <summary>
/// Notification module specific read-only database context interface
/// Provides IQueryable access to Notification entities for read operations
/// </summary>
public interface INotificationReadDbContext : IBaseReadDbContext
{
    // Notification entities
    IQueryable<Notification> Notifications { get; }
    IQueryable<NotificationTemplate> NotificationTemplates { get; }
}
