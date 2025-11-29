using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.Spa.Abstractions;
using RoomixOS.Application.Spa.Interfaces;
using RoomixOS.Application.Spa.Request;
using RoomixOS.Application.Spa.Response;
using RoomixOS.Application.Spa.Services.Base;
using RoomixOS.Application.Spa.Helpers;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Domain.Spa.Constants;
using RoomixOS.Domain.Spa.Entities;

namespace RoomixOS.Application.Spa.Services.Admin;

/// <summary>
/// Service for managing Spa capacity and settings
/// </summary>
public sealed class SpaCapacityService : SpaServiceBase, ISpaCapacityService
{
    private readonly ICurrentUserContext _ctx;

    public SpaCapacityService(
        ISpaReadDbContext read,
        ISpaWriteDbContext write,
        ISubscriptionService subscriptionService,
        ICurrentUserContext currentUserContext) : base(read, write, subscriptionService, currentUserContext)
    {
        _ctx = currentUserContext;
    }

    public async Task<Result<SpaDayCapacityDto>> GetDayCapacityAsync(Guid hotelId, DateOnly date, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var entity = await SpaReadDbContext.SpaDayCapacities.FirstOrDefaultAsync(c => c.HotelId == hotelId && c.Date == date, ct);
        
        if (entity != null)
        {
            // Use helper to get effective capacity (handles closed status and defaults)
            var effectiveCap = await SpaSettingsHelper.GetEffectiveCapacityAsync(hotelId, date, SpaReadDbContext, ct);
            return Result<SpaDayCapacityDto>.Success(new SpaDayCapacityDto
            {
                Date = date,
                MaxTherapists = entity.MaxTherapists > 0 ? entity.MaxTherapists : null,
                IsClosed = entity.IsClosed,
                EffectiveCap = effectiveCap,
                IsOverride = true
            });
        }

        var defaultCap = await SpaSettingsHelper.GetEffectiveCapacityAsync(hotelId, null, SpaReadDbContext, ct);
        return Result<SpaDayCapacityDto>.Success(new SpaDayCapacityDto
        {
            Date = date,
            MaxTherapists = null,
            IsClosed = false,
            EffectiveCap = defaultCap,
            IsOverride = false
        });
    }

    public async Task<Result<SpaDayCapacityDto>> UpsertDayCapacityAsync(Guid hotelId, DateOnly date, int? maxTherapists, bool? isClosed, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var defaultCap = await SpaSettingsHelper.GetEffectiveCapacityAsync(hotelId, null, SpaReadDbContext, ct);

        var entity = await SpaWriteDbContext.SpaDayCapacities.FirstOrDefaultAsync(c => c.HotelId == hotelId && c.Date == date, ct);
        if (entity == null)
        {
            entity = new SpaDayCapacity
            {
                Id = Guid.NewGuid(),
                HotelId = hotelId,
                Date = date,
                MaxTherapists = maxTherapists ?? 0,
                IsClosed = isClosed ?? false,
                TenantId = _ctx.TenantId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                CreatedBy = _ctx.UserId,
                UpdatedBy = _ctx.UserId,
            };
            await SpaWriteDbContext.SpaDayCapacities.AddAsync(entity, ct);
        }
        else
        {
            if (maxTherapists.HasValue) entity.MaxTherapists = maxTherapists.Value;
            if (isClosed.HasValue) entity.IsClosed = isClosed.Value;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = _ctx.UserId;
        }
        await SpaWriteDbContext.SaveChangesAsync(ct);

        // If MaxTherapists is 0, treat it as "not set" (use default)
        var effectiveCap = entity.IsClosed ? 0 : (entity.MaxTherapists > 0 ? entity.MaxTherapists : defaultCap);
        return Result<SpaDayCapacityDto>.Success(new SpaDayCapacityDto
        {
            Date = date,
            MaxTherapists = entity.MaxTherapists > 0 ? entity.MaxTherapists : null,
            IsClosed = entity.IsClosed,
            EffectiveCap = effectiveCap,
            IsOverride = true
        });
    }

