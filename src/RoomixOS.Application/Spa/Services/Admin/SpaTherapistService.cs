using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Auth.Interfaces;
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
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Common.Enums;
using RoomixOS.Domain.Spa.Entities;
using RoomixOS.Domain.Spa.Enums;

namespace RoomixOS.Application.Spa.Services.Admin;

/// <summary>
/// Service for managing Spa therapists
/// </summary>
public sealed class SpaTherapistService : SpaServiceBase, ISpaTherapistService
{
    private readonly IAuthReadDbContext _authRead;
    private readonly IHotelsReadDbContext _hotelsRead;
    private readonly IUserService _userService;
    private readonly ICurrentUserContext _ctx;
    private readonly ILogger<SpaTherapistService> _logger;

    public SpaTherapistService(
        ISpaReadDbContext read,
        ISpaWriteDbContext write,
        ISubscriptionService subscriptionService,
        ICurrentUserContext currentUserContext,
        IAuthReadDbContext authRead,
        IHotelsReadDbContext hotelsRead,
        IUserService userService,
        ILogger<SpaTherapistService> logger) : base(read, write, subscriptionService, currentUserContext)
    {
        _authRead = authRead ?? throw new ArgumentNullException(nameof(authRead));
        _hotelsRead = hotelsRead ?? throw new ArgumentNullException(nameof(hotelsRead));
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        _ctx = currentUserContext;
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<CheckEmailForTherapistResponse>> CheckEmailForTherapistAsync(Guid hotelId, string email, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        if (string.IsNullOrWhiteSpace(email))
        {
            return Result<CheckEmailForTherapistResponse>.BadRequest("Email cannot be null or empty");
        }

        // Check if user exists by email
        var user = await _authRead.Users.FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant(), ct);

        if (user == null)
        {
            return Result<CheckEmailForTherapistResponse>.Success(new CheckEmailForTherapistResponse
            {
                UserExists = false,
                HasTherapistRecord = false,
                UserId = null
            });
        }

        // User exists, check if they have a therapist record for this hotel
        var hasTherapistRecord = await SpaReadDbContext.Therapists
            .AnyAsync(t => t.HotelId == hotelId && t.UserId == user.Id, ct);

        return Result<CheckEmailForTherapistResponse>.Success(new CheckEmailForTherapistResponse
        {
            UserExists = true,
            HasTherapistRecord = hasTherapistRecord,
            UserId = hasTherapistRecord ? null : user.Id // Only provide userId if they don't have therapist record
        });
    }

    public async Task<Result<TherapistResponse>> CreateTherapistAsync(Guid hotelId, CreateTherapistRequest request, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        // Set hotelId from route
        request = request with { HotelId = hotelId };

        // Check if user exists by email
        var existingUser = await _authRead.Users.FirstOrDefaultAsync(u => u.Email == request.Email.ToLowerInvariant(), ct);
        Guid userId;
        if (existingUser != null)
        {
            userId = existingUser.Id;

            // Check if therapist record already exists for this user and hotel
            var existingTherapist = await SpaReadDbContext.Therapists
                .FirstOrDefaultAsync(t => t.HotelId == hotelId && t.UserId == userId, ct);

            if (existingTherapist != null)
            {
                return Result<TherapistResponse>.Conflict("A therapist record already exists for this user in this hotel.");
            }
        }
        else
        {
            // User doesn't exist - create user first if password is provided
            if (string.IsNullOrWhiteSpace(request.Password) || string.IsNullOrWhiteSpace(request.ConfirmPassword))
            {
                return Result<TherapistResponse>.BadRequest("User does not exist. Password and ConfirmPassword are required to create a new user.");
            }

            if (request.Password != request.ConfirmPassword)
            {
                return Result<TherapistResponse>.BadRequest("Password and ConfirmPassword do not match.");
            }

            // Get Spa Therapist role ID directly from database
            var spaTherapistRole = await _authRead.Roles
                .FirstOrDefaultAsync(r => r.Name == RoleNames.SpaTherapist, ct);

            if (spaTherapistRole == null)
            {
                return Result<TherapistResponse>.NotFound("Spa Therapist role not found. Please ensure the role exists in the system.");
            }

            // Validate gender is provided (required for Spa Therapist role)
            if (!request.Gender.HasValue || request.Gender.Value == Gender.Unknown)
            {
                return Result<TherapistResponse>.BadRequest("Gender is required when creating a user with Spa Therapist role.");
            }

            // Create user via IUserService
            var createUserRequest = new RoomixOS.Application.Auth.Request.CreateUserRequest
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Password = request.Password,
                ConfirmPassword = request.ConfirmPassword,
                PhoneNumber = request.PhoneNumber,
                Department = request.Department,
                HotelId = hotelId,
                RoleId = spaTherapistRole.Id,
                Gender = request.Gender.Value,
                RoleAssignmentReason = "Created as part of therapist profile creation"
            };

            var userCreateResult = await _userService.CreateAsync(createUserRequest, ct);
            if (!userCreateResult.IsSuccess)
            {
                // Convert UserResponse error to TherapistResponse error
                if (userCreateResult.ValidationErrors != null && userCreateResult.ValidationErrors.Any())
                {
                    return Result<TherapistResponse>.ValidationFailure(userCreateResult.ValidationErrors);
                }
                return Result<TherapistResponse>.Failure(
                    userCreateResult.Error ?? "Failed to create user.",
                    userCreateResult.ErrorCode);
            }

            if (userCreateResult.Value == null)
            {
                return Result<TherapistResponse>.Failure("User was created but no user data was returned.");
            }

            userId = userCreateResult.Value.Id;
            _logger.LogInformation("User created successfully as part of therapist creation: {UserId}, {Email}", userId, request.Email);
        }

