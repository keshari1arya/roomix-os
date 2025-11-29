using RoomixOS.Domain.Tenant.Subscription.Enums;
using RoomixOS.Application.Tenant.Subscription.Models;
using RoomixOS.Application.Common;
using RoomixOS.Application.Tenant.Subscription.Response;
using RoomixOS.Application.Tenant.Subscription.Request;

namespace RoomixOS.Application.Tenant.Subscription.Interfaces;

/// <summary>
/// Public interface for subscription module - feature-based access control
/// This interface enables other modules to check feature access without direct dependencies
/// </summary>
public interface ISubscriptionService
{
    /// <summary>
    /// Check if a tenant has access to a specific feature
    /// Also validates that subscription is active and not expired
    /// </summary>
    /// <param name="tenantId">Tenant ID</param>
    /// <param name="feature">Feature to check</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if tenant has active subscription and access to the feature</returns>
    Task<Result<bool>> HasFeatureAsync(Guid tenantId, FeatureType feature, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get tenant's current subscription information
    /// </summary>
    /// <param name="tenantId">Tenant ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Current subscription information or null if no subscription</returns>
    Task<Result<TenantSubscriptionResponse>> GetTenantSubscriptionAsync(Guid tenantId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get all features available for a tenant based on their subscription plan
    /// Only returns features if subscription is active
    /// </summary>
    /// <param name="tenantId">Tenant ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of available features (empty if subscription expired)</returns>
    Task<Result<IEnumerable<FeatureCheckResponse>>> GetTenantFeaturesAsync(Guid tenantId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Check if tenant subscription is active and not expired
    /// </summary>
    /// <param name="tenantId">Tenant ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if subscription is active and not expired</returns>
    Task<Result<bool>> IsSubscriptionActiveAsync(Guid tenantId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get subscription status with reason if inactive
    /// </summary>
    /// <param name="tenantId">Tenant ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Detailed subscription status</returns>
    Task<Result<SubscriptionStatus>> GetSubscriptionStatusAsync(Guid tenantId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Purchase a subscription for a user (before tenant creation)
    /// </summary>
    /// <param name="request">Subscription purchase details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Subscription purchase result</returns>
    Task<Result<SubscriptionPurchaseResponse>> PurchaseSubscriptionForUserAsync(PurchaseSubscriptionRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all available subscription packages
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of available subscription packages</returns>
    Task<Result<IEnumerable<PackageResponse>>> GetSubscriptionsDetailsAsync(CancellationToken cancellationToken = default);
}

