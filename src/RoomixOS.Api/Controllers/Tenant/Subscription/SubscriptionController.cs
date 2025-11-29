using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Tenant.Subscription.Extensions;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Application.Tenant.Subscription.Request;
using RoomixOS.Application.Tenant.Subscription.Response;
using RoomixOS.Domain.Tenant.Subscription.Enums;
using RoomixOS.Api.Extensions;
using System.Net;

namespace RoomixOS.Api.Controllers.Tenant.Subscription;

/// <summary>
/// Subscription management controller for feature-based access control
/// Provides endpoints for checking subscription status and feature access
/// </summary>
[ApiController]
[Route("api/Tenant/[controller]")]
[Authorize]
[Tags("Subscription")]
public sealed class SubscriptionController : ControllerBase
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ILogger<SubscriptionController> _logger;

    public SubscriptionController(
        ISubscriptionService subscriptionService,
        ICurrentUserContext currentUserContext,
        ILogger<SubscriptionController> logger)
    {
        _subscriptionService = subscriptionService;
        _currentUserContext = currentUserContext;
        _logger = logger;
    }

    /// <summary>
    /// Get current tenant's subscription information
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Current subscription details</returns>
    [HttpGet("current")]
    [ProducesResponseType(typeof(TenantSubscriptionResponse), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<TenantSubscriptionResponse>> GetCurrentSubscription(CancellationToken cancellationToken = default)
    {
        var subscription = await _subscriptionService.GetTenantSubscriptionAsync(_currentUserContext.TenantId, cancellationToken);
        return subscription.ToActionResult();
    }

    /// <summary>
    /// Check if tenant has access to specific features
    /// </summary>
    /// <param name="features">List of features to check</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Feature availability status</returns>
    [HttpPost("features/check")]
    [ProducesResponseType(typeof(List<FeatureCheckResponse>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<List<FeatureCheckResponse>>> CheckFeatures(
        [FromBody] List<FeatureType> features,
        CancellationToken cancellationToken = default)
    {
        if (features == null || features.Count == 0)
        {
            return BadRequest("Features list cannot be empty");
        }

        var tenantId = _currentUserContext.TenantId;
        _logger.LogInformation("Checking {FeatureCount} features for tenant: {TenantId}", features.Count, tenantId);

        var results = new List<FeatureCheckResponse>();

        foreach (var feature in features)
        {
            var hasFeatureResult = await _subscriptionService.HasFeatureAsync(tenantId, feature, cancellationToken);
            if (hasFeatureResult.IsSuccess)
            {
                results.Add(feature.ToFeatureCheckResponse(hasFeatureResult.Value));
            }
            else
            {
                // If we can't check a feature, assume it's not available
                results.Add(feature.ToFeatureCheckResponse(false));
            }
        }

        _logger.LogInformation("Feature check completed for tenant: {TenantId}", tenantId);
        return Ok(results);
    }

    /// <summary>
    /// Get all available features for current tenant
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of enabled features</returns>
    [HttpGet("features")]
    [ProducesResponseType(typeof(IEnumerable<FeatureCheckResponse>), 200)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<IEnumerable<FeatureCheckResponse>>> GetTenantFeatures(CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        var features = await _subscriptionService.GetTenantFeaturesAsync(tenantId, cancellationToken);
        return features.ToActionResult();
    }


    /// <summary>
    /// Get subscription status for current tenant
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Whether subscription is active</returns>
    [HttpGet("status")]
    [ProducesResponseType(typeof(bool), 200)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<bool>> GetSubscriptionStatus(CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        _logger.LogInformation("Checking subscription status for tenant: {TenantId}", tenantId);

        var result = await _subscriptionService.IsSubscriptionActiveAsync(tenantId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Purchase a subscription for a user (before tenant creation)
    /// </summary>
    /// <param name="request">Subscription purchase details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Subscription purchase response</returns>
    /// <response code="201">Subscription purchased successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("purchase")]
    [Authorize] // User must be logged in to purchase subscription
    [ProducesResponseType(typeof(SubscriptionPurchaseResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<SubscriptionPurchaseResponse>> PurchaseSubscriptionAsync(
        [FromBody] PurchaseSubscriptionRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Received subscription purchase request from user, Package: {PackageTier}", request.PackageTier);

        // For users without tenants, we'll create a temporary subscription record
        // This will be linked to the tenant when they create one
        var result = await _subscriptionService.PurchaseSubscriptionForUserAsync(request, cancellationToken);

        if (result.IsSuccess)
        {
            _logger.LogInformation("Subscription purchased successfully for user");
            return Created($"/api/Tenant/Subscription/{result.Value!.Subscription.Id}", result.Value);
        }

        return result.ToActionResult();
    }

    /// <summary>
    /// Get all available subscription packages
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of available subscription packages</returns>
    [HttpGet("packages")]
    [ProducesResponseType(typeof(IEnumerable<PackageResponse>), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<ActionResult<IEnumerable<PackageResponse>>> GetSubscriptionPackages(CancellationToken cancellationToken = default)
    {
        var result = await _subscriptionService.GetSubscriptionsDetailsAsync(cancellationToken);
        return result.ToActionResult();
    }
}