    public async Task<Result> DeleteDayCapacityAsync(Guid hotelId, DateOnly date, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var entity = await SpaWriteDbContext.SpaDayCapacities.FirstOrDefaultAsync(c => c.HotelId == hotelId && c.Date == date, ct);
        if (entity != null)
        {
            SpaWriteDbContext.SpaDayCapacities.Remove(entity);
            await SpaWriteDbContext.SaveChangesAsync(ct);
        }
        return Result.Success();
    }

    public async Task<Result<SpaSettingsDto>> GetSpaSettingsAsync(Guid hotelId, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var settings = await SpaReadDbContext.SpaSettings.FirstOrDefaultAsync(s => s.HotelId == hotelId, ct);

        return Result<SpaSettingsDto>.Success(new SpaSettingsDto
        {
            DefaultMaxTherapists = settings?.DefaultMaxTherapists ?? SpaConstants.DefaultMaxTherapists,
            BookingLeadTimeHours = settings?.BookingLeadTimeHours ?? SpaConstants.BookingLeadTimeHours,
            CancellationWindowHours = settings?.CancellationWindowHours ?? SpaConstants.CancellationWindowHours
        });
    }

    public async Task<Result<SpaSettingsDto>> UpdateSpaSettingsAsync(Guid hotelId, UpdateSpaSettingsRequest request, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var settings = await SpaWriteDbContext.SpaSettings.FirstOrDefaultAsync(s => s.HotelId == hotelId, ct);

        if (settings == null)
        {
            settings = new SpaSettings
            {
                Id = Guid.NewGuid(),
                HotelId = hotelId,
                DefaultMaxTherapists = request.DefaultMaxTherapists ?? SpaConstants.DefaultMaxTherapists,
                BookingLeadTimeHours = request.BookingLeadTimeHours ?? SpaConstants.BookingLeadTimeHours,
                CancellationWindowHours = request.CancellationWindowHours ?? SpaConstants.CancellationWindowHours,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                CreatedBy = _ctx.UserId,
                UpdatedBy = _ctx.UserId,
                TenantId = _ctx.TenantId
            };
            await SpaWriteDbContext.SpaSettings.AddAsync(settings, ct);
        }
        else
        {
            // Partial update - only update provided fields
            if (request.DefaultMaxTherapists.HasValue)
            {
                if (request.DefaultMaxTherapists.Value < SpaConstants.MinMaxTherapists ||
                    request.DefaultMaxTherapists.Value > SpaConstants.MaxMaxTherapists)
                {
                    return Result<SpaSettingsDto>.BadRequest(
                        $"DefaultMaxTherapists must be between {SpaConstants.MinMaxTherapists} and {SpaConstants.MaxMaxTherapists}");
                }
                settings.DefaultMaxTherapists = request.DefaultMaxTherapists.Value;
            }

            if (request.BookingLeadTimeHours.HasValue)
            {
                if (request.BookingLeadTimeHours.Value < SpaConstants.MinBookingLeadTimeHours ||
                    request.BookingLeadTimeHours.Value > SpaConstants.MaxBookingLeadTimeHours)
                {
                    return Result<SpaSettingsDto>.BadRequest(
                        $"BookingLeadTimeHours must be between {SpaConstants.MinBookingLeadTimeHours} and {SpaConstants.MaxBookingLeadTimeHours}");
                }
                settings.BookingLeadTimeHours = request.BookingLeadTimeHours.Value;
            }

            if (request.CancellationWindowHours.HasValue)
            {
                if (request.CancellationWindowHours.Value < SpaConstants.MinCancellationWindowHours ||
                    request.CancellationWindowHours.Value > SpaConstants.MaxCancellationWindowHours)
                {
                    return Result<SpaSettingsDto>.BadRequest(
                        $"CancellationWindowHours must be between {SpaConstants.MinCancellationWindowHours} and {SpaConstants.MaxCancellationWindowHours}");
                }
                settings.CancellationWindowHours = request.CancellationWindowHours.Value;
            }

            settings.UpdatedAt = DateTime.UtcNow;
            settings.UpdatedBy = _ctx.UserId;
        }

        await SpaWriteDbContext.SaveChangesAsync(ct);

        return Result<SpaSettingsDto>.Success(new SpaSettingsDto
        {
            DefaultMaxTherapists = settings.DefaultMaxTherapists,
            BookingLeadTimeHours = settings.BookingLeadTimeHours,
            CancellationWindowHours = settings.CancellationWindowHours
        });
    }
}

