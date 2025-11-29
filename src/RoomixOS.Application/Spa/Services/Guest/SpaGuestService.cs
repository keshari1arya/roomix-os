using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Assets.Abstractions;
using RoomixOS.Application.Assets.Interfaces;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.GuestExperience.Abstractions;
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
using RoomixOS.Domain.Spa.Enums;

namespace RoomixOS.Application.Spa.Services.Guest;

/// <summary>
/// Service for guest-facing Spa operations (booking, availability, appointments)
/// </summary>
public sealed class SpaGuestService : SpaServiceBase, ISpaGuestService
{
    private readonly IAuthReadDbContext _authRead;
    private readonly IAssetService _assetService;
    private readonly IHotelsReadDbContext _hotelsRead;
    private readonly IGuestExperienceReadDbContext _guestRead;
    private readonly ICurrentUserContext _ctx;

    public SpaGuestService(
        ISpaReadDbContext read,
        ISpaWriteDbContext write,
        ISubscriptionService subscriptionService,
        ICurrentUserContext currentUserContext,
        IAuthReadDbContext authRead,
        IAssetService assetService,
        IHotelsReadDbContext hotelsRead,
        IGuestExperienceReadDbContext guestRead) : base(read, write, subscriptionService, currentUserContext)
    {
        _authRead = authRead ?? throw new ArgumentNullException(nameof(authRead));
        _assetService = assetService ?? throw new ArgumentNullException(nameof(assetService));
        _hotelsRead = hotelsRead ?? throw new ArgumentNullException(nameof(hotelsRead));
        _guestRead = guestRead ?? throw new ArgumentNullException(nameof(guestRead));
        _ctx = currentUserContext;
    }

    public async Task<Result<IReadOnlyList<TreatmentResponse>>> GetTreatmentsAsync(Guid hotelId, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var list = await SpaReadDbContext.SpaTreatments
            .Include(t => t.Variants)
            .Where(t => t.HotelId == hotelId && t.IsActive)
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

    public async Task<Result<IReadOnlyList<TimeSlotResponse>>> GetAvailabilityByDateAsync(Guid hotelId, DateOnly date, Guid? treatmentId = null, Guid? variantId = null, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        // Gate by guest stay window (if available)
        var guestForStay = await _guestRead.Guests.FirstOrDefaultAsync(g => g.Id == _ctx.UserId && g.HotelId == hotelId && g.IsCheckedIn, ct);
        if (guestForStay != null)
        {
            var requested = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc).Date;
            if (requested < guestForStay.CheckInDate.Date || requested >= guestForStay.CheckOutDate.Date)
            {
                return Result<IReadOnlyList<TimeSlotResponse>>.BadRequest("Date outside guest stay window");
            }
        }

        // Determine cap for the date using day-level capacity override or default
        var dayCapEntity = await SpaReadDbContext.SpaDayCapacities.FirstOrDefaultAsync(c => c.HotelId == hotelId && c.Date == date, ct);
        if (dayCapEntity?.IsClosed == true)
        {
            return Result<IReadOnlyList<TimeSlotResponse>>.Success(Array.Empty<TimeSlotResponse>());
        }

        // Get hotel timezone to convert local date boundaries to UTC
        var hotelTimeZone = await SpaTimeZoneHelper.GetHotelTimeZoneAsync(hotelId, _hotelsRead, ct);
        var (dayStart, dayEnd) = SpaTimeZoneHelper.ConvertDateToUtcDayBoundaries(date, hotelTimeZone);

        var existing = await SpaReadDbContext.SpaAppointments
            .Where(a => a.HotelId == hotelId && a.StartUtc >= dayStart && a.StartUtc < dayEnd && a.Status != AppointmentStatus.Cancelled)
            .Select(a => new { a.StartUtc, a.EndUtc })
            .ToListAsync(ct);

        // Load booking lead time
        var bookingLeadTime = await SpaSettingsHelper.GetBookingLeadTimeHoursAsync(hotelId, SpaReadDbContext, ct);

        // Align day start to next 15-minute boundary
        var alignedStart = SpaTimeAlignmentHelper.RoundUpToNextSlotBoundary(dayStart);
        var minBookingTime = DateTime.UtcNow.AddHours(bookingLeadTime);
        var windowStart = alignedStart > minBookingTime ? alignedStart : SpaTimeAlignmentHelper.RoundUpToNextSlotBoundary(minBookingTime);

        // Generate all start times at 15-minute boundaries (not filtered by treatment duration)
        var slots = new List<TimeSlotResponse>();
        var slotAlignmentStep = TimeSpan.FromMinutes(Domain.Spa.Constants.SpaConstants.SlotAlignmentMinutes);
        var cursor = windowStart;

        while (cursor < dayEnd)
        {
            // Skip slots too soon (use hotel booking lead time or default)
            if (cursor < minBookingTime)
            {
                cursor = cursor.Add(slotAlignmentStep);
                continue;
            }

            // Determine applicable cap: day override else hotel default
            int cap = await SpaSettingsHelper.GetEffectiveCapacityAsync(hotelId, date, SpaReadDbContext, ct);

            // Check availability for minimum slot duration (15 minutes) at this start time
            // The actual treatment duration will be validated during booking
            var minSlotEnd = cursor.AddMinutes(Domain.Spa.Constants.SpaConstants.SlotAlignmentMinutes);
            var concurrent = existing.Count(a => a.StartUtc < minSlotEnd && a.EndUtc > cursor);
            var availableSlots = cap - concurrent;

            if (availableSlots > 0)
            {
                // EndUtc is set to minimum slot duration for display purposes
                // Actual end time depends on the treatment duration selected during booking
                slots.Add(new TimeSlotResponse
                {
                    StartUtc = cursor,
                    EndUtc = minSlotEnd,
                    AvailableSlots = availableSlots,
                    TotalCapacity = cap
                });
            }

            // Move to next 15-minute boundary
            cursor = cursor.Add(slotAlignmentStep);
        }

        return Result<IReadOnlyList<TimeSlotResponse>>.Success(slots);
    }

