using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Assets.Abstractions;
using RoomixOS.Application.Assets.Interfaces;
using RoomixOS.Application.Common;
using RoomixOS.Application.Hotels.Abstractions;
using RoomixOS.Application.Spa.Abstractions;
using RoomixOS.Application.Spa.Interfaces;
using RoomixOS.Application.Spa.Mappers;
using RoomixOS.Application.Spa.Request;
using RoomixOS.Application.Spa.Response;
using RoomixOS.Application.Spa.Services.Base;
using RoomixOS.Application.Spa.Helpers;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Domain.Spa.Entities;

namespace RoomixOS.Application.Spa.Services.Admin;

/// <summary>
/// Service for managing Spa treatments and variants
/// </summary>
public sealed class SpaTreatmentService : SpaServiceBase, ISpaTreatmentService
{
    private readonly IAssetService _assetService;
    private readonly IAssetReadDbContext _assetRead;
    private readonly IAssetWriteDbContext _assetWrite;
    private readonly IHotelsReadDbContext _hotelsRead;
    private readonly ICurrentUserContext _ctx;
    private readonly ILogger<SpaTreatmentService> _logger;

    public SpaTreatmentService(
        ISpaReadDbContext read,
        ISpaWriteDbContext write,
        ISubscriptionService subscriptionService,
        ICurrentUserContext currentUserContext,
        IAssetService assetService,
        IAssetReadDbContext assetRead,
        IAssetWriteDbContext assetWrite,
        IHotelsReadDbContext hotelsRead,
        ILogger<SpaTreatmentService> logger) : base(read, write, subscriptionService, currentUserContext)
    {
        _assetService = assetService ?? throw new ArgumentNullException(nameof(assetService));
        _assetRead = assetRead ?? throw new ArgumentNullException(nameof(assetRead));
        _assetWrite = assetWrite ?? throw new ArgumentNullException(nameof(assetWrite));
        _hotelsRead = hotelsRead ?? throw new ArgumentNullException(nameof(hotelsRead));
        _ctx = currentUserContext;
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<IReadOnlyList<TreatmentResponse>>> GetTreatmentsAsync(Guid hotelId, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var list = await SpaReadDbContext.SpaTreatments
            .Include(t => t.Variants)
            .Where(t => t.HotelId == hotelId)
            .OrderBy(t => t.Name)
            .ToListAsync(ct);

        // Load asset URLs for each treatment
        var results = new List<TreatmentResponse>();
        foreach (var treatment in list)
        {
            var imageAssetIds = SpaMappingExtensions.ParseImageAssetIds(treatment.ImageAssetIds);
            var response = await treatment.ToResponseWithAssetsAsync(_assetService, imageAssetIds, urlExpirationMinutes: Domain.Spa.Constants.SpaConstants.AssetUrlExpirationMinutes);
            results.Add(response);
        }

        return Result<IReadOnlyList<TreatmentResponse>>.Success(results);
    }

    public async Task<Result<TreatmentResponse>> CreateTreatmentAsync(Guid hotelId, CreateTreatmentRequest request, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        // Get hotel currency
        var currencyResult = await SpaHotelHelper.GetHotelCurrencyAsync(hotelId, _hotelsRead, ct);
        if (!currencyResult.IsSuccess) return Result<TreatmentResponse>.NotFound(currencyResult.Error ?? "Hotel not found");
        var currency = currencyResult.Value ?? "USD"; // Fallback to USD if null

        // Set hotelId from route
        request = request with { HotelId = hotelId };

        var treatment = new SpaTreatment
        {
            Id = Guid.NewGuid(),
            HotelId = hotelId,
            Name = request.Name,
            Description = request.Description,
            DurationMinutes = request.DurationMinutes,
            BasePrice = request.BasePrice,
            CurrencyCode = currency,
            TreatmentType = request.TreatmentType,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = _ctx.UserId,
            UpdatedBy = _ctx.UserId,
            TenantId = _ctx.TenantId
        };

        await SpaWriteDbContext.SpaTreatments.AddAsync(treatment, ct);
        await SpaWriteDbContext.SaveChangesAsync(ct);

        // Parse image asset IDs from JSON (should be empty for new treatment)
        var imageAssetIds = SpaMappingExtensions.ParseImageAssetIds(treatment.ImageAssetIds);
        var imageUrls = Array.Empty<string>();

        return Result<TreatmentResponse>.Success(treatment.ToDto(imageAssetIds, imageUrls));
    }

    public async Task<Result<TreatmentResponse>> GetTreatmentAsync(Guid hotelId, Guid id, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var treatment = await SpaReadDbContext.SpaTreatments
            .Include(t => t.Variants)
            .FirstOrDefaultAsync(t => t.Id == id && t.HotelId == hotelId, ct);

        if (treatment == null) return Result<TreatmentResponse>.NotFound("Treatment not found");

        // Parse image asset IDs and load asset URLs
        var imageAssetIds = SpaMappingExtensions.ParseImageAssetIds(treatment.ImageAssetIds);
        var response = await treatment.ToResponseWithAssetsAsync(_assetService, imageAssetIds, urlExpirationMinutes: Domain.Spa.Constants.SpaConstants.AssetUrlExpirationMinutes);

        return Result<TreatmentResponse>.Created(response);
    }

    public async Task<Result<TreatmentResponse>> UpdateTreatmentAsync(Guid hotelId, Guid id, UpdateTreatmentRequest request, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var treatment = await SpaWriteDbContext.SpaTreatments.FirstOrDefaultAsync(t => t.Id == id && t.HotelId == hotelId, ct);
        if (treatment == null) return Result<TreatmentResponse>.NotFound("Treatment not found");

        // Get hotel currency (in case hotel currency changed)
        var currencyResult = await SpaHotelHelper.GetHotelCurrencyAsync(hotelId, _hotelsRead, ct);
        if (!currencyResult.IsSuccess) return Result<TreatmentResponse>.NotFound(currencyResult.Error ?? "Hotel not found");
        var currency = currencyResult.Value ?? "USD"; // Fallback to USD if null

        treatment.Name = request.Name;
        treatment.Description = request.Description;
        treatment.DurationMinutes = request.DurationMinutes;
        treatment.BasePrice = request.BasePrice;
        treatment.CurrencyCode = currency;
        treatment.TreatmentType = request.TreatmentType;
        treatment.IsActive = request.IsActive;
        treatment.UpdatedAt = DateTime.UtcNow;
        treatment.UpdatedBy = _ctx.UserId;

        await SpaWriteDbContext.SaveChangesAsync(ct);

        // Parse image asset IDs from JSON
        var imageAssetIds = SpaMappingExtensions.ParseImageAssetIds(treatment.ImageAssetIds);
        var imageUrls = Array.Empty<string>();

        return Result<TreatmentResponse>.Success(treatment.ToDto(imageAssetIds, imageUrls));
    }

    public async Task<Result> DeleteTreatmentAsync(Guid hotelId, Guid id, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var treatment = await SpaWriteDbContext.SpaTreatments.FirstOrDefaultAsync(t => t.Id == id && t.HotelId == hotelId, ct);
        if (treatment == null) return Result.NotFound("Treatment not found");

        treatment.IsActive = false;
        treatment.UpdatedAt = DateTime.UtcNow;
        treatment.UpdatedBy = _ctx.UserId;

        await SpaWriteDbContext.SaveChangesAsync(ct);

        return Result.NoContent();
    }

    public async Task<Result<TreatmentVariantResponse>> CreateTreatmentVariantAsync(Guid hotelId, Guid treatmentId, CreateTreatmentVariantRequest request, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var treatment = await SpaWriteDbContext.SpaTreatments.FirstOrDefaultAsync(t => t.Id == treatmentId && t.HotelId == hotelId, ct);
        if (treatment == null) return Result<TreatmentVariantResponse>.NotFound("Treatment not found");

        var variant = new SpaTreatmentVariant
        {
            Id = Guid.NewGuid(),
            TreatmentId = treatmentId,
            Name = request.Name,
            DurationMinutes = request.DurationMinutes,
            VariantPrice = request.VariantPrice,
            IsDefault = request.IsDefault,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = _ctx.UserId,
            UpdatedBy = _ctx.UserId,
            TenantId = _ctx.TenantId
        };

        await SpaWriteDbContext.SpaTreatmentVariants.AddAsync(variant, ct);
        await SpaWriteDbContext.SaveChangesAsync(ct);

        return Result<TreatmentVariantResponse>.Created(new TreatmentVariantResponse
        {
            Id = variant.Id,
            Name = variant.Name,
            DurationMinutes = variant.DurationMinutes,
            VariantPrice = variant.VariantPrice,
            IsDefault = variant.IsDefault
        });
    }

    public async Task<Result<TreatmentVariantResponse>> UpdateTreatmentVariantAsync(Guid hotelId, Guid treatmentId, Guid variantId, UpdateTreatmentVariantRequest request, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        // Verify treatment belongs to hotel
        var treatment = await SpaReadDbContext.SpaTreatments.FirstOrDefaultAsync(t => t.Id == treatmentId && t.HotelId == hotelId, ct);
        if (treatment == null) return Result<TreatmentVariantResponse>.NotFound("Treatment not found");

        var variant = await SpaWriteDbContext.SpaTreatmentVariants
            .FirstOrDefaultAsync(v => v.TreatmentId == treatmentId && v.Id == variantId, ct);
        if (variant == null) return Result<TreatmentVariantResponse>.NotFound("Treatment variant not found");

        variant.Name = request.Name;
        variant.DurationMinutes = request.DurationMinutes;
        variant.VariantPrice = request.VariantPrice;
        variant.IsDefault = request.IsDefault;
        variant.UpdatedAt = DateTime.UtcNow;
        variant.UpdatedBy = _ctx.UserId;

        await SpaWriteDbContext.SaveChangesAsync(ct);

        return Result<TreatmentVariantResponse>.Success(new TreatmentVariantResponse
        {
            Id = variant.Id,
            Name = variant.Name,
            DurationMinutes = variant.DurationMinutes,
            VariantPrice = variant.VariantPrice,
            IsDefault = variant.IsDefault
        });
    }

    public async Task<Result> DeleteTreatmentVariantAsync(Guid hotelId, Guid treatmentId, Guid variantId, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        // Verify treatment belongs to hotel
        var treatment = await SpaReadDbContext.SpaTreatments.FirstOrDefaultAsync(t => t.Id == treatmentId && t.HotelId == hotelId, ct);
        if (treatment == null) return Result.NotFound("Treatment not found");

        var variant = await SpaWriteDbContext.SpaTreatmentVariants
            .FirstOrDefaultAsync(v => v.TreatmentId == treatmentId && v.Id == variantId, ct);
        if (variant == null) return Result.NotFound("Treatment variant not found");

        SpaWriteDbContext.SpaTreatmentVariants.Remove(variant);
        await SpaWriteDbContext.SaveChangesAsync(ct);

        return Result.NoContent();
    }

    public async Task<Result<TreatmentResponse>> UpdateTreatmentImagesAsync(Guid hotelId, Guid treatmentId, UpdateTreatmentImagesRequest request, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var treatment = await SpaWriteDbContext.SpaTreatments.FirstOrDefaultAsync(t => t.Id == treatmentId && t.HotelId == hotelId, ct);
        if (treatment == null) return Result<TreatmentResponse>.NotFound("Treatment not found");

        // Get existing image asset IDs before update for cleanup
        var existingImageAssetIds = SpaMappingExtensions.ParseImageAssetIds(treatment.ImageAssetIds);
        var existingPrimaryImageAssetId = treatment.PrimaryImageAssetId;

        // Update treatment with new image asset IDs
        treatment.PrimaryImageAssetId = request.PrimaryImageAssetId;
        treatment.ImageAssetIds = request.ImageAssetIds.Count > 0
            ? System.Text.Json.JsonSerializer.Serialize(request.ImageAssetIds)
            : null;
        treatment.UpdatedAt = DateTime.UtcNow;
        treatment.UpdatedBy = _ctx.UserId;

        await SpaWriteDbContext.SaveChangesAsync(ct);

        // Promote temporary assets to permanent storage
        await PromoteTreatmentAssetsAsync(treatment, existingImageAssetIds, existingPrimaryImageAssetId, ct);

        // Reload treatment with asset URLs
        return await GetTreatmentAsync(hotelId, treatmentId, ct);
    }

    private async Task PromoteTreatmentAssetsAsync(
        SpaTreatment treatment,
        IReadOnlyList<Guid> existingImageAssetIds,
        Guid? existingPrimaryImageAssetId,
        CancellationToken ct)
    {
        var assetsToPromote = new List<Guid>();
        var assetsToCleanup = new List<Guid>();

        // Parse new image asset IDs
        var newImageAssetIds = SpaMappingExtensions.ParseImageAssetIds(treatment.ImageAssetIds);

        // Collect assets to promote (all new asset IDs including primary)
        if (treatment.PrimaryImageAssetId.HasValue)
            assetsToPromote.Add(treatment.PrimaryImageAssetId.Value);

        foreach (var assetId in newImageAssetIds)
        {
            if (!assetsToPromote.Contains(assetId))
                assetsToPromote.Add(assetId);
        }

        // Collect old assets to cleanup (only if they're different from new ones)
        foreach (var oldAssetId in existingImageAssetIds)
        {
            if (!newImageAssetIds.Contains(oldAssetId))
            {
                assetsToCleanup.Add(oldAssetId);
            }
        }

        if (existingPrimaryImageAssetId.HasValue &&
            existingPrimaryImageAssetId != treatment.PrimaryImageAssetId &&
            !newImageAssetIds.Contains(existingPrimaryImageAssetId.Value))
        {
            if (!assetsToCleanup.Contains(existingPrimaryImageAssetId.Value))
                assetsToCleanup.Add(existingPrimaryImageAssetId.Value);
        }

        // Promote new temporary assets
        // For spa treatment assets, we need to pass treatment.HotelId for storage path generation
        // (since storage paths use hotelId in the path structure)
        // Then we update EntityId to treatment.Id for proper association
        foreach (var assetId in assetsToPromote)
        {
            // Check if asset is already permanent (from previous uploads)
            var existingAsset = await _assetRead.Assets.FirstOrDefaultAsync(a => a.Id == assetId, ct);
            if (existingAsset != null && !existingAsset.ExpiresAt.HasValue)
            {
                // Asset is already permanent, just update EntityId if needed
                if (existingAsset.EntityId != treatment.Id)
                {
                    existingAsset.EntityId = treatment.Id;
                    existingAsset.UpdatedAt = DateTime.UtcNow;
                    existingAsset.UpdatedBy = _ctx.UserId;
                    await _assetWrite.SaveChangesAsync(ct);
                }
                _logger.LogInformation("Asset {AssetId} already permanent, updated EntityId to treatment {TreatmentId}",
                    assetId, treatment.Id);
                continue;
            }

            // Promote temporary asset to permanent, using hotelId for storage path
            // The storage path requires hotelId, but we'll set EntityId to treatment.Id after promotion
            var promotionResult = await _assetService.PromoteAssetAsync(assetId, treatment.HotelId, ct);
            if (!promotionResult.IsSuccess)
            {
                _logger.LogWarning("Failed to promote asset {AssetId} for treatment {TreatmentId}: {Error}",
                    assetId, treatment.Id, promotionResult.Error);
                continue;
            }

            // Update the asset's EntityId to the treatment ID after promotion for proper association
            var updatedAsset = await _assetWrite.Assets.FirstOrDefaultAsync(a => a.Id == assetId, ct);
            if (updatedAsset != null)
            {
                updatedAsset.EntityId = treatment.Id;
                updatedAsset.UpdatedAt = DateTime.UtcNow;
                updatedAsset.UpdatedBy = _ctx.UserId;
                await _assetWrite.SaveChangesAsync(ct);
            }

            _logger.LogInformation("Successfully promoted asset {AssetId} for treatment {TreatmentId}",
                assetId, treatment.Id);
        }

        // Clean up old assets after successful promotions
        foreach (var assetId in assetsToCleanup)
        {
            var deleteResult = await _assetService.DeleteAssetAsync(assetId, ct);
            if (!deleteResult.IsSuccess)
            {
                _logger.LogWarning("Failed to delete old asset {AssetId} for treatment {TreatmentId}: {Error}",
                    assetId, treatment.Id, deleteResult.Error);
                continue;
            }

            _logger.LogInformation("Successfully deleted old asset {AssetId} for treatment {TreatmentId}",
                assetId, treatment.Id);
        }
    }
}

