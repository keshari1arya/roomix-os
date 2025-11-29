# Spa UI Changes Required for New Slot Generation Logic

## Summary

The backend now returns **all start times at 15-minute boundaries** (not filtered by treatment duration). The `endUtc` in `TimeSlotResponse` is now just the minimum slot duration (15 minutes) for display purposes. The actual end time depends on the **selected treatment's duration**.

## Issues Identified

### 🔴 **Critical Issues - Wrong End Time Display**

#### 1. **`guest-spa-booking.component.ts`** (Line 92-98)
**Problem**: `formatTimeRange()` method hardcodes end time as +1 hour
```typescript
formatTimeRange(startUtc: string): Observable<string> {
    const start = new Date(startUtc);
    const end = new Date(start);
    end.setUTCHours(end.getUTCHours() + 1); // ❌ WRONG: Hardcoded 1 hour
    return this.dateTimeService.formatTimeRange(startUtc, end.toISOString());
}
```

**Impact**: Shows wrong end times (always +1 hour) regardless of treatment duration

**Fix Required**: Calculate end time based on selected treatment's `durationMinutes`

---

#### 2. **`guest-spa-booking.component.html`** (Line 51)
**Problem**: Uses `formatTimeRange()` which shows incorrect end time
```html
@if (formatTimeRange(s.startUtc!) | async; as timeRange) {
    <span>{{ timeRange }}</span>
}
```

**Impact**: Displays wrong time range to users

**Fix Required**: Calculate end time based on selected treatment duration

---

#### 3. **`booking-form.component.html`** (Line 70-72)
**Problem**: Shows `slot.endUtc` directly, which is now just 15 minutes
```html
<span>{{ slot.startUtc | hotelTime }}</span>
@if (slot.endUtc) {
    <span> - {{ slot.endUtc | hotelTime }}</span>
}
```

**Impact**: Shows "3:00 - 3:15" instead of actual treatment duration (e.g., "3:00 - 4:00" for 60-min treatment)

**Fix Required**: Calculate end time based on `selectedTreatment.durationMinutes`

---

#### 4. **`instant-booking-dialog.component.html`** (Line 99)
**Problem**: Shows `slot.endUtc` directly, which is now just 15 minutes
```html
{{ slot.startUtc | hotelTime }} - {{ slot.endUtc | hotelTime }} • {{ slot.availableSlots }}/{{ slot.totalCapacity }}
```

**Impact**: Shows wrong end time in dropdown

**Fix Required**: Calculate end time based on selected treatment/variant duration

---

## Required Changes

### **Option A: Show Start Time Only (Simpler)**
- Display only start time: "3:00", "3:15", "3:30", "3:45"
- Show treatment duration separately: "60 minutes"
- User understands: "Start at 3:00, treatment lasts 60 minutes"

### **Option B: Calculate End Time from Treatment (Better UX)**
- Calculate end time: `startUtc + treatment.durationMinutes`
- Display: "3:00 - 4:00" (for 60-min treatment)
- More intuitive for users

**Recommendation**: **Option B** - Calculate end time from treatment duration

---

## Files That Need Changes

### 1. **`guest-spa-booking.component.ts`**
- **Change**: Update `formatTimeRange()` to accept treatment duration parameter
- **Or**: Remove `formatTimeRange()` and calculate end time inline based on selected treatment
- **Access**: Need to get selected treatment's `durationMinutes` from form

### 2. **`guest-spa-booking.component.html`**
- **Change**: Calculate end time based on selected treatment duration
- **Access**: `form.get('treatmentId')?.value` → find treatment → get `durationMinutes`

### 3. **`booking-form.component.ts`**
- **Change**: Add method to calculate slot end time based on `selectedTreatment.durationMinutes`
- **Access**: `selectedTreatment` is already available in component

### 4. **`booking-form.component.html`**
- **Change**: Use calculated end time instead of `slot.endUtc`
- **Access**: Call method with `slot.startUtc` and `selectedTreatment.durationMinutes`

### 5. **`instant-booking-dialog.component.ts`**
- **Change**: Add method to calculate slot end time based on selected treatment/variant
- **Access**: `selectedTreatment` and `treatmentVariants` are available

### 6. **`instant-booking-dialog.component.html`**
- **Change**: Use calculated end time instead of `slot.endUtc`
- **Access**: Call method with `slot.startUtc`, `selectedTreatment`, and selected variant

---

## Implementation Strategy

### Helper Method Pattern
Create a helper method in each component:
```typescript
getSlotEndTime(startUtc: string, treatmentDurationMinutes: number): string {
    const start = new Date(startUtc);
    const end = new Date(start);
    end.setUTCMinutes(end.getUTCMinutes() + treatmentDurationMinutes);
    return end.toISOString();
}
```

### For Variants
```typescript
getSlotEndTime(startUtc: string, treatment: TreatmentResponse, variantId?: string | null): string {
    let duration = treatment.durationMinutes;
    
    if (variantId) {
        const variant = treatment.variants?.find(v => v.id === variantId);
        if (variant) {
            duration = variant.durationMinutes;
        }
    }
    
    const start = new Date(startUtc);
    const end = new Date(start);
    end.setUTCMinutes(end.getUTCMinutes() + duration);
    return end.toISOString();
}
```

---

## Additional Considerations

### **Treatment Selection Dependency**
- Slots are shown **before** treatment is selected in some flows
- **Solution**: 
  - Show start time only until treatment is selected
  - Once treatment is selected, show calculated end time
  - Or: Show estimated end time based on default treatment duration

### **Variant Selection**
- Variants can have different durations
- **Solution**: Recalculate end time when variant changes

### **Display Format**
- Consider showing: "3:00 PM (60 min)" instead of "3:00 PM - 4:00 PM"
- Or: "3:00 PM - 4:00 PM" with duration hint: "(60 minutes)"

---

## Testing Checklist

- [ ] Guest booking flow shows correct end times
- [ ] Staff booking form shows correct end times
- [ ] Instant booking dialog shows correct end times
- [ ] Variant selection updates end time correctly
- [ ] Treatment selection updates end time correctly
- [ ] Time slots display correctly when no treatment selected yet
- [ ] Time slots display correctly when treatment is selected
- [ ] All time displays use hotel timezone correctly

---

## Priority

**HIGH PRIORITY** - These changes are required for the UI to work correctly with the new backend behavior. Without these changes, users will see incorrect end times (15 minutes instead of actual treatment duration).

