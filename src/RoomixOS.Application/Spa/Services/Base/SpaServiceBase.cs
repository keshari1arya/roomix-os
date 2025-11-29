using RoomixOS.Application.Spa.Abstractions;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Domain.Tenant.Subscription.Enums;
using RoomixOS.Application.Abstractions;

namespace RoomixOS.Application.Spa.Services.Base;

/// <summary>
/// Base service class providing common functionality for all Spa services
/// </summary>
public abstract class SpaServiceBase
{
    protected readonly ISpaReadDbContext SpaReadDbContext;
    protected readonly ISpaWriteDbContext SpaWriteDbContext;
    protected readonly ISubscriptionService SubscriptionService;
    protected readonly ICurrentUserContext CurrentUserContext;

    protected SpaServiceBase(
        ISpaReadDbContext read,
        ISpaWriteDbContext write,
        ISubscriptionService subscriptionService,
        ICurrentUserContext currentUserContext)
    {
        SpaReadDbContext = read ?? throw new ArgumentNullException(nameof(read));
        SpaWriteDbContext = write ?? throw new ArgumentNullException(nameof(write));
        SubscriptionService = subscriptionService ?? throw new ArgumentNullException(nameof(subscriptionService));
        CurrentUserContext = currentUserContext ?? throw new ArgumentNullException(nameof(currentUserContext));
    }

    /// <summary>
    /// Ensures the Spa Services feature is enabled for the current tenant
    /// </summary>
    protected async Task EnsureFeatureAsync(CancellationToken ct)
    {
        var has = await SubscriptionService.HasFeatureAsync(CurrentUserContext.TenantId, FeatureType.SpaServices, ct);
        if (!has.IsSuccess || !has.Value)
            throw new UnauthorizedAccessException("Spa services not available in your plan");
    }
}

