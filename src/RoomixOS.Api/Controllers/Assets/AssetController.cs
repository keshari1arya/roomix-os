using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Application.Assets.Interfaces;
using RoomixOS.Application.Assets.Request;
using RoomixOS.Application.Assets.Response;
using RoomixOS.Application.Common;
using RoomixOS.Domain.Assets.Constants;
using RoomixOS.Api.Extensions;

namespace RoomixOS.Api.Controllers.Assets;

/// <summary>
/// API controller for asset management operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize] // All endpoints require authentication
public class AssetController : ControllerBase
{
    private readonly IAssetService _assetService;

    public AssetController(IAssetService assetService)
    {
        _assetService = assetService;
    }

    /// <summary>
    /// Upload a new asset
    /// </summary>
    /// <param name="request">Asset upload request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Uploaded asset details</returns>
    [HttpPost("upload")]
    [ProducesResponseType<AssetResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status413PayloadTooLarge)]
    public async Task<ActionResult<AssetResponse>> UploadAssetAsync([FromForm] UploadAssetRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _assetService.UploadAssetAsync(request, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get asset by ID
    /// </summary>
    /// <param name="assetId">Asset unique identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Asset details</returns>
    [HttpGet("{assetId:guid}")]
    [ProducesResponseType<AssetResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AssetResponse>> GetAssetByIdAsync(Guid assetId, CancellationToken cancellationToken = default)
    {
        var result = await _assetService.GetAssetByIdAsync(assetId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Download asset file
    /// </summary>
    /// <param name="assetId">Asset unique identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Asset file stream</returns>
    [HttpGet("{assetId:guid}/download")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> DownloadAssetAsync(Guid assetId, CancellationToken cancellationToken = default)
    {
        var result = await _assetService.GetAssetStreamAsync(assetId, cancellationToken);


        // TODO: handle the file result type in @ResultExtensions.cs
        if (result.IsSuccess)
        {
            var (content, contentType, fileName, contentLength) = result.Value;
            return File(content, contentType, fileName);
        }

        return BadRequest(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Unable to download asset",
            Detail = result.Error
        });
    }

    /// <summary>
    /// Get presigned URL for asset download (alternative to direct download)
    /// </summary>
    /// <param name="assetId">Asset unique identifier</param>
    /// <param name="expirationMinutes">URL expiration time in minutes (default: 60)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Presigned download URL</returns>
    [HttpGet("{assetId:guid}/url")]
    [ProducesResponseType<string>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<string>> GetAssetDownloadUrlAsync(Guid assetId, [FromQuery] int expirationMinutes = 60, CancellationToken cancellationToken = default)
    {
        var result = await _assetService.GetAssetDownloadUrlAsync(assetId, expirationMinutes, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Replace an existing asset with a new file
    /// </summary>
    /// <param name="assetId">Asset unique identifier</param>
    /// <param name="request">New asset upload request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated asset details</returns>
    [HttpPut("{assetId:guid}")]
    [ProducesResponseType<AssetResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status413PayloadTooLarge)]
    public async Task<ActionResult<AssetResponse>> ReplaceAssetAsync(Guid assetId, [FromForm] UploadAssetRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _assetService.ReplaceAssetAsync(assetId, request, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Delete an asset
    /// </summary>
    /// <param name="assetId">Asset unique identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>No content on success</returns>
    [HttpDelete("{assetId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> DeleteAssetAsync(Guid assetId, CancellationToken cancellationToken = default)
    {
        var result = await _assetService.DeleteAssetAsync(assetId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get asset thumbnail (if available)
    /// </summary>
    /// <param name="assetId">Asset unique identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Thumbnail image stream</returns>
    [HttpGet("{assetId:guid}/thumbnail")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public Task<ActionResult> GetAssetThumbnailAsync(Guid assetId, CancellationToken cancellationToken = default)
    {
        // TODO: Implement thumbnail functionality in Phase 2
        return Task.FromResult<ActionResult>(NotFound(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Thumbnail not available",
            Detail = "Thumbnail generation will be implemented in Phase 2"
        }));
    }

    /// <summary>
    /// Upload a temporary asset with 24-hour expiration
    /// </summary>
    /// <param name="request">Temporary asset upload request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Temporary asset details</returns>
    [HttpPost("temp")]
    [ProducesResponseType<AssetResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status413PayloadTooLarge)]
    [RequestSizeLimit(10 * 1024 * 1024)] // 10MB limit
    public async Task<ActionResult<AssetResponse>> UploadTempAssetAsync([FromForm] UploadTempAssetRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _assetService.UploadTempAssetAsync(request, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Promote a temporary asset to permanent storage and associate with an entity
    /// </summary>
    /// <param name="assetId">Temporary asset unique identifier</param>
    /// <param name="request">Asset promotion request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Promoted asset details</returns>
    [HttpPost("{assetId:guid}/promote")]
    [ProducesResponseType<AssetResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AssetResponse>> PromoteAssetAsync(Guid assetId, [FromBody] PromoteAssetRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _assetService.PromoteAssetAsync(assetId, request.EntityId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Cleanup expired temporary assets (Admin only)
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Number of assets cleaned up</returns>
    [HttpPost("cleanup-expired")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType<object>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<int>> CleanupExpiredAssetsAsync(CancellationToken cancellationToken = default)
    {
        var result = await _assetService.CleanupExpiredAssetsAsync(cancellationToken);
        return result.ToActionResult();
    }
}
