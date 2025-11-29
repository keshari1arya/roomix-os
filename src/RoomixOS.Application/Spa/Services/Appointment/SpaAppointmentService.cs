using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.Spa.Abstractions;
using RoomixOS.Application.Spa.Interfaces;
using RoomixOS.Application.Spa.Mappers;
using RoomixOS.Application.Spa.Request;
using RoomixOS.Application.Spa.Response;
using RoomixOS.Application.Spa.Services.Base;
using RoomixOS.Application.Spa.Helpers;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Spa.Entities;
using RoomixOS.Domain.Spa.Enums;
using RoomixOS.Application.Hotels.Abstractions;
using RoomixOS.Application.GuestExperience.Abstractions;
using RoomixOS.Domain.Spa.Constants;
using RoomixOS.Domain.GuestExperience.Enums;
using RoomixOS.Application.Notifications.Abstractions;
using RoomixOS.Domain.Notifications.Entities;
using System.Text.Json;
using System.Linq;

namespace RoomixOS.Application.Spa.Services.Appointment;

/// <summary>
/// Service for managing Spa appointments (assignments, updates, ratings)
/// </summary>
public sealed class SpaAppointmentService : SpaServiceBase, ISpaAppointmentService
{
    private readonly IAuthReadDbContext _authRead;
    private readonly ICurrentUserContext _ctx;
    private readonly IHotelsReadDbContext _hotelsRead;
    private readonly IGuestExperienceReadDbContext _guestRead;
    private readonly INotificationWriteDbContext _notificationWrite;

    public SpaAppointmentService(
        ISpaReadDbContext read,
        ISpaWriteDbContext write,
        ISubscriptionService subscriptionService,
        ICurrentUserContext currentUserContext,
        IAuthReadDbContext authRead,
        IHotelsReadDbContext hotelsRead,
        IGuestExperienceReadDbContext guestRead,
        INotificationWriteDbContext notificationWrite) : base(read, write, subscriptionService, currentUserContext)
    {
        _authRead = authRead ?? throw new ArgumentNullException(nameof(authRead));
        _ctx = currentUserContext ?? throw new ArgumentNullException(nameof(currentUserContext));
        _hotelsRead = hotelsRead ?? throw new ArgumentNullException(nameof(hotelsRead));
        _guestRead = guestRead ?? throw new ArgumentNullException(nameof(guestRead));
        _notificationWrite = notificationWrite ?? throw new ArgumentNullException(nameof(notificationWrite));
    }