        var therapist = new Therapist
        {
            Id = Guid.NewGuid(),
            HotelId = hotelId,
            UserId = userId,
            Bio = request.Bio,
            Specializations = System.Text.Json.JsonSerializer.Serialize(request.Specializations),
            IsActive = request.IsActive,
            IsRemote = request.IsRemote,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = _ctx.UserId,
            UpdatedBy = _ctx.UserId,
            TenantId = _ctx.TenantId
        };

        await SpaWriteDbContext.Therapists.AddAsync(therapist, ct);
        await SpaWriteDbContext.SaveChangesAsync(ct);

        var user = existingUser ?? await _authRead.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
        var fullName = user != null ? user.FullName : $"{request.FirstName} {request.LastName}";

        return Result<TherapistResponse>.Created(new TherapistResponse
        {
            Id = therapist.Id,
            UserId = therapist.UserId,
            FullName = fullName,
            Gender = user?.Gender ?? request.Gender,
            Bio = therapist.Bio,
            Specializations = request.Specializations,
            IsRemote = therapist.IsRemote
        });
    }

    public async Task<Result<TherapistResponse>> UpdateTherapistAsync(Guid hotelId, Guid id, UpdateTherapistRequest request, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var therapist = await SpaWriteDbContext.Therapists.FirstOrDefaultAsync(t => t.Id == id && t.HotelId == hotelId, ct);
        if (therapist == null) return Result<TherapistResponse>.NotFound("Therapist not found");

        therapist.Bio = request.Bio;
        therapist.Specializations = System.Text.Json.JsonSerializer.Serialize(request.Specializations);
        therapist.IsActive = request.IsActive;
        therapist.IsRemote = request.IsRemote;
        therapist.UpdatedAt = DateTime.UtcNow;
        therapist.UpdatedBy = _ctx.UserId;

        await SpaWriteDbContext.SaveChangesAsync(ct);

        // Get user details for response (user info is edited separately in User Management)
        var user = await _authRead.Users.FirstOrDefaultAsync(u => u.Id == therapist.UserId, ct);

        return Result<TherapistResponse>.Success(new TherapistResponse
        {
            Id = therapist.Id,
            UserId = therapist.UserId,
            FullName = user != null ? user.FullName : "Unknown User",
            Gender = user?.Gender,
            Bio = therapist.Bio,
            Specializations = request.Specializations,
            IsRemote = therapist.IsRemote
        });
    }

    public async Task<Result> DeleteTherapistAsync(Guid hotelId, Guid id, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var therapist = await SpaWriteDbContext.Therapists.FirstOrDefaultAsync(t => t.Id == id && t.HotelId == hotelId, ct);
        if (therapist == null) return Result.NotFound("Therapist not found");

        therapist.IsActive = false;
        therapist.UpdatedAt = DateTime.UtcNow;
        therapist.UpdatedBy = _ctx.UserId;

        await SpaWriteDbContext.SaveChangesAsync(ct);

        return Result.NoContent();
    }

    public async Task<Result<IReadOnlyList<TherapistResponse>>> GetTherapistsAdminAsync(Guid hotelId, bool? isActive = null, int? specialization = null, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        var query = SpaReadDbContext.Therapists.Where(t => t.HotelId == hotelId).AsQueryable();

        if (isActive.HasValue)
            query = query.Where(t => t.IsActive == isActive.Value);

        if (specialization.HasValue)
            query = query.Where(t => t.Specializations != null && t.Specializations.Contains(specialization.Value.ToString()));

        var therapists = await query.ToListAsync(ct);

        // Load users for therapist responses
        var userIds = therapists.Select(t => t.UserId).Distinct().ToList();
        var users = await _authRead.Users.Where(u => userIds.Contains(u.Id)).ToListAsync(ct);
        var usersMap = users.ToDictionary(u => u.Id);

        var responses = therapists.Select(t =>
        {
            if (!usersMap.TryGetValue(t.UserId, out var user))
            {
                return new TherapistResponse
                {
                    Id = t.Id,
                    UserId = t.UserId,
                    FullName = "Unknown User",
                    Gender = null,
                    Bio = t.Bio,
                    Specializations = ParseSpecializations(t.Specializations),
                    IsRemote = t.IsRemote
                };
            }

            return t.ToDto(user.FullName, user.Gender, ParseSpecializations(t.Specializations));
        }).ToList();

        return Result<IReadOnlyList<TherapistResponse>>.Success(responses);
    }

    public async Task<Result<IReadOnlyList<TimeSlotResponse>>> GetAvailabilityAsync(Guid hotelId, Guid therapistId, DateOnly date, CancellationToken ct = default)
    {
        await EnsureFeatureAsync(ct);

        // Verify therapist belongs to this hotel
        var therapist = await SpaReadDbContext.Therapists.FirstOrDefaultAsync(t => t.Id == therapistId && t.HotelId == hotelId, ct);
        if (therapist == null)
        {
            return Result<IReadOnlyList<TimeSlotResponse>>.NotFound($"Therapist {therapistId} not found for hotel {hotelId}");
        }

        // Get schedule for the day
        var dow = date.DayOfWeek;
        var schedule = await SpaReadDbContext.TherapistSchedules.FirstOrDefaultAsync(s => s.TherapistId == therapistId && s.DayOfWeek == dow, ct);
        if (schedule == null) return Result<IReadOnlyList<TimeSlotResponse>>.Success(Array.Empty<TimeSlotResponse>());

        // Get hotel timezone to convert local date boundaries to UTC
        var hotelTimeZone = await SpaTimeZoneHelper.GetHotelTimeZoneAsync(hotelId, _hotelsRead, ct);
        var (dayStart, dayEnd) = SpaTimeZoneHelper.ConvertDateToUtcDayBoundaries(date, hotelTimeZone);

        // Existing appointments that day (filter by hotel)
        var appts = await SpaReadDbContext.SpaAppointments
            .Where(a => a.HotelId == hotelId && a.TherapistId == therapistId && a.StartUtc >= dayStart && a.StartUtc <= dayEnd && a.Status != AppointmentStatus.Cancelled)
            .ToListAsync(ct);

        // Build base window
        var baseStart = date.ToDateTime(schedule.StartTimeUtc, DateTimeKind.Utc);
        var baseEnd = date.ToDateTime(schedule.EndTimeUtc, DateTimeKind.Utc);
        if (baseEnd <= baseStart) return Result<IReadOnlyList<TimeSlotResponse>>.Success(Array.Empty<TimeSlotResponse>());

        // Load booking lead time
        var bookingLeadTime = await SpaSettingsHelper.GetBookingLeadTimeHoursAsync(hotelId, SpaReadDbContext, ct);

        // Align window start to next 15-minute boundary
        var alignedStart = SpaTimeAlignmentHelper.RoundUpToNextSlotBoundary(baseStart);
        var minBookingTime = DateTime.UtcNow.AddHours(bookingLeadTime);
        var windowStart = alignedStart > minBookingTime ? alignedStart : SpaTimeAlignmentHelper.RoundUpToNextSlotBoundary(minBookingTime);

        // Generate all start times at 15-minute boundaries (not filtered by slot duration)
        var slots = new List<TimeSlotResponse>();
        var cursor = windowStart;
        var slotAlignmentStep = TimeSpan.FromMinutes(Domain.Spa.Constants.SpaConstants.SlotAlignmentMinutes);
        
        while (cursor < baseEnd)
        {
            // Skip slots too soon
            if (cursor < minBookingTime)
            {
                cursor = cursor.Add(slotAlignmentStep);
                continue;
            }
            
            // Check availability for minimum slot duration (15 minutes) at this start time
            var minSlotEnd = cursor.AddMinutes(Domain.Spa.Constants.SpaConstants.SlotAlignmentMinutes);
            bool overlaps = appts.Any(a => a.StartUtc < minSlotEnd && a.EndUtc > cursor);
            
            // Enforce lead time (use hotel booking lead time or default)
            if (!overlaps && cursor >= minBookingTime)
            {
                // For therapist-specific availability, assume 1 slot available if no overlap
                slots.Add(new TimeSlotResponse
                {
                    StartUtc = cursor,
                    EndUtc = minSlotEnd,
                    AvailableSlots = 1,
                    TotalCapacity = 1
                });
            }
            
            // Move to next 15-minute boundary
            cursor = cursor.Add(slotAlignmentStep);
        }
        return Result<IReadOnlyList<TimeSlotResponse>>.Success(slots);
    }

    private static IReadOnlyList<int> ParseSpecializations(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return Array.Empty<int>();
        // very light-weight parser for simple comma-separated or json-like digits
        var digits = new List<int>();
        foreach (var token in json.Replace("[", string.Empty).Replace("]", string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            if (int.TryParse(token.Trim(), out var v)) digits.Add(v);
        }
        return digits;
    }
}

