# Spa Module Configuration Issues & Simplification Analysis

## Executive Summary

The Spa module has **multiple configuration layers** (SpaSettings, SpaDayCapacity, TherapistSchedule) but lacks a **unified spa facility operating hours** configuration. There are **inconsistencies in slot generation**, **timezone handling issues**, and **hardcoded constants** that should be configurable. This document identifies all issues and proposes simplifications.

---

## 🔴 Critical Issues

### 1. **Missing Spa Facility Operating Hours**
**Problem**: There is no entity or configuration for spa facility operating hours (e.g., "Spa is open 9 AM - 9 PM daily"). The system only has:
- `TherapistSchedule` (individual therapist hours)
- `SpaDayCapacity` (capacity overrides per day, can mark as closed)

**Impact**: 
- Cannot enforce facility-level operating hours
- Availability calculations use full day (00:00 - 23:59) when no therapist schedule exists
- No way to configure "Spa opens at 9 AM, closes at 9 PM" globally

**Current Behavior**:
- `GetAvailabilityByDateAsync` uses full day boundaries (00:00 - 23:59)
- `GetInstantAvailabilityAsync` uses full day if no therapist selected
- Only therapist schedules restrict hours, but facility itself has no hours

**Location**: 
- `SpaGuestService.GetAvailabilityByDateAsync` (line 110)
- `SpaAppointmentService.GetInstantAvailabilityAsync` (line 332)

---

### 2. **TherapistSchedule Timezone Confusion**
**Problem**: `TherapistSchedule` has properties named `StartTimeUtc` and `EndTimeUtc`, but they are **NOT actually UTC times**. They are stored as `TimeOnly` values and treated as **hotel local time**.

**Evidence**:
```csharp
// In SpaAppointmentService.cs line 366-367
var scheduleStart = date.ToDateTime(schedule.StartTimeUtc, DateTimeKind.Utc);
var scheduleEnd = date.ToDateTime(schedule.EndTimeUtc, DateTimeKind.Utc);
```

This creates a `DateTime` with `DateTimeKind.Utc` but the `TimeOnly` value is actually meant to be in hotel local time, not UTC.

**Impact**:
- Misleading property names
- Potential timezone conversion bugs
- Confusion for developers

**Location**:
- `TherapistSchedule` entity (line 15-16)
- `SpaAppointmentService.GetInstantAvailabilityAsync` (line 366-367)
- `SpaAppointmentService.BookAppointmentAsync` (line 534-535)
- `SpaTherapistService.GetAvailabilityAsync` (line 322-323)

---

### 3. **Inconsistent Slot Generation Logic**

**Problem**: Three different methods generate time slots differently:

| Method | Slot Duration | Increment | Notes |
|--------|--------------|-----------|-------|
| `SpaGuestService.GetAvailabilityByDateAsync` | Treatment duration | Treatment duration | Uses treatment duration for both |
| `SpaAppointmentService.GetInstantAvailabilityAsync` | Treatment duration | 30 minutes (hardcoded) | Increments by 30 min, slots are treatment length |
| `SpaTherapistService.GetAvailabilityAsync` | 30 minutes (hardcoded) | 30 minutes (hardcoded) | Fixed 30-min slots |

**Issues**:
- `GetInstantAvailabilityAsync` increments by 30 min but creates slots of treatment duration → can create overlapping or non-contiguous slots
- `GetAvailabilityAsync` uses fixed 30-min slots regardless of treatment duration
- No consistency in how slots are generated

**Location**:
- `SpaGuestService.GetAvailabilityByDateAsync` (line 122)
- `SpaAppointmentService.GetInstantAvailabilityAsync` (line 378-381)
- `SpaTherapistService.GetAvailabilityAsync` (line 332)

---

### 4. **Hardcoded Slot Duration Constants**

**Problem**: Two hardcoded constants control slot generation:
- `SpaConstants.DefaultSlotDurationMinutes = 60` (used when no treatment specified)
- `SpaConstants.TherapistAvailabilitySlotMinutes = 30` (used for therapist availability)

**Impact**:
- Cannot configure slot granularity per hotel
- All hotels must use same slot sizes
- No flexibility for different spa types (e.g., medical spas might need 15-min slots)

**Location**:
- `SpaConstants.cs` (lines 24, 29)
- Used throughout availability calculations

---

### 5. **No Treatment Duration Validation Against Facility Hours**

**Problem**: When booking, the system validates:
- Therapist schedule (if therapist selected)
- Booking lead time
- Capacity

