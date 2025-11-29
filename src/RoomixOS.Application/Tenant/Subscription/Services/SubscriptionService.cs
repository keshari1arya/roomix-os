using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Tenant.Abstractions;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Domain.Tenant.Subscription.Enums;
using RoomixOS.Application.Common;
using RoomixOS.Application.Tenant.Subscription.Extensions;
using RoomixOS.Application.Tenant.Subscription.Response;
using RoomixOS.Application.Tenant.Subscription.Request;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Domain.Tenant.Entities;

namespace RoomixOS.Application.Tenant.Subscription.Services;

/// <summary>
/// Subscription service implementation for feature-based access control
/// Manages tenant subscriptions and feature access validation
/// </summary>
public sealed class SubscriptionService : ISubscriptionService
{
    private readonly ITenantReadDbContext _readDbContext;
    private readonly ITenantWriteDbContext _writeDbContext;
    private readonly IAuthReadDbContext _authReadDbContext;
    private readonly IAuthWriteDbContext _authWriteDbContext;
    private readonly ICurrentUserContext _currentUserContext;

    public SubscriptionService(
        ITenantReadDbContext readDbContext,
        ITenantWriteDbContext writeDbContext,
        IAuthReadDbContext authReadDbContext,
        IAuthWriteDbContext authWriteDbContext,
        ICurrentUserContext currentUserContext)
    {
        _readDbContext = readDbContext;
        _writeDbContext = writeDbContext;
        _authReadDbContext = authReadDbContext;
        _authWriteDbContext = authWriteDbContext;
        _currentUserContext = currentUserContext;
    }

    public async Task<Result<bool>> HasFeatureAsync(Guid tenantId, FeatureType feature, CancellationToken cancellationToken = default)
    {
        // First check if subscription is active
        var isActiveResult = await IsSubscriptionActiveAsync(tenantId, cancellationToken);
        if (!isActiveResult.IsSuccess || !isActiveResult.Value)
            return Result<bool>.Success(false);

        var subscription = await GetActiveSubscriptionAsync(tenantId, cancellationToken);
        if (subscription == null) return Result<bool>.Success(false);

        // Check if the package includes this feature
        var hasFeature = await _readDbContext.PackageFeatures
            .AnyAsync(pf => pf.PackageId == subscription.PackageId &&
                           pf.FeatureType == feature &&
                           pf.IsEnabled, cancellationToken);

        return Result<bool>.Success(hasFeature);
    }

    public async Task<Result<TenantSubscriptionResponse>> GetTenantSubscriptionAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        var subscription = await _readDbContext.TenantSubscriptions
            .FirstOrDefaultAsync(ts => ts.TenantId == tenantId &&
                                     (ts.Status == SubscriptionStatus.Active || ts.Status == SubscriptionStatus.Trial),
                                cancellationToken);

        if (subscription == null) return Result<TenantSubscriptionResponse>.NotFound("No active subscription found for tenant");

        var package = await _readDbContext.SubscriptionPackages
            .FirstOrDefaultAsync(p => p.Id == subscription.PackageId, cancellationToken);

        if (package == null) return Result<TenantSubscriptionResponse>.NotFound("Package not found");