    public async Task<Result<AppointmentResponse>> BookAppointmentAsync(Guid hotelId, BookAppointmentRequest request, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        // Enforce guest stay window (if available)
        var guestStay = await _guestRead.Guests.FirstOrDefaultAsync(g => g.Id == _ctx.UserId && g.HotelId == hotelId && g.IsCheckedIn, ct);
        if (guestStay != null)
        {
            if (request.DesiredStartUtc < guestStay.CheckInDate || request.DesiredStartUtc >= guestStay.CheckOutDate)
            {
                return Result<AppointmentResponse>.BadRequest("Booking outside guest stay window");
            }
        }
        var treatment = await SpaReadDbContext.SpaTreatments
             .Include(t => t.Variants)
             .FirstOrDefaultAsync(t => t.Id == request.TreatmentId && t.HotelId == hotelId && t.IsActive, ct);
        if (treatment == null)
        {
            return Result<AppointmentResponse>.NotFound("Treatment not found");
        }

        var start = request.DesiredStartUtc;
        
        // Validate variant if provided
        if (request.VariantId.HasValue)
        {
            var variant = treatment.Variants.FirstOrDefault(v => v.Id == request.VariantId.Value);
            if (variant == null)
            {
                return Result<AppointmentResponse>.NotFound("Treatment variant not found");
            }
        }
        
        int duration = SpaTreatmentHelper.GetTreatmentDuration(treatment, request.VariantId);

        // Validate that treatment duration is divisible by slot alignment (15 minutes)
        if (!SpaTimeAlignmentHelper.IsDurationAligned(duration))
        {
            return Result<AppointmentResponse>.BadRequest($"Treatment duration ({duration} minutes) must be divisible by {Domain.Spa.Constants.SpaConstants.SlotAlignmentMinutes} minutes.");
        }

        // Validate and align start time to 15-minute boundary
        var startUtc = start.Kind == DateTimeKind.Utc ? start : DateTime.SpecifyKind(start, DateTimeKind.Utc);
        
        if (!SpaTimeAlignmentHelper.IsAlignedToSlotBoundary(startUtc))
        {
            return Result<AppointmentResponse>.BadRequest($"Appointment start time must be aligned to {Domain.Spa.Constants.SpaConstants.SlotAlignmentMinutes}-minute boundaries (e.g., :00, :15, :30, :45).");
        }

        // Get hotel timezone to extract the correct date (hotel's local date, not UTC date)
        // This ensures early morning bookings (e.g., 4 AM IST = 22:30 UTC previous day) use the correct date
        var hotelTimeZone = await SpaTimeZoneHelper.GetHotelTimeZoneAsync(hotelId, _hotelsRead, ct);
        
        // Extract booking date in hotel's local timezone
        var startHotelLocal = TimeZoneInfo.ConvertTimeFromUtc(startUtc, hotelTimeZone);
        var bookingDate = DateOnly.FromDateTime(startHotelLocal);

        var end = startUtc.AddMinutes(duration);
        // Check day capacity override
        var dayCapEntity = await SpaReadDbContext.SpaDayCapacities.FirstOrDefaultAsync(c => c.HotelId == hotelId && c.Date == bookingDate, ct);
        if (dayCapEntity?.IsClosed == true)
        {
            return Result<AppointmentResponse>.BadRequest("Spa is closed for the selected date");
        }

        // Determine effective cap: day override else default
        int effectiveCap = await SpaSettingsHelper.GetEffectiveCapacityAsync(hotelId, bookingDate, SpaReadDbContext, ct);

        // Enforce time-slot-specific capacity: count concurrent appointments for THIS specific time slot only
        // An appointment is concurrent if it overlaps with the requested time slot (startUtc to endUtc)
        // Overlap formula: appointment.StartUtc < request.EndUtc && appointment.EndUtc > request.StartUtc
        int concurrent = await SpaReadDbContext.SpaAppointments.CountAsync(a =>
            a.HotelId == hotelId &&
            a.Status != AppointmentStatus.Cancelled &&
            a.StartUtc < end &&  // Appointment starts before requested slot ends
            a.EndUtc > start,     // Appointment ends after requested slot starts
            ct);

        if (concurrent >= effectiveCap)
        {
            return Result<AppointmentResponse>.BadRequest($"Time slot is full. Maximum {effectiveCap} concurrent appointments allowed for this time period.");
        }

        var appointment = new SpaAppointment
        {
            Id = Guid.NewGuid(),
            HotelId = treatment.HotelId,
            GuestSessionId = request.GuestSessionId,
            TreatmentId = request.TreatmentId,
            StartUtc = start,
            EndUtc = end,
            SessionDurationMinutes = duration,
            Status = AppointmentStatus.Pending,
            GenderPreference = request.GenderPreference,
            CustomizationNotes = request.CustomizationNotes,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = _ctx.UserId,
            UpdatedBy = _ctx.UserId,
            TenantId = _ctx.TenantId,
            CreatedByUserId = _ctx.UserId
        };

        await SpaWriteDbContext.SpaAppointments.AddAsync(appointment, ct);
        await SpaWriteDbContext.SaveChangesAsync(ct);

        // Load treatment and therapist names for response
        var treatmentName = treatment.Name;

        return Result<AppointmentResponse>.Created(appointment.ToDto(treatmentName, therapistName: string.Empty, guestName: string.Empty));
    }