    public async Task<Result<AppointmentResponse>> UpdateAppointmentAsync(Guid hotelId, Guid appointmentId, UpdateAppointmentRequest request, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var appointment = await SpaWriteDbContext.SpaAppointments
            .Include(a => a.Treatment)
            .FirstOrDefaultAsync(a => a.Id == appointmentId && a.HotelId == hotelId, ct);

        if (appointment == null) return Result<AppointmentResponse>.NotFound("Appointment not found");

        // Enforce cancellation window (use hotel setting or default)
        var cancellationWindow = await SpaSettingsHelper.GetCancellationWindowHoursAsync(hotelId, SpaReadDbContext, ct);
        if (appointment.StartUtc <= DateTime.UtcNow.AddHours(cancellationWindow))
            return Result<AppointmentResponse>.BadRequest("Appointment cannot be modified within cancellation window");

        // Validate minimum session duration if changing time
        if (request.StartUtc != appointment.StartUtc)
        {
            var duration = (appointment.EndUtc - appointment.StartUtc).TotalMinutes;
            if (duration < SpaConstants.MinSessionDurationMinutes)
                return Result<AppointmentResponse>.BadRequest($"Session duration must be at least {SpaConstants.MinSessionDurationMinutes} minutes");
            
            // Validate that start time is aligned to 15-minute boundary
            var newStartUtc = request.StartUtc.Kind == DateTimeKind.Utc 
                ? request.StartUtc 
                : DateTime.SpecifyKind(request.StartUtc, DateTimeKind.Utc);
            
            if (!SpaTimeAlignmentHelper.IsAlignedToSlotBoundary(newStartUtc))
            {
                return Result<AppointmentResponse>.BadRequest($"Appointment start time must be aligned to {SpaConstants.SlotAlignmentMinutes}-minute boundaries (e.g., :00, :15, :30, :45).");
            }
        }

        var originalStart = appointment.StartUtc;
        var originalEnd = appointment.EndUtc;

        var newStart = request.StartUtc.Kind == DateTimeKind.Utc 
            ? request.StartUtc 
            : DateTime.SpecifyKind(request.StartUtc, DateTimeKind.Utc);
        appointment.StartUtc = newStart;
        if (request.TherapistId.HasValue)
            appointment.TherapistId = request.TherapistId.Value;

        if (request.CustomizationNotes != null)
            appointment.CustomizationNotes = request.CustomizationNotes;

        // Recalculate end time based on treatment duration
        var treatment = appointment.Treatment ?? await SpaReadDbContext.SpaTreatments.FirstOrDefaultAsync(t => t.Id == appointment.TreatmentId, ct);
        if (treatment != null)
        {
            // Validate treatment duration doesn't exceed maximum slot duration
            if (treatment.DurationMinutes > SpaConstants.MaxSlotDurationMinutes)
            {
                return Result<AppointmentResponse>.BadRequest($"Treatment duration ({treatment.DurationMinutes} minutes) exceeds maximum allowed slot duration ({SpaConstants.MaxSlotDurationMinutes} minutes).");
            }
            
            appointment.EndUtc = appointment.StartUtc.AddMinutes(treatment.DurationMinutes);
            appointment.SessionDurationMinutes = treatment.DurationMinutes;
        }

        // Validate therapist availability if changed
        if (request.TherapistId.HasValue && request.TherapistId.Value != appointment.TherapistId)
        {
            var therapist = await SpaReadDbContext.Therapists.FirstOrDefaultAsync(t => t.Id == request.TherapistId.Value && t.IsActive, ct);
            if (therapist == null) return Result<AppointmentResponse>.NotFound("Therapist not found");

            bool overlap = await SpaReadDbContext.SpaAppointments.AnyAsync(a =>
                a.TherapistId == therapist.Id &&
                a.Id != appointmentId &&
                a.Status != AppointmentStatus.Cancelled &&
                a.StartUtc < appointment.EndUtc && a.EndUtc > appointment.StartUtc, ct);

            if (overlap)
                return Result<AppointmentResponse>.Conflict("Therapist not available at requested time");
        }

        appointment.UpdatedAt = DateTime.UtcNow;
        appointment.UpdatedBy = _ctx.UserId;

        await SpaWriteDbContext.SaveChangesAsync(ct);

        // Load full appointment with related data for response
        var updatedAppointment = await SpaReadDbContext.SpaAppointments
            .Include(a => a.Treatment)
            .Include(a => a.Therapist)
            .FirstOrDefaultAsync(a => a.Id == appointmentId, ct);

        if (updatedAppointment == null)
            return Result<AppointmentResponse>.NotFound("Appointment not found after update");

        var treatmentName = updatedAppointment.Treatment?.Name ?? "";
        var updatedTherapist = await SpaReadDbContext.Therapists.FirstOrDefaultAsync(t => t.Id == updatedAppointment.TherapistId, ct);
        var therapistName = "";
        if (updatedTherapist != null)
        {
            var user = await _authRead.Users.FirstOrDefaultAsync(u => u.Id == updatedTherapist.UserId, ct);
            therapistName = user?.FullName ?? "";
        }

        return Result<AppointmentResponse>.Success(updatedAppointment.ToDto(treatmentName, therapistName, ""));
    }

