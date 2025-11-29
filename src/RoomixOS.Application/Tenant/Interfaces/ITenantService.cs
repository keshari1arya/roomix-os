using RoomixOS.Application.Tenant.Request;
using RoomixOS.Application.Tenant.Response;
using RoomixOS.Application.Tenant.Subscription.Request;
using RoomixOS.Application.Tenant.Subscription.Response;
using RoomixOS.Application.Common;

namespace RoomixOS.Application.Tenant.Interfaces;

/// <summary>
/// Service interface for tenant/hotel chain management operations
/// </summary>
public interface ITenantService
{
    /// <summary>
    /// Gets tenant information by ID
    /// </summary>
    /// <param name="tenantId">Tenant ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Tenant details</returns>
    Task<Result<TenantResponse>> GetTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the current user's tenant information
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Tenant details</returns>
    Task<Result<TenantResponse>> GetMyTenantAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all tenants with pagination
    /// </summary>
    /// <param name="page">Page number</param>
    /// <param name="pageSize">Page size</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated list of tenants</returns>
    Task<Result<IEnumerable<TenantResponse>>> GetAllTenantsAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates tenant information
    /// </summary>
    /// <param name="tenantId">Tenant ID</param>
    /// <param name="request">Update details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated tenant info</returns>
    Task<Result<TenantResponse>> UpdateTenantAsync(Guid tenantId, UpdateTenantRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Activates a tenant (makes it operational)
    /// </summary>
    /// <param name="tenantId">Tenant ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated tenant info</returns>
    Task<Result<TenantResponse>> ActivateTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Suspends a tenant (temporarily disables operations)
    /// </summary>
    /// <param name="tenantId">Tenant ID</param>
    /// <param name="reason">Suspension reason</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated tenant info</returns>
    Task<Result<TenantResponse>> SuspendTenantAsync(Guid tenantId, string reason, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates onboarding progress for a tenant
    /// </summary>
    /// <param name="tenantId">Tenant ID</param>
    /// <param name="progress">Progress percentage (0-100)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated tenant info</returns>
    Task<Result<TenantResponse>> UpdateOnboardingProgressAsync(Guid tenantId, int progress, CancellationToken cancellationToken = default);
}