    public async Task<Result> CancelAppointmentAsync(Guid hotelId, CancelAppointmentRequest request, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var appt = await SpaWriteDbContext.SpaAppointments.FirstOrDefaultAsync(a => a.Id == request.AppointmentId && a.HotelId == hotelId, ct);
        if (appt == null) return Result.NotFound("Appointment not found");
        if (appt.Status == AppointmentStatus.Completed || appt.Status == AppointmentStatus.Cancelled) return Result.BadRequest("Cannot cancel this appointment");
        // Enforce cancellation window (use hotel setting or default)
        var cancellationWindow = await SpaSettingsHelper.GetCancellationWindowHoursAsync(hotelId, SpaReadDbContext, ct);
        if (appt.StartUtc <= DateTime.UtcNow.AddHours(cancellationWindow)) return Result.BadRequest("Cancellation window passed");
        // Ownership enforcement for guests
        var isGuest = _ctx.HasRole("Guest");
        if (isGuest && appt.CreatedByUserId != _ctx.UserId)
            return Result.Forbidden("Cannot cancel another user's appointment");
        appt.Status = AppointmentStatus.Cancelled;
        appt.UpdatedAt = DateTime.UtcNow;
        appt.UpdatedBy = _ctx.UserId;
        await SpaWriteDbContext.SaveChangesAsync(ct);
        return Result.NoContent();
    }

    public async Task<Result<IReadOnlyList<AppointmentResponse>>> GetAppointmentsForCurrentGuestAsync(Guid hotelId, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var appointments = await SpaReadDbContext.SpaAppointments
            .Include(a => a.Treatment)
            .Include(a => a.Therapist)
            .Where(a => a.HotelId == hotelId && a.CreatedByUserId == _ctx.UserId)
            .OrderByDescending(a => a.StartUtc)
            .ToListAsync(ct);

        // Load related data for mapping
        var treatmentIds = appointments.Select(a => a.TreatmentId).Distinct().ToList();
        var treatments = await SpaReadDbContext.SpaTreatments.Where(t => treatmentIds.Contains(t.Id)).ToListAsync(ct);
        var treatmentMap = treatments.ToDictionary(t => t.Id);

        var therapistIds = appointments.Where(a => a.TherapistId.HasValue).Select(a => a.TherapistId!.Value).Distinct().ToList();
        var therapists = await SpaReadDbContext.Therapists.Where(t => therapistIds.Contains(t.Id)).ToListAsync(ct);
        var therapistUserIds = therapists.Select(t => t.UserId).Distinct().ToList();
        var users = await _authRead.Users.Where(u => therapistUserIds.Contains(u.Id)).ToListAsync(ct);
        var userMap = users.ToDictionary(u => u.Id);
        var therapistMap = therapists.ToDictionary(t => t.Id);

        var results = appointments.Select(a =>
        {
            var treatmentName = treatmentMap.TryGetValue(a.TreatmentId, out var t) ? t.Name : (a.Treatment?.Name ?? "");
            var therapistName = a.TherapistId.HasValue && therapistMap.TryGetValue(a.TherapistId.Value, out var th) && userMap.TryGetValue(th.UserId, out var u) ? u.FullName : "";
            return a.ToDto(treatmentName, therapistName, "");
        }).ToList();

        return Result<IReadOnlyList<AppointmentResponse>>.Success(results);
    }
}