But it does **NOT validate**:
- Whether treatment duration fits within facility operating hours
- Whether treatment duration fits within therapist schedule (if no therapist selected, uses full day)

**Example Issue**: 
- Facility open 9 AM - 9 PM (if it existed)
- Treatment is 3 hours
- System might allow booking at 8 PM, which would end at 11 PM (outside facility hours)

**Location**:
- `SpaAppointmentService.BookAppointmentAsync` (line 524-540)

---

## 🟡 Medium Priority Issues

### 6. **Inconsistent Availability Calculation**

**Problem**: Different methods use different logic to calculate concurrent appointments:

**`GetAvailabilityByDateAsync`** (Guest Service):
```csharp
var concurrent = existing.Count(a => a.StartUtc < next && a.EndUtc > cursor);
```

**`GetInstantAvailabilityAsync`** (Appointment Service):
```csharp
var concurrent = appointments.Count(a => a.StartUtc < slotEnd && a.EndUtc > cursor);
```

**`BookAppointmentAsync`** (Appointment Service):
```csharp
var concurrent = await SpaReadDbContext.SpaAppointments.CountAsync(a =>
    a.HotelId == hotelId &&
    a.Status != AppointmentStatus.Cancelled &&
    a.StartUtc < endUtc &&
    a.EndUtc > startUtc, ct);
```

**Issues**:
- All use same overlap formula (good), but:
- `GetAvailabilityByDateAsync` filters by `StartUtc >= dayStart && StartUtc < dayEnd` (might miss appointments that start before day but overlap)
- `GetInstantAvailabilityAsync` uses `StartUtc < dayEndUtc && EndUtc > dayStartUtc` (correct overlap check)

**Location**:
- `SpaGuestService.GetAvailabilityByDateAsync` (line 112-115, 140)
- `SpaAppointmentService.GetInstantAvailabilityAsync` (line 336-342, 396)
- `SpaAppointmentService.BookAppointmentAsync` (line 513-517)

---

### 7. **Day Capacity Override Logic Complexity**

**Problem**: `SpaDayCapacity.MaxTherapists = 0` is treated as "not set" and falls back to default. This is confusing.

**Current Logic** (from `SpaSettingsHelper.GetEffectiveCapacityAsync`):
```csharp
if (dayCapEntity.MaxTherapists > 0)
    return dayCapEntity.MaxTherapists;
// Falls back to default
```

**Issues**:
- `0` means "use default" but `IsClosed = true` means "closed"
- No way to explicitly set capacity to 0 (meaning no appointments allowed but not closed)
- Unclear semantics

**Location**:
- `SpaSettingsHelper.GetEffectiveCapacityAsync` (line 47-48)

---

### 8. **Missing Validation: Treatment Duration vs Slot Duration**

**Problem**: When a treatment has variants with different durations, the slot generation might not align properly.

**Example**:
- Treatment base: 60 minutes
- Variant 1: 90 minutes
- Variant 2: 45 minutes

If slots are generated using base treatment (60 min), but user selects variant (90 min), the slot might not accommodate the full treatment.

**Current Behavior**: 
- `GetAvailabilityByDateAsync` uses treatment duration if provided
- `GetInstantAvailabilityAsync` uses treatment duration
- But if no treatment specified, uses `DefaultSlotDurationMinutes = 60`

**Location**:
- `SpaGuestService.GetAvailabilityByDateAsync` (line 94-106)
- `SpaAppointmentService.GetInstantAvailabilityAsync` (line 330)

---

## 🟢 Low Priority / Code Quality Issues

### 9. **Duplicate Timezone Conversion Logic**

**Problem**: Timezone conversion is done in multiple places:
- `SpaTimeZoneHelper.GetHotelTimeZoneAsync` (good, centralized)
- `SpaTimeZoneHelper.ConvertDateToUtcDayBoundaries` (good, centralized)
- But `TherapistSchedule` time conversion is done inline in multiple places

**Location**:
- `SpaAppointmentService.GetInstantAvailabilityAsync` (line 366-367)
- `SpaAppointmentService.BookAppointmentAsync` (line 534-535)
- `SpaTherapistService.GetAvailabilityAsync` (line 322-323)

---

### 10. **Inconsistent Error Messages**

**Problem**: Error messages reference constants instead of actual configured values:

```csharp
// Line 75 in SpaAppointmentService
return Result<AppointmentResponse>.BadRequest($"Session duration must be at least {Domain.Spa.Constants.SpaConstants.MinSessionDurationMinutes} minutes");
```