    public async Task<Result> RateAppointmentAsync(Guid hotelId, RateAppointmentRequest request, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var appointment = await SpaWriteDbContext.SpaAppointments.FirstOrDefaultAsync(a => a.Id == request.AppointmentId && a.HotelId == hotelId, ct);
        if (appointment == null) return Result.NotFound("Appointment not found");

        if (appointment.Status != AppointmentStatus.Completed)
            return Result.BadRequest("Can only rate completed appointments");

        if (appointment.Rating.HasValue)
            return Result.Conflict("Appointment has already been rated");

        appointment.Rating = request.Rating;
        appointment.Review = request.Review;
        appointment.RatedAt = DateTime.UtcNow;
        appointment.UpdatedAt = DateTime.UtcNow;
        appointment.UpdatedBy = _ctx.UserId;

        await SpaWriteDbContext.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<AppointmentResponse>>> GetMyAppointmentsAsync(Guid hotelId, DateTime? dateFrom, DateTime? dateTo, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        // Get current user's therapist profile for this hotel
        var therapist = await SpaReadDbContext.Therapists.FirstOrDefaultAsync(t => t.UserId == _ctx.UserId && t.HotelId == hotelId && t.IsActive, ct);
        if (therapist == null) return Result<IReadOnlyList<AppointmentResponse>>.Forbidden("User is not an active therapist for this hotel");

        var query = SpaReadDbContext.SpaAppointments
            .Include(a => a.Treatment)
            .Include(a => a.Therapist)
            .Where(a => a.HotelId == hotelId && a.TherapistId == therapist.Id);

        if (dateFrom.HasValue)
            query = query.Where(a => a.StartUtc >= dateFrom.Value);

        if (dateTo.HasValue)
            query = query.Where(a => a.StartUtc <= dateTo.Value);

        var appointments = await query.OrderBy(a => a.StartUtc).ToListAsync(ct);

        // Load related data for mapping
        var treatmentIds = appointments.Select(a => a.TreatmentId).Distinct().ToList();
        var treatments = await SpaReadDbContext.SpaTreatments.Where(t => treatmentIds.Contains(t.Id)).ToListAsync(ct);
        var treatmentMap = treatments.ToDictionary(t => t.Id);

        var userIds = appointments.Where(a => a.TherapistId.HasValue).Select(a => a.TherapistId!.Value).Distinct().ToList();
        var therapists = await SpaReadDbContext.Therapists.Where(t => userIds.Contains(t.Id)).ToListAsync(ct);
        var therapistUserIds = therapists.Select(t => t.UserId).Distinct().ToList();
        var users = await _authRead.Users.Where(u => therapistUserIds.Contains(u.Id)).ToListAsync(ct);
        var userMap = users.ToDictionary(u => u.Id);
        var therapistMap = therapists.ToDictionary(t => t.Id);

        var results = appointments.Select(a =>
        {
            var treatmentName = treatmentMap.TryGetValue(a.TreatmentId, out var t) ? t.Name : "";
            var therapistName = a.TherapistId.HasValue && therapistMap.TryGetValue(a.TherapistId.Value, out var th) && userMap.TryGetValue(th.UserId, out var u) ? u.FullName : "";
            return a.ToDto(treatmentName, therapistName, "");
        }).ToList();

        return Result<IReadOnlyList<AppointmentResponse>>.Success(results);
    }

    public async Task<Result<IReadOnlyList<AppointmentResponse>>> GetDashboardAppointmentsAsync(Guid hotelId, GetAppointmentsRequest request, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var query = SpaReadDbContext.SpaAppointments
            .Include(a => a.Treatment)
            .Include(a => a.Therapist)
            .Where(a => a.HotelId == hotelId)
            .AsQueryable();

        // Default to today if no date range provided
        if (!request.DateFrom.HasValue && !request.DateTo.HasValue)
        {
            var today = DateTime.UtcNow.Date;
            query = query.Where(a => a.StartUtc.Date == today);
        }
        else
        {
            if (request.DateFrom.HasValue)
                query = query.Where(a => a.StartUtc >= request.DateFrom.Value);

            if (request.DateTo.HasValue)
                query = query.Where(a => a.StartUtc <= request.DateTo.Value);
        }

        if (request.Status.HasValue)
            query = query.Where(a => a.Status == request.Status.Value);

        if (request.TherapistId.HasValue)
            query = query.Where(a => a.TherapistId == request.TherapistId.Value);

        if (request.MyAppointmentsOnly)
        {
            var therapist = await SpaReadDbContext.Therapists.FirstOrDefaultAsync(t => t.UserId == _ctx.UserId && t.IsActive, ct);
            if (therapist != null)
                query = query.Where(a => a.TherapistId == therapist.Id);
        }

        var appointments = await query.OrderBy(a => a.StartUtc).ToListAsync(ct);

        // Load related data
        var treatmentIds = appointments.Select(a => a.TreatmentId).Distinct().ToList();
        var treatments = await SpaReadDbContext.SpaTreatments.Where(t => treatmentIds.Contains(t.Id)).ToListAsync(ct);
        var treatmentMap = treatments.ToDictionary(t => t.Id);

        var therapistIds2 = appointments.Where(a => a.TherapistId.HasValue).Select(a => a.TherapistId!.Value).Distinct().ToList();
        var therapists = await SpaReadDbContext.Therapists.Where(t => therapistIds2.Contains(t.Id)).ToListAsync(ct);
        var therapistUserIds = therapists.Select(t => t.UserId).Distinct().ToList();
        var users = await _authRead.Users.Where(u => therapistUserIds.Contains(u.Id)).ToListAsync(ct);
        var userMap = users.ToDictionary(u => u.Id);
        var therapistMap = therapists.ToDictionary(t => t.Id);

        var results = appointments.Select(a =>
        {
            var treatmentName = treatmentMap.TryGetValue(a.TreatmentId, out var t) ? t.Name : "";
            var therapistName = a.TherapistId.HasValue && therapistMap.TryGetValue(a.TherapistId.Value, out var th) && userMap.TryGetValue(th.UserId, out var u) ? u.FullName : "";
            return a.ToDto(treatmentName, therapistName, "");
        }).ToList();

        return Result<IReadOnlyList<AppointmentResponse>>.Success(results);
    }

    public async Task<Result<IReadOnlyList<AppointmentResponse>>> GetAvailableAppointmentsAsync(Guid hotelId, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        // Get appointments that are not assigned to any therapist (or specifically available)
        // For now, return appointments with no assigned therapist (Pending status, no AssignedBy)
        var query = SpaReadDbContext.SpaAppointments
            .Include(a => a.Treatment)
            .Include(a => a.Therapist)
            .Where(a => a.Status == AppointmentStatus.Pending &&
                       a.HotelId == hotelId &&
                       !a.AssignedBy.HasValue &&
                       a.StartUtc >= DateTime.UtcNow);

        var appointments = await query.OrderBy(a => a.StartUtc).ToListAsync(ct);

        // Load related data
        var treatmentIds = appointments.Select(a => a.TreatmentId).Distinct().ToList();
        var treatments = await SpaReadDbContext.SpaTreatments.Where(t => treatmentIds.Contains(t.Id)).ToListAsync(ct);
        var treatmentMap = treatments.ToDictionary(t => t.Id);

        var therapistIds3 = appointments.Where(a => a.TherapistId.HasValue).Select(a => a.TherapistId!.Value).Distinct().ToList();
        var therapists = await SpaReadDbContext.Therapists.Where(t => therapistIds3.Contains(t.Id)).ToListAsync(ct);
        var therapistUserIds = therapists.Select(t => t.UserId).Distinct().ToList();
        var users = await _authRead.Users.Where(u => therapistUserIds.Contains(u.Id)).ToListAsync(ct);
        var userMap = users.ToDictionary(u => u.Id);
        var therapistMap = therapists.ToDictionary(t => t.Id);

        var results = appointments.Select(a =>
        {
            var treatmentName = treatmentMap.TryGetValue(a.TreatmentId, out var t) ? t.Name : "";
            var therapistName = a.TherapistId.HasValue && therapistMap.TryGetValue(a.TherapistId.Value, out var th) && userMap.TryGetValue(th.UserId, out var u) ? u.FullName : "";
            return a.ToDto(treatmentName, therapistName, "");
        }).ToList();

        return Result<IReadOnlyList<AppointmentResponse>>.Success(results);
    }

    public async Task<Result<IReadOnlyList<TimeSlotResponse>>> GetInstantAvailabilityAsync(
        Guid hotelId,
        Guid treatmentId,
        DateOnly date,
        Guid? therapistId,
        Guid? variantId,
        CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var treatment = await SpaReadDbContext.SpaTreatments
            .Include(t => t.Variants)
            .FirstOrDefaultAsync(t => t.Id == treatmentId && t.HotelId == hotelId && t.IsActive, ct);

        if (treatment == null)
        {
            return Result<IReadOnlyList<TimeSlotResponse>>.NotFound("Treatment not found");
        }

        var dayCapacity = await SpaReadDbContext.SpaDayCapacities
            .FirstOrDefaultAsync(c => c.HotelId == hotelId && c.Date == date, ct);
        if (dayCapacity?.IsClosed == true)
        {
            return Result<IReadOnlyList<TimeSlotResponse>>.Success(Array.Empty<TimeSlotResponse>());
        }

        var hotelTimeZone = await SpaTimeZoneHelper.GetHotelTimeZoneAsync(hotelId, _hotelsRead, ct);
        var (dayStartUtc, dayEndUtc) = SpaTimeZoneHelper.ConvertDateToUtcDayBoundaries(date, hotelTimeZone);
        var bookingLeadTime = await SpaSettingsHelper.GetBookingLeadTimeHoursAsync(hotelId, SpaReadDbContext, ct);
        var effectiveCap = await SpaSettingsHelper.GetEffectiveCapacityAsync(hotelId, date, SpaReadDbContext, ct);

        var appointments = await SpaReadDbContext.SpaAppointments
            .Where(a => a.HotelId == hotelId &&
                        a.Status != AppointmentStatus.Cancelled &&
                        a.StartUtc < dayEndUtc &&
                        a.EndUtc > dayStartUtc)
            .Select(a => new { a.StartUtc, a.EndUtc, a.TherapistId })
            .ToListAsync(ct);

        DateTime windowStart = dayStartUtc;
        DateTime windowEnd = dayEndUtc;
        Therapist? therapist = null;

        if (therapistId.HasValue)
        {
            therapist = await SpaReadDbContext.Therapists
                .FirstOrDefaultAsync(t => t.Id == therapistId.Value && t.HotelId == hotelId && t.IsActive, ct);

            if (therapist == null)
            {
                return Result<IReadOnlyList<TimeSlotResponse>>.NotFound("Therapist not found");
            }

            var schedule = await SpaReadDbContext.TherapistSchedules
                .FirstOrDefaultAsync(s => s.TherapistId == therapistId.Value && s.DayOfWeek == date.DayOfWeek, ct);

            if (schedule == null)
            {
                return Result<IReadOnlyList<TimeSlotResponse>>.Success(Array.Empty<TimeSlotResponse>());
            }

            var scheduleStart = date.ToDateTime(schedule.StartTimeUtc, DateTimeKind.Utc);
            var scheduleEnd = date.ToDateTime(schedule.EndTimeUtc, DateTimeKind.Utc);
            if (scheduleEnd <= scheduleStart)
            {
                return Result<IReadOnlyList<TimeSlotResponse>>.Success(Array.Empty<TimeSlotResponse>());
            }

            windowStart = scheduleStart < dayStartUtc ? dayStartUtc : scheduleStart;
            windowEnd = scheduleEnd > dayEndUtc ? dayEndUtc : scheduleEnd;
        }

        // Align window start to next 15-minute boundary
        var alignedWindowStart = SpaTimeAlignmentHelper.RoundUpToNextSlotBoundary(windowStart);
        var minBookingTime = DateTime.UtcNow.AddHours(bookingLeadTime);
        var actualWindowStart = alignedWindowStart > minBookingTime ? alignedWindowStart : SpaTimeAlignmentHelper.RoundUpToNextSlotBoundary(minBookingTime);

        // Generate all start times at 15-minute boundaries (not filtered by treatment duration)
        var slots = new List<TimeSlotResponse>();
        var slotAlignmentStep = TimeSpan.FromMinutes(SpaConstants.SlotAlignmentMinutes);
        var cursor = actualWindowStart;

        while (cursor < windowEnd)
        {
            if (cursor < minBookingTime)
            {
                cursor = cursor.Add(slotAlignmentStep);
                continue;
            }

            // Check availability for minimum slot duration (15 minutes) at this start time
            var minSlotEnd = cursor.AddMinutes(SpaConstants.SlotAlignmentMinutes);
            var concurrent = appointments.Count(a => a.StartUtc < minSlotEnd && a.EndUtc > cursor);
            var available = effectiveCap - concurrent;
            
            if (available <= 0)
            {
                cursor = cursor.Add(slotAlignmentStep);
                continue;
            }

            if (therapistId.HasValue)
            {
                // Check if therapist has any conflict at this start time (minimum 15-minute window)
                var therapistConflict = appointments.Any(a =>
                    a.TherapistId == therapistId &&
                    a.StartUtc < minSlotEnd &&
                    a.EndUtc > cursor);

                if (therapistConflict)
                {
                    cursor = cursor.Add(slotAlignmentStep);
                    continue;
                }

                slots.Add(new TimeSlotResponse
                {
                    StartUtc = cursor,
                    EndUtc = minSlotEnd,
                    AvailableSlots = 1,
                    TotalCapacity = 1
                });
            }
            else
            {
                slots.Add(new TimeSlotResponse
                {
                    StartUtc = cursor,
                    EndUtc = minSlotEnd,
                    AvailableSlots = available,
                    TotalCapacity = effectiveCap
                });
            }

            // Move to next 15-minute boundary
            cursor = cursor.Add(slotAlignmentStep);
        }

        return Result<IReadOnlyList<TimeSlotResponse>>.Success(slots);
    }

    public async Task<Result<AppointmentResponse>> CreateInstantAppointmentAsync(
        Guid hotelId,
        InstantBookAppointmentRequest request,
        CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        if (!_ctx.HasAnyRole(
                RoleNames.SpaCoordinatorReception,
                RoleNames.SpaManager,
                RoleNames.HotelManager,
                RoleNames.TenantAdmin,
                RoleNames.SystemAdministrator))
        {
            return Result<AppointmentResponse>.Forbidden("Not authorized to create instant bookings.");
        }

        var validator = new InstantBookAppointmentRequestValidator();
        var validation = validator.Validate(request);
        if (!validation.IsValid)
        {
            return Result<AppointmentResponse>.ValidationFailure(
                validation.Errors.Select(e => e.ErrorMessage).ToList());
        }

        var treatment = await SpaReadDbContext.SpaTreatments
            .Include(t => t.Variants)
            .FirstOrDefaultAsync(t => t.Id == request.TreatmentId && t.HotelId == hotelId && t.IsActive, ct);

        if (treatment == null)
        {
            return Result<AppointmentResponse>.NotFound("Treatment not found");
        }

        Therapist? therapist = null;
        if (request.TherapistId.HasValue)
        {
            therapist = await SpaReadDbContext.Therapists
                .FirstOrDefaultAsync(t => t.Id == request.TherapistId.Value && t.HotelId == hotelId && t.IsActive, ct);

            if (therapist == null)
            {
                return Result<AppointmentResponse>.NotFound("Therapist not found");
            }
        }

        var startUtc = request.StartUtc.Kind == DateTimeKind.Utc
            ? request.StartUtc
            : DateTime.SpecifyKind(request.StartUtc, DateTimeKind.Utc);

        var treatmentDuration = SpaTreatmentHelper.GetTreatmentDuration(treatment, request.VariantId);
        
        // Validate that treatment duration is divisible by slot alignment (15 minutes)
        if (!SpaTimeAlignmentHelper.IsDurationAligned(treatmentDuration))
        {
            return Result<AppointmentResponse>.BadRequest($"Treatment duration ({treatmentDuration} minutes) must be divisible by {SpaConstants.SlotAlignmentMinutes} minutes.");
        }

        // Validate that treatment duration doesn't exceed maximum slot duration
        if (treatmentDuration > SpaConstants.MaxSlotDurationMinutes)
        {
            return Result<AppointmentResponse>.BadRequest($"Treatment duration ({treatmentDuration} minutes) exceeds maximum allowed slot duration ({SpaConstants.MaxSlotDurationMinutes} minutes).");
        }

        // Validate and align start time to 15-minute boundary
        if (!SpaTimeAlignmentHelper.IsAlignedToSlotBoundary(startUtc))
        {
            return Result<AppointmentResponse>.BadRequest($"Appointment start time must be aligned to {SpaConstants.SlotAlignmentMinutes}-minute boundaries (e.g., :00, :15, :30, :45).");
        }

        var endUtc = startUtc.AddMinutes(treatmentDuration);

        var bookingLeadTime = await SpaSettingsHelper.GetBookingLeadTimeHoursAsync(hotelId, SpaReadDbContext, ct);
        if (startUtc < DateTime.UtcNow.AddHours(bookingLeadTime))
        {
            return Result<AppointmentResponse>.BadRequest($"Start time must be at least {bookingLeadTime} hours from now.");
        }

        var hotelTimeZone = await SpaTimeZoneHelper.GetHotelTimeZoneAsync(hotelId, _hotelsRead, ct);
        var bookingLocal = TimeZoneInfo.ConvertTimeFromUtc(startUtc, hotelTimeZone);
        var bookingDate = DateOnly.FromDateTime(bookingLocal);

        var dayCapacity = await SpaReadDbContext.SpaDayCapacities
            .FirstOrDefaultAsync(c => c.HotelId == hotelId && c.Date == bookingDate, ct);
        if (dayCapacity?.IsClosed == true)
        {
            return Result<AppointmentResponse>.BadRequest("Spa is closed for the selected date.");
        }

        var effectiveCap = await SpaSettingsHelper.GetEffectiveCapacityAsync(hotelId, bookingDate, SpaReadDbContext, ct);
        var concurrent = await SpaReadDbContext.SpaAppointments.CountAsync(a =>
            a.HotelId == hotelId &&
            a.Status != AppointmentStatus.Cancelled &&
            a.StartUtc < endUtc &&
            a.EndUtc > startUtc, ct);

        if (concurrent >= effectiveCap)
        {
            return Result<AppointmentResponse>.Conflict("The selected time slot is full.");
        }

        if (therapist != null)
        {
            var schedule = await SpaReadDbContext.TherapistSchedules
                .FirstOrDefaultAsync(s => s.TherapistId == therapist.Id && s.DayOfWeek == bookingDate.DayOfWeek, ct);

            if (schedule == null)
            {
                return Result<AppointmentResponse>.BadRequest("Therapist is not scheduled for the selected day.");
            }

            var scheduleStart = bookingDate.ToDateTime(schedule.StartTimeUtc, DateTimeKind.Utc);
            var scheduleEnd = bookingDate.ToDateTime(schedule.EndTimeUtc, DateTimeKind.Utc);
            if (startUtc < scheduleStart || endUtc > scheduleEnd)
            {
                return Result<AppointmentResponse>.BadRequest("Therapist is not available at the selected time.");
            }

            var therapistConflict = await SpaReadDbContext.SpaAppointments.AnyAsync(a =>
                a.HotelId == hotelId &&
                a.TherapistId == therapist.Id &&
                a.Status != AppointmentStatus.Cancelled &&
                a.StartUtc < endUtc &&
                a.EndUtc > startUtc, ct);

            if (therapistConflict)
            {
                return Result<AppointmentResponse>.Conflict("Therapist already has an appointment in that slot.");
            }
        }

        Guid? guestSessionId = null;
        string? guestName = request.GuestName;
        string? guestPhone = request.GuestPhone;
        string? guestEmail = request.GuestEmail;
        string? roomNumber = null;
        bool isWalkIn = !request.RoomId.HasValue;

        if (request.RoomId.HasValue)
        {
            var guest = await _guestRead.Guests
                .FirstOrDefaultAsync(g => g.HotelId == hotelId && g.RoomId == request.RoomId.Value && g.IsCheckedIn, ct);

            if (guest == null)
            {
                return Result<AppointmentResponse>.NotFound("No checked-in guest found for the selected room.");
            }

            roomNumber = guest.RoomNumber;

            if (string.IsNullOrWhiteSpace(guestName))
            {
                var composed = $"{guest.FirstName} {guest.LastName}".Trim();
                guestName = string.IsNullOrWhiteSpace(composed) ? $"Guest - Room {guest.RoomNumber}" : composed;
            }

            guestPhone ??= guest.PhoneNumber;
            guestEmail ??= guest.Email;

            var session = await _guestRead.GuestLoginSessions
                .Where(s => s.GuestId == guest.Id &&
                            s.RoomId == guest.RoomId &&
                            s.HotelId == hotelId &&
                            s.Status == SessionStatus.Active &&
                            !s.IsTerminated)
                .OrderByDescending(s => s.LastAccessedAt)
                .FirstOrDefaultAsync(ct);

            if (session != null)
            {
                guestSessionId = session.Id;
            }

            isWalkIn = false;
        }

        var appointment = new SpaAppointment
        {
            Id = Guid.NewGuid(),
            HotelId = hotelId,
            GuestSessionId = guestSessionId,
            RoomId = request.RoomId,
            RoomNumber = roomNumber,
            GuestName = guestName,
            GuestPhone = guestPhone,
            GuestEmail = guestEmail,
            IsWalkIn = isWalkIn,
            TreatmentId = treatment.Id,
            TherapistId = therapist?.Id,
            StartUtc = startUtc,
            EndUtc = endUtc,
            SessionDurationMinutes = treatmentDuration,
            Status = request.TherapistId.HasValue ? AppointmentStatus.Accepted : AppointmentStatus.Pending,
            GenderPreference = GenderPreference.NoPreference,
            CustomizationNotes = request.CustomizationNotes,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = _ctx.UserId,
            UpdatedBy = _ctx.UserId,
            CreatedByUserId = _ctx.UserId,
            TenantId = _ctx.TenantId
        };

        await SpaWriteDbContext.SpaAppointments.AddAsync(appointment, ct);

        await CreateNotificationsAsync(
            appointment,
            treatment.Name,
            therapist,
            request.NotifyGuest,
            ct);

        await SpaWriteDbContext.SaveChangesAsync(ct);

        var createdAppointment = await SpaReadDbContext.SpaAppointments
            .Include(a => a.Treatment)
            .Include(a => a.Therapist)
            .FirstOrDefaultAsync(a => a.Id == appointment.Id, ct);

        if (createdAppointment == null)
        {
            return Result<AppointmentResponse>.Failure("Appointment created but could not be loaded for response.");
        }

        var therapistName = string.Empty;
        if (therapist != null)
        {
            var therapistUser = await _authRead.Users.FirstOrDefaultAsync(u => u.Id == therapist.UserId, ct);
            therapistName = therapistUser?.FullName ?? string.Empty;
        }

        return Result<AppointmentResponse>.Created(
            createdAppointment.ToDto(createdAppointment.Treatment?.Name ?? treatment.Name, therapistName, createdAppointment.GuestName ?? string.Empty));
    }

    public async Task<Result> AssignAppointmentsAsync(Guid hotelId, AssignAppointmentsRequest request, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        // Check if user has Manager role
        var hasManagerRole = _ctx.HasAnyRole(RoleNames.SpaManager, RoleNames.HotelManager, RoleNames.TenantAdmin, RoleNames.SystemAdministrator);

        Therapist? targetTherapist;

        if (hasManagerRole)
        {
            // Manager assignment: TherapistId is required
            if (!request.TherapistId.HasValue)
            {
                return Result.BadRequest("Therapist ID is required for manager assignments");
            }

            // Validate the specified therapist exists and is active for this hotel
            targetTherapist = await SpaReadDbContext.Therapists.FirstOrDefaultAsync(
                t => t.Id == request.TherapistId.Value && t.HotelId == hotelId && t.IsActive, ct);

            if (targetTherapist == null)
            {
                return Result.NotFound("The specified therapist not found or is not active for this hotel");
            }
        }
        else
        {
            // Therapist self-assignment: TherapistId must be null
            if (request.TherapistId.HasValue)
            {
                return Result.Forbidden("Therapists can only assign appointments to themselves. TherapistId must be null.");
            }

            // Verify user is a therapist for this hotel
            targetTherapist = await SpaReadDbContext.Therapists.FirstOrDefaultAsync(
                t => t.UserId == _ctx.UserId && t.HotelId == hotelId && t.IsActive, ct);

            if (targetTherapist == null)
            {
                return Result.Forbidden("User is not an active therapist for this hotel");
            }

            // Check if user has Therapist role
            var hasTherapistRole = await _authRead.UserRoles
                .AnyAsync(ur => ur.UserId == _ctx.UserId &&
                               ur.Role != null &&
                               (ur.Role.Name == RoleNames.SpaTherapist || ur.Role.Name == RoleNames.SpaStaff), ct);

            if (!hasTherapistRole)
            {
                return Result.Forbidden("User must have Therapist role to assign appointments");
            }
        }

        var appointments = await SpaWriteDbContext.SpaAppointments
            .Where(a => a.HotelId == hotelId && request.AppointmentIds.Contains(a.Id) && a.Status != AppointmentStatus.Cancelled)
            .ToListAsync(ct);

        if (appointments.Count != request.AppointmentIds.Count)
        {
            return Result.NotFound("One or more appointments not found");
        }

        foreach (var appointment in appointments)
        {
            // Check if target therapist can take this appointment (no overlap with existing appointments)
            bool overlap = await SpaReadDbContext.SpaAppointments.AnyAsync(a =>
                a.TherapistId == targetTherapist.Id &&
                a.Id != appointment.Id &&
                a.Status != AppointmentStatus.Cancelled &&
                a.StartUtc < appointment.EndUtc && a.EndUtc > appointment.StartUtc, ct);

            if (overlap)
            {
                return Result.Conflict($"Appointment {appointment.Id} conflicts with therapist's existing schedule");
            }

            appointment.TherapistId = targetTherapist.Id;
            appointment.AssignedBy = _ctx.UserId;
            appointment.AssignedAt = DateTime.UtcNow;
            appointment.UpdatedAt = DateTime.UtcNow;
            appointment.UpdatedBy = _ctx.UserId;

            // Create assignment record
            var assignment = new SpaAppointmentAssignment
            {
                Id = Guid.NewGuid(),
                AppointmentId = appointment.Id,
                TherapistId = targetTherapist.Id,
                AssignedByUserId = _ctx.UserId,
                AssignedAt = DateTime.UtcNow,
                Status = "Active",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                CreatedBy = _ctx.UserId,
                UpdatedBy = _ctx.UserId,
                TenantId = _ctx.TenantId
            };

            await SpaWriteDbContext.SpaAppointmentAssignments.AddAsync(assignment, ct);
        }

        await SpaWriteDbContext.SaveChangesAsync(ct);
        return Result.Success();
    }

    private async Task CreateNotificationsAsync(
        SpaAppointment appointment,
        string treatmentName,
        Therapist? therapist,
        bool notifyGuest,
        CancellationToken ct)
    {
        var hotelTimeZone = await SpaTimeZoneHelper.GetHotelTimeZoneAsync(appointment.HotelId, _hotelsRead, ct);
        var startLocal = TimeZoneInfo.ConvertTimeFromUtc(appointment.StartUtc, hotelTimeZone);

        var metadata = new
        {
            appointment.Id,
            appointment.HotelId,
            appointment.RoomId,
            appointment.RoomNumber,
            appointment.StartUtc,
            appointment.EndUtc,
            appointment.TherapistId,
            appointment.IsWalkIn
        };
        var metadataJson = JsonSerializer.Serialize(metadata);

        if (therapist != null)
        {
            var therapistUser = await _authRead.Users
                .FirstOrDefaultAsync(u => u.Id == therapist.UserId && u.IsActive, ct);

            if (therapistUser != null)
            {
                await CreateNotificationAsync(
                    appointment,
                    therapistUser.Id,
                    null,
                    "New spa appointment",
                    $"You have a {treatmentName} appointment at {startLocal:MMM d, HH:mm}.",
                    metadataJson,
                    ct);
            }
        }

        var staffRoles = new[]
        {
            RoleNames.SpaCoordinatorReception,
            RoleNames.SpaManager,
            RoleNames.HotelManager
        };

        var roleEntries = await _authRead.Roles
            .Where(r => staffRoles.Contains(r.Name))
            .Select(r => new { r.Id, r.Name })
            .ToListAsync(ct);

        if (roleEntries.Count > 0)
        {
            var roleIds = roleEntries.Select(r => r.Id).ToList();
            var roleLookup = roleEntries.ToDictionary(r => r.Id, r => r.Name);

            var userRolePairs = await _authRead.UserRoles
                .Where(ur => roleIds.Contains(ur.RoleId))
                .Select(ur => new { ur.UserId, ur.RoleId })
                .ToListAsync(ct);

            if (userRolePairs.Count > 0)
            {
                var targetUserIds = userRolePairs.Select(p => p.UserId).Distinct().ToList();
                var staffUsers = await _authRead.Users
                    .Where(u => targetUserIds.Contains(u.Id) &&
                                u.IsActive &&
                                (u.HotelId == null || u.HotelId == appointment.HotelId))
                    .Select(u => u.Id)
                    .ToListAsync(ct);

                var notified = new HashSet<Guid>();
                foreach (var userId in staffUsers)
                {
                    if (!notified.Add(userId))
                    {
                        continue;
                    }

                    var roleName = userRolePairs
                        .Where(p => p.UserId == userId)
                        .Select(p => roleLookup[p.RoleId])
                        .FirstOrDefault();

                    await CreateNotificationAsync(
                        appointment,
                        userId,
                        roleName,
                        "Instant spa booking",
                        $"{treatmentName} scheduled for {startLocal:MMM d, HH:mm} {(appointment.IsWalkIn ? "(walk-in)" : $"room {appointment.RoomNumber}")}.",
                        metadataJson,
                        ct);
                }
            }
        }

        if (!appointment.IsWalkIn && notifyGuest && appointment.GuestSessionId.HasValue)
        {
            await CreateNotificationAsync(
                appointment,
                null,
                "Guest",
                "Spa appointment confirmed",
                $"{treatmentName} scheduled at {startLocal:MMM d, HH:mm}.",
                metadataJson,
                ct);
        }
    }

    private async Task CreateNotificationAsync(
        SpaAppointment appointment,
        Guid? recipientUserId,
        string? recipientRole,
        string title,
        string message,
        string metadataJson,
        CancellationToken ct)
    {
        var notification = new Notification
        {
            Id = Guid.NewGuid(),
            TenantId = _ctx.TenantId,
            HotelId = appointment.HotelId,
            RecipientUserId = recipientUserId,
            RecipientRole = recipientRole,
            Title = title,
            Message = message,
            Type = "Spa.InstantBooking",
            MetadataJson = metadataJson,
            IsRead = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = _ctx.UserId,
            UpdatedBy = _ctx.UserId
        };

        await _notificationWrite.Notifications.AddAsync(notification, ct);
    }
}

