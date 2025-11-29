using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Application.Tenant.Interfaces;
using RoomixOS.Application.Tenant.Request;
using RoomixOS.Application.Tenant.Response;
using RoomixOS.Api.Extensions;
using System.Net;
using RoomixOS.Infrastructure.Authorization;
using RoomixOS.Application.Abstractions;

namespace RoomixOS.Api.Controllers.Tenants;

/// <summary>
/// Controller for hotel group (tenant) management operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class TenantController : ControllerBase
{
    private readonly ITenantService _tenantService;
    private readonly ILogger<TenantController> _logger;

    public TenantController(ITenantService tenantService, ILogger<TenantController> logger)
    {
        _tenantService = tenantService ?? throw new ArgumentNullException(nameof(tenantService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }


    /// <summary>
    /// Get hotel group details
    /// </summary>
    /// <param name="tenantId">Hotel group ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Hotel group information</returns>
    /// <response code="200">Hotel group found</response>
    /// <response code="404">Hotel group not found</response>
    /// <response code="500">Internal server error</response>
    [HttpGet("{tenantId:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(TenantResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<TenantResponse>> GetAsync(
        [FromRoute] Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting hotel group: {TenantId}", tenantId);

        var result = await _tenantService.GetTenantAsync(tenantId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get the current user's hotel group information
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpGet("my")]
    [Authorize]
    [ProducesResponseType(typeof(TenantResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<TenantResponse>> GetMyTenantAsync(CancellationToken cancellationToken = default)
    {
        var response = await _tenantService.GetMyTenantAsync(cancellationToken);
        return response.ToActionResult();
    }

    /// <summary>
    /// Get all hotel groups (System Administrator only)
    /// </summary>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 10, max: 100)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of hotel groups</returns>
    /// <response code="200">Hotel groups retrieved successfully</response>
    /// <response code="403">Forbidden - System Administrator role required</response>
    /// <response code="500">Internal server error</response>
    [HttpGet]
    [Authorize(Roles = "System Administrator")]
    [ProducesResponseType(typeof(IEnumerable<TenantResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<IEnumerable<TenantResponse>>> GetAllAsync(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting all hotel groups - Page: {Page}, PageSize: {PageSize}", page, pageSize);

        var result = await _tenantService.GetAllTenantsAsync(page, pageSize, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Update hotel group information
    /// </summary>
    /// <param name="tenantId">Hotel group ID</param>
    /// <param name="request">Update request data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated hotel group information</returns>
    /// <response code="200">Hotel group updated successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="404">Hotel group not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPut("{tenantId:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(TenantResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<TenantResponse>> UpdateAsync(
        [FromRoute] Guid tenantId,
        [FromBody] UpdateTenantRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating hotel group: {TenantId}", tenantId);

        var result = await _tenantService.UpdateTenantAsync(tenantId, request, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Activate hotel group
    /// </summary>
    /// <param name="tenantId">Hotel group ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Activated hotel group information</returns>
    /// <response code="200">Hotel group activated successfully</response>
    /// <response code="404">Hotel group not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("{tenantId:guid}/activate")]
    [Authorize] // In real implementation, this would require admin role
    [ProducesResponseType(typeof(TenantResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<TenantResponse>> ActivateAsync(
        [FromRoute] Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Activating hotel group: {TenantId}", tenantId);

        var result = await _tenantService.ActivateTenantAsync(tenantId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Suspend hotel group
    /// </summary>
    /// <param name="tenantId">Hotel group ID</param>
    /// <param name="reason">Suspension reason</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Suspended hotel group information</returns>
    /// <response code="200">Hotel group suspended successfully</response>
    /// <response code="404">Hotel group not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("{tenantId:guid}/suspend")]
    [Authorize] // In real implementation, this would require admin role
    [ProducesResponseType(typeof(TenantResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<TenantResponse>> SuspendAsync(
        [FromRoute] Guid tenantId,
        [FromQuery] string reason = "Administrative action",
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Suspending hotel group: {TenantId}, Reason: {Reason}", tenantId, reason);

        var result = await _tenantService.SuspendTenantAsync(tenantId, reason, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Update onboarding progress for hotel group
    /// </summary>
    /// <param name="tenantId">Hotel group ID</param>
    /// <param name="progress">Progress percentage (0-100)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated hotel group information</returns>
    /// <response code="200">Onboarding progress updated successfully</response>
    /// <response code="400">Invalid progress value</response>
    /// <response code="404">Hotel group not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("{tenantId:guid}/onboarding-progress")]
    [Authorize]
    [ProducesResponseType(typeof(TenantResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<TenantResponse>> UpdateOnboardingProgressAsync(
        [FromRoute] Guid tenantId,
        [FromQuery] int progress,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating onboarding progress for hotel group: {TenantId}, Progress: {Progress}%", tenantId, progress);

        var result = await _tenantService.UpdateOnboardingProgressAsync(tenantId, progress, cancellationToken);

        return result.ToActionResult();
    }
}
