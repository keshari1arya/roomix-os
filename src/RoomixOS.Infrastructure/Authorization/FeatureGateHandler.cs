using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Infrastructure.Authorization;

/// <summary>
/// Authorization policy handler for feature gate requirements
/// </summary>
public sealed class FeatureGateHandler : AuthorizationHandler<FeatureGateRequirement>
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ILogger<FeatureGateHandler> _logger;

    public FeatureGateHandler(
        ISubscriptionService subscriptionService,
        ICurrentUserContext currentUserContext,
        ILogger<FeatureGateHandler> logger)
    {
        _subscriptionService = subscriptionService;
        _currentUserContext = currentUserContext;
        _logger = logger;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        FeatureGateRequirement requirement)
    {
        var tenantId = _currentUserContext.TenantId;
        
        if (tenantId == Guid.Empty)
        {
            _logger.LogWarning("Feature gate check failed: No tenant context available");
            context.Fail();
            return;
        }

        try
        {
            var hasFeature = await _subscriptionService.HasFeatureAsync(tenantId, requirement.RequiredFeature);
            
            if (hasFeature.IsSuccess && hasFeature.Value)
            {
                _logger.LogDebug("Feature gate passed: Tenant {TenantId} has access to {Feature}", 
                    tenantId, requirement.RequiredFeature);
                context.Succeed(requirement);
            }
            else
            {
                _logger.LogInformation("Feature gate failed: Tenant {TenantId} does not have access to {Feature}", 
                    tenantId, requirement.RequiredFeature);
                context.Fail();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking feature gate for tenant {TenantId} and feature {Feature}", 
                tenantId, requirement.RequiredFeature);
            context.Fail();
        }
    }
}

/// <summary>
/// Feature gate requirement for authorization policies
/// </summary>
public sealed record FeatureGateRequirement(FeatureType RequiredFeature) : IAuthorizationRequirement;

/// <summary>
/// Extensions for adding feature gate policies
/// </summary>
public static class FeatureGateExtensions
{
    /// <summary>
    /// Adds a feature gate policy requirement
    /// </summary>
    /// <param name="options">Authorization options</param>
    /// <param name="policyName">Name of the policy</param>
    /// <param name="requiredFeature">Required feature type</param>
    public static void AddFeatureGatePolicy(this AuthorizationOptions options, string policyName, FeatureType requiredFeature)
    {
        options.AddPolicy(policyName, policy => policy.Requirements.Add(new FeatureGateRequirement(requiredFeature)));
    }
}
