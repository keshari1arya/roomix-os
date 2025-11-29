using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Extensions;
using RoomixOS.Application.Common;
using RoomixOS.Application.Tenant.Extensions;
using RoomixOS.Application.Tenant.Interfaces;
using RoomixOS.Application.Tenant.Request;
using RoomixOS.Application.Tenant.Response;
using RoomixOS.Application.Tenant.Abstractions;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Domain.Tenant.Enums;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Application.Tenant.Services;

/// <summary>
/// Service for tenant/hotel chain management operations
/// </summary>
public sealed class TenantService : ITenantService
{
    private readonly ITenantReadDbContext _tenantReadContext;
    private readonly ITenantWriteDbContext _tenantWriteContext;
    private readonly IAuthReadDbContext _authReadContext;
    private readonly IUserService _userService;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ILogger<TenantService> _logger;

    public TenantService(
        ITenantReadDbContext tenantReadContext,
        ITenantWriteDbContext tenantWriteContext,
        IAuthReadDbContext authReadContext,
        IUserService userService,
        ICurrentUserContext currentUserContext,
        ILogger<TenantService> logger)
    {
        _tenantReadContext = tenantReadContext ?? throw new ArgumentNullException(nameof(tenantReadContext));
        _tenantWriteContext = tenantWriteContext ?? throw new ArgumentNullException(nameof(tenantWriteContext));
        _authReadContext = authReadContext ?? throw new ArgumentNullException(nameof(authReadContext));
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        _currentUserContext = currentUserContext ?? throw new ArgumentNullException(nameof(currentUserContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<Result<TenantResponse>> GetTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting tenant: {TenantId}", tenantId);

        var tenant = await _tenantReadContext.Tenants
            .FirstOrDefaultAsync(t => t.Id == tenantId, cancellationToken);

        if (tenant == null)
        {
            _logger.LogWarning("Tenant not found: {TenantId}", tenantId);
            return Result<TenantResponse>.NotFound("Hotel group not found");
        }

        // Security: Ensure user can only access their own tenant (unless System Administrator)
        var currentTenantId = _currentUserContext.TenantId;
        if (currentTenantId == Guid.Empty)
        {
            var user = await _authReadContext.Users
                .FirstOrDefaultAsync(u => u.Id == _currentUserContext.UserId, cancellationToken);
            currentTenantId = user?.TenantId ?? Guid.Empty;
        }

        var isSystemAdmin = _currentUserContext.HasRole(RoleNames.SystemAdministrator);
        
        if (!isSystemAdmin && tenantId != currentTenantId)
        {
            _logger.LogWarning("User {UserId} attempted to access tenant {TenantId} which is not their own", 
                _currentUserContext.UserId, tenantId);
            return Result<TenantResponse>.Forbidden("You can only access your own hotel group");
        }

        var response = tenant.ToResponse();
        return Result<TenantResponse>.Success(response);
    }

    /// <inheritdoc />
    public async Task<Result<TenantResponse>> GetMyTenantAsync(CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            var user = await _authReadContext.Users
                .FirstOrDefaultAsync(u => u.Id == _currentUserContext.UserId, cancellationToken);

            if (user == null || user.TenantId == null || user.TenantId == Guid.Empty)
            {
                _logger.LogWarning("Tenant ID not found for user: {UserId}", _currentUserContext.UserId);
                return Result<TenantResponse>.NotFound("Tenant not found");
            }

            tenantId = user.TenantId.Value;
        }

        return await GetTenantAsync(tenantId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Result<IEnumerable<TenantResponse>>> GetAllTenantsAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        _logger.LogInformation("Getting all tenants - Page: {Page}, PageSize: {PageSize}", page, pageSize);

        var tenants = await _tenantReadContext.Tenants
            .OrderBy(t => t.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var response = tenants.ToResponseList();
        return Result<IEnumerable<TenantResponse>>.Success(response);
    }

    /// <inheritdoc />
    public async Task<Result<TenantResponse>> UpdateTenantAsync(Guid tenantId, UpdateTenantRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating tenant: {TenantId}", tenantId);

        var tenant = await _tenantWriteContext.Tenants
            .FirstOrDefaultAsync(t => t.Id == tenantId, cancellationToken);

        if (tenant == null)
        {
            _logger.LogWarning("Tenant not found for update: {TenantId}", tenantId);
            return Result<TenantResponse>.NotFound("Hotel group not found");
        }

        // Security: Ensure user can only update their own tenant (unless System Administrator)
        var currentTenantId = _currentUserContext.TenantId;
        if (currentTenantId == Guid.Empty)
        {
            var user = await _authReadContext.Users
                .FirstOrDefaultAsync(u => u.Id == _currentUserContext.UserId, cancellationToken);
            currentTenantId = user?.TenantId ?? Guid.Empty;
        }

        var isSystemAdmin = _currentUserContext.HasRole(RoleNames.SystemAdministrator);
        
        if (!isSystemAdmin && tenantId != currentTenantId)
        {
            _logger.LogWarning("User {UserId} attempted to update tenant {TenantId} which is not their own", 
                _currentUserContext.UserId, tenantId);
            return Result<TenantResponse>.Forbidden("You can only update your own hotel group");
        }

        tenant.UpdateFromRequest(request);
        await _tenantWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Successfully updated tenant: {TenantId}", tenantId);

        var response = tenant.ToResponse();
        return Result<TenantResponse>.Success(response);
    }

    /// <inheritdoc />
    public async Task<Result<TenantResponse>> ActivateTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Activating tenant: {TenantId}", tenantId);

        var tenant = await _tenantWriteContext.Tenants
            .FirstOrDefaultAsync(t => t.Id == tenantId, cancellationToken);

        if (tenant == null)
        {
            _logger.LogWarning("Tenant not found for activation: {TenantId}", tenantId);
            return Result<TenantResponse>.NotFound("Hotel group not found");
        }

        tenant.Status = TenantStatus.Active;
        tenant.IsActive = true;
        tenant.ActivatedAt = DateTime.UtcNow;
        tenant.OnboardingProgress = 100; // Fully activated

        await _tenantWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Successfully activated tenant: {TenantId}", tenantId);

        var response = tenant.ToResponse();
        return Result<TenantResponse>.Success(response);
    }

    /// <inheritdoc />
    public async Task<Result<TenantResponse>> SuspendTenantAsync(Guid tenantId, string reason, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Suspending tenant: {TenantId}, Reason: {Reason}", tenantId, reason);

        var tenant = await _tenantWriteContext.Tenants
            .FirstOrDefaultAsync(t => t.Id == tenantId, cancellationToken);

        if (tenant == null)
        {
            _logger.LogWarning("Tenant not found for suspension: {TenantId}", tenantId);
            return Result<TenantResponse>.NotFound("Hotel group not found");
        }

        tenant.Status = TenantStatus.Suspended;
        tenant.IsActive = false;

        await _tenantWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Successfully suspended tenant: {TenantId}", tenantId);

        var response = tenant.ToResponse();
        return Result<TenantResponse>.Success(response);
    }

    /// <inheritdoc />
    public async Task<Result<TenantResponse>> UpdateOnboardingProgressAsync(Guid tenantId, int progress, CancellationToken cancellationToken = default)
    {
        if (progress < 0 || progress > 100)
        {
            return Result<TenantResponse>.BadRequest("Progress must be between 0 and 100");
        }

        _logger.LogInformation("Updating onboarding progress for tenant: {TenantId}, Progress: {Progress}%", tenantId, progress);

        var tenant = await _tenantWriteContext.Tenants
            .FirstOrDefaultAsync(t => t.Id == tenantId, cancellationToken);

        if (tenant == null)
        {
            _logger.LogWarning("Tenant not found for progress update: {TenantId}", tenantId);
            return Result<TenantResponse>.NotFound("Hotel group not found");
        }

        tenant.OnboardingProgress = progress;

        // Auto-update status based on progress
        if (progress == 100 && tenant.Status != TenantStatus.Active)
        {
            tenant.Status = TenantStatus.Active;
            tenant.ActivatedAt ??= DateTime.UtcNow;
        }

        await _tenantWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Successfully updated onboarding progress for tenant: {TenantId}", tenantId);

        var response = tenant.ToResponse();
        return Result<TenantResponse>.Success(response);
    }


    /// <summary>
    /// Updates user roles after subscription purchase: removes "New User" role and assigns "Tenant Admin" role
    /// </summary>
    private async Task UpdateUserRolesAfterSubscriptionPurchase(Guid userId, CancellationToken cancellationToken)
    {
        // TODO: Avoid 4 network calls by using a single call to the AuthServiceClient

        var newUserRole = await _authReadContext.Roles
            .FirstOrDefaultAsync(r => r.Name == RoleNames.NewUser && r.IsActive, cancellationToken);

        var tenantAdminRole = await _authReadContext.Roles
            .FirstOrDefaultAsync(r => r.Name == RoleNames.TenantAdmin && r.IsActive, cancellationToken);

        await _userService.RemoveRoleAsync(userId, newUserRole!.Id, cancellationToken);

        await _userService.AssignRoleAsync(userId, tenantAdminRole!.Id, cancellationToken);
    }
}