Should reference the actual minimum from settings or be more descriptive.

---

## 📋 Summary of Issues

| # | Issue | Severity | Impact |
|---|-------|----------|--------|
| 1 | Missing Spa Facility Operating Hours | 🔴 Critical | Cannot enforce facility-level hours |
| 2 | TherapistSchedule Timezone Confusion | 🔴 Critical | Misleading names, potential bugs |
| 3 | Inconsistent Slot Generation | 🔴 Critical | Different behavior in different methods |
| 4 | Hardcoded Slot Duration Constants | 🔴 Critical | No per-hotel configuration |
| 5 | No Treatment Duration Validation | 🔴 Critical | May allow invalid bookings |
| 6 | Inconsistent Availability Calculation | 🟡 Medium | Different filtering logic |
| 7 | Day Capacity Override Logic | 🟡 Medium | Confusing semantics (0 = use default) |
| 8 | Missing Validation: Duration vs Slots | 🟡 Medium | Variants might not fit slots |
| 9 | Duplicate Timezone Logic | 🟢 Low | Code duplication |
| 10 | Inconsistent Error Messages | 🟢 Low | UX issue |

---

## 🎯 Recommended Simplifications

### 1. **Add Spa Operating Hours Entity**
```csharp
public class SpaOperatingHours : BaseTenantEntity
{
    public Guid HotelId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly OpenTime { get; set; }  // Local time
    public TimeOnly CloseTime { get; set; }  // Local time
    public bool IsClosed { get; set; }
}
```

**Benefits**:
- Clear facility-level operating hours
- Can override per day of week
- Separate from therapist schedules

---

### 2. **Rename TherapistSchedule Properties**
```csharp
// Change from:
public TimeOnly StartTimeUtc { get; set; }
public TimeOnly EndTimeUtc { get; set; }

// To:
public TimeOnly StartTime { get; set; }  // Hotel local time
public TimeOnly EndTime { get; set; }    // Hotel local time
```

**Benefits**:
- Clear naming
- Less confusion
- Requires migration

---

### 3. **Unify Slot Generation Logic**

Create a single helper method:
```csharp
public static class SpaSlotGenerator
{
    public static IReadOnlyList<TimeSlotResponse> GenerateSlots(
        DateTime windowStart,
        DateTime windowEnd,
        int slotDurationMinutes,
        int incrementMinutes,
        int capacity,
        IReadOnlyList<(DateTime Start, DateTime End)> existingAppointments,
        DateTime minBookingTime)
    {
        // Unified slot generation logic
    }
}
```

**Benefits**:
- Single source of truth
- Consistent behavior
- Easier to test and maintain

---

### 4. **Make Slot Duration Configurable**

Add to `SpaSettings`:
```csharp
public class SpaSettings : BaseTenantEntity
{
    // ... existing properties
    public int SlotDurationMinutes { get; set; } = 30;  // Configurable per hotel
    public int TherapistAvailabilitySlotMinutes { get; set; } = 30;  // Configurable per hotel
}
```

**Benefits**:
- Per-hotel configuration
- Flexibility for different spa types
- Remove hardcoded constants

---

### 5. **Simplify Day Capacity Logic**

Change `SpaDayCapacity`:
```csharp
public class SpaDayCapacity : BaseTenantEntity
{
    public Guid HotelId { get; set; }
    public DateOnly Date { get; set; }
    public int? MaxTherapists { get; set; }  // Nullable = use default
    public bool IsClosed { get; set; }
}
```

**Benefits**:
- Clear semantics: `null` = use default, `0` = no capacity
- Less confusing than `0` meaning "use default"

---

### 6. **Add Treatment Duration Validation**

In `BookAppointmentAsync`, validate:
- Treatment fits within facility operating hours
- Treatment fits within therapist schedule (if therapist selected)
- Treatment duration is reasonable (not too long for a single session)

---

## 🔧 Implementation Priority

1. **Phase 1 (Critical)**: 
   - Add Spa Operating Hours entity
   - Fix TherapistSchedule timezone naming
   - Unify slot generation logic

2. **Phase 2 (High)**:
   - Make slot durations configurable
   - Add treatment duration validation
   - Simplify day capacity logic

3. **Phase 3 (Medium)**:
   - Standardize availability calculation
   - Improve error messages
   - Refactor duplicate timezone logic

---

## 📝 Notes

- All changes should maintain backward compatibility where possible
- Database migrations will be required for entity changes
- Consider feature flags for gradual rollout
- Update API documentation for any breaking changes