        return Result<TenantSubscriptionResponse>.Success(subscription.ToTenantSubscriptionResponse(package));
    }

    public async Task<Result<IEnumerable<FeatureCheckResponse>>> GetTenantFeaturesAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        var subscription = await GetActiveSubscriptionAsync(tenantId, cancellationToken);
        if (subscription == null)
            return Result<IEnumerable<FeatureCheckResponse>>.NotFound("No active subscription found for tenant");

        var features = await _readDbContext.PackageFeatures
            .Where(pf => pf.PackageId == subscription.PackageId && pf.IsEnabled)
            .Select(pf => pf.FeatureType)
            .ToListAsync(cancellationToken);

        return Result<IEnumerable<FeatureCheckResponse>>.Success(features.ToFeatureCheckResponseList());
    }

    public async Task<Result<bool>> IsSubscriptionActiveAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        var subscription = await GetActiveSubscriptionAsync(tenantId, cancellationToken);
        var isActive = subscription != null && IsSubscriptionCurrentlyActive(subscription);
        return Result<bool>.Success(isActive);
    }

    public async Task<Result<SubscriptionStatus>> GetSubscriptionStatusAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        var subscription = await _readDbContext.TenantSubscriptions
            .FirstOrDefaultAsync(ts => ts.TenantId == tenantId, cancellationToken);

        if (subscription == null)
            return Result<SubscriptionStatus>.Success(SubscriptionStatus.Cancelled);

        // Check if subscription has expired
        if (subscription.Status == SubscriptionStatus.Trial && subscription.TrialEndDate.HasValue && subscription.TrialEndDate.Value < DateTime.UtcNow)
            return Result<SubscriptionStatus>.Success(SubscriptionStatus.Expired);

        if (subscription.Status == SubscriptionStatus.Active && subscription.EndDate.HasValue && subscription.EndDate.Value < DateTime.UtcNow)
            return Result<SubscriptionStatus>.Success(SubscriptionStatus.Expired);

        return Result<SubscriptionStatus>.Success(subscription.Status);
    }

    private async Task<TenantSubscription?> GetActiveSubscriptionAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        var subscription = await _readDbContext.TenantSubscriptions
            .FirstOrDefaultAsync(ts => ts.TenantId == tenantId, cancellationToken);

        if (subscription == null || !IsSubscriptionCurrentlyActive(subscription))
            return null;

        return subscription;
    }

    private static bool IsSubscriptionCurrentlyActive(TenantSubscription subscription)
    {
        // Check if subscription is in a valid state
        if (subscription.Status == SubscriptionStatus.Cancelled ||
            subscription.Status == SubscriptionStatus.Suspended ||
            subscription.Status == SubscriptionStatus.PaymentFailed)
        {
            return false;
        }

        // Check if trial has expired
        if (subscription.Status == SubscriptionStatus.Trial)
        {
            return subscription.TrialEndDate.HasValue && subscription.TrialEndDate.Value > DateTime.UtcNow;
        }

        // Check if active subscription has expired
        if (subscription.Status == SubscriptionStatus.Active)
        {
            return !subscription.EndDate.HasValue || subscription.EndDate > DateTime.UtcNow;
        }

        return false;
    }

    public async Task<Result<SubscriptionPurchaseResponse>> PurchaseSubscriptionForUserAsync(
        PurchaseSubscriptionRequest request,
        CancellationToken cancellationToken = default)
    {
        var userId = _currentUserContext.UserId;
        if (userId == Guid.Empty)
        {
            return Result<SubscriptionPurchaseResponse>.Unauthorized("User authentication required to purchase subscription");
        }

        var user = await _authReadDbContext.Users.IgnoreQueryFilters().FirstAsync(u => u.Id == userId, cancellationToken);

        if (user.TenantId != null && user.TenantId != Guid.Empty)
        {
            var existingSubscription = await _readDbContext.TenantSubscriptions
                                .FirstOrDefaultAsync(ts => ts.TenantId == user.TenantId && (ts.Status == SubscriptionStatus.Active || ts.Status == SubscriptionStatus.Trial),
                               cancellationToken);
            if (existingSubscription != null)
            {
                return Result<SubscriptionPurchaseResponse>.Conflict("User already belongs to a tenant with an active subscription");
            }
        }

        var subscriptionPackage = await _readDbContext.SubscriptionPackages
            .FirstOrDefaultAsync(p => p.Tier == request.PackageTier, cancellationToken);
        if (subscriptionPackage == null)
        {
            return Result<SubscriptionPurchaseResponse>.NotFound("Selected subscription package not found");
        }

        // Generate a unique domain for the new tenant
        var uniqueDomain = await GenerateUniqueTenantDomainAsync(cancellationToken);

        var tenant = new Domain.Tenant.Entities.Tenant
        {
            Id = Guid.NewGuid(), // Default name, can be updated later
            Domain = uniqueDomain,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId,
        };

        // Create a temporary subscription record for the user
        var subscription = new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id, // Link to newly created tenant
            Status = SubscriptionStatus.Active,
            PackageTier = request.PackageTier,
            PackageId = subscriptionPackage.Id,
            MonthlyAmount = subscriptionPackage.MonthlyPrice,
            StartDate = DateTime.UtcNow,
            EndDate = request.StartWithTrial ? null : DateTime.UtcNow.AddMonths(1),
            TrialEndDate = request.StartWithTrial ? DateTime.UtcNow.AddDays(request.TrialDays) : null,
            IsTrial = request.StartWithTrial,
            BillingFirstName = request.BillingFirstName,
            BillingLastName = request.BillingLastName,
            BillingEmail = request.BillingEmail,
            BillingAddress = request.BillingAddress,
            BillingCity = request.BillingCity,
            BillingState = request.BillingState,
            BillingCountry = request.BillingCountry,
            BillingPostalCode = request.BillingPostalCode,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = userId
        };

        // Also update UserPreference to link to the new tenant
        var userPreference = _authWriteDbContext.UserPreferences.IgnoreQueryFilters().Single(uf => uf.UserId == userId);
        userPreference.TenantId = tenant.Id;

        user.TenantId = tenant.Id; // Assign the new tenant to the user

        _writeDbContext.Tenants.Add(tenant);
        _authWriteDbContext.Users.Update(user);
        _writeDbContext.TenantSubscriptions.Add(subscription);

        // Update user roles: Remove "New User" role and assign "Tenant Admin" role
        await UpdateUserRolesAfterSubscriptionPurchase(userId, tenant.Id, cancellationToken);

        await _writeDbContext.SaveChangesAsync(cancellationToken);

        var subscriptionResponse = subscription.ToTenantSubscriptionResponse(subscriptionPackage);

        var response = new SubscriptionPurchaseResponse
        {
            Success = true,
            Subscription = subscriptionResponse,
            TransactionId = $"TXN_{userId:N}_{DateTime.UtcNow:yyyyMMddHHmmss}",
            Message = "Subscription purchased successfully! You can now create your hotel group.",
            Trial = request.StartWithTrial ? new TrialInfo
            {
                IsTrialActive = true,
                TrialStartDate = DateTime.UtcNow,
                TrialEndDate = DateTime.UtcNow.AddDays(request.TrialDays),
                TrialDaysRemaining = request.TrialDays
            } : null,
            NextSteps = new List<string>
            {
                "Create your hotel group",
                "Add your first hotel property",
                "Configure hotel services and departments",
                "Set up room inventory"
            }
        };

        return Result<SubscriptionPurchaseResponse>.Success(response);
    }

    /// <summary>
    /// Generates a unique domain for a new tenant
    /// </summary>
    private async Task<string> GenerateUniqueTenantDomainAsync(CancellationToken cancellationToken)
    {
        var baseDomain = "hotelgroup";
        var counter = 1;
        var domain = $"{baseDomain}{counter}";

        // Keep trying until we find a unique domain
        while (await _readDbContext.Tenants.AnyAsync(t => t.Domain == domain, cancellationToken))
        {
            counter++;
            domain = $"{baseDomain}{counter}";
        }

        return domain;
    }

    /// <summary>
    /// Updates user roles after subscription purchase: removes "New User" role and assigns "Tenant Admin" role
    /// </summary>
    private async Task UpdateUserRolesAfterSubscriptionPurchase(Guid userId, Guid tenantId, CancellationToken cancellationToken)
    {
        // Get the "New User" role (system role, not tenant-specific)
        var newUserRole = await _authReadDbContext.Roles
            .FirstOrDefaultAsync(r => r.Name == RoleNames.NewUser && r.IsSystemRole, cancellationToken);

        // Get the "Tenant Admin" role (system role, not tenant-specific)
        var tenantAdminRole = await _authReadDbContext.Roles
            .FirstOrDefaultAsync(r => r.Name == RoleNames.TenantAdmin && r.IsSystemRole, cancellationToken);

        if (tenantAdminRole == null)
        {
            return;
        }

        // Remove "New User" role if it exists
        if (newUserRole != null)
        {
            var newUserRoleAssignment = await _authReadDbContext.UserRoles
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == newUserRole.Id, cancellationToken);

            if (newUserRoleAssignment != null)
            {
                _authWriteDbContext.UserRoles.Remove(newUserRoleAssignment);
            }
        }

        // Check if user already has Tenant Admin role
        var existingTenantAdminRole = await _authReadDbContext.UserRoles
            .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == tenantAdminRole.Id, cancellationToken);

        if (existingTenantAdminRole == null)
        {
            // Assign Tenant Admin role (without tenant ID for now)
            var tenantAdminUserRole = new UserRole
            {
                UserId = userId,
                RoleId = tenantAdminRole.Id,
                TenantId = tenantId,
                AssignedAt = DateTime.UtcNow
            };

            _authWriteDbContext.UserRoles.Add(tenantAdminUserRole);
        }
    }

    public async Task<Result<IEnumerable<PackageResponse>>> GetSubscriptionsDetailsAsync(CancellationToken cancellationToken = default)
    {
        var packages = await _readDbContext.SubscriptionPackages
            .Include(sp => sp.PackageFeatures)
            .Where(sp => sp.IsActive)
            .OrderBy(sp => sp.Tier)
            .ToListAsync(cancellationToken);

        var packageResponses = packages.Select(package => package.ToPackageResponse());

        return Result<IEnumerable<PackageResponse>>.Success(packageResponses);
    }
}
