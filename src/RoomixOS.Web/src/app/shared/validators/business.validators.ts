import { AbstractControl, ValidationErrors, ValidatorFn, FormGroup } from '@angular/forms';

/**
 * Business logic validators for form validation
 * These validators implement custom business rules that match API validation logic
 */

/**
 * Validates spa booking lead time
 * Ensures desiredStartUtc is at least the specified number of hours from now
 * 
 * @param leadTimeHours - Minimum hours before appointment start time (default: 2)
 */
export function spaBookingLeadTimeValidator(leadTimeHours: number = 2): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (!control.value) {
      return null; // Don't validate empty values (use required validator separately)
    }

    const desiredStart = new Date(control.value);
    const now = new Date();
    const minStartTime = new Date(now.getTime() + leadTimeHours * 60 * 60 * 1000);

    if (desiredStart <= minStartTime) {
      return {
        spaBookingLeadTime: {
          requiredLeadTime: leadTimeHours
        }
      };
    }

    return null;
  };
}

/**
 * Validates restaurant operating hours
 * Ensures opening time is earlier than closing time
 * 
 * This validator should be applied to the FormGroup, not individual controls
 */
export function operatingHoursValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const formGroup = control as FormGroup;
    if (!formGroup) {
      return null;
    }

    const openingTime = formGroup.get('openingTime')?.value;
    const closingTime = formGroup.get('closingTime')?.value;

    // Only validate if both times are provided
    if (!openingTime || !closingTime) {
      return null;
    }

    // Convert time strings to comparable format (HH:mm)
    const parseTime = (timeStr: string): number => {
      const parts = timeStr.split(':');
      return parseInt(parts[0], 10) * 60 + parseInt(parts[1] || '0', 10);
    };

    const openingMinutes = parseTime(openingTime);
    const closingMinutes = parseTime(closingTime);

    if (openingMinutes >= closingMinutes) {
      return {
        operatingHours: true
      };
    }

    return null;
  };
}

/**
 * Validates housekeeping requested items list
 * - At least 1 item required
 * - Maximum 100 items
 * - Each item must not be empty
 * 
 * This validator expects the control value to be a string (comma-separated)
 * or an array of strings
 */
export function housekeepingItemsListValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (!control.value) {
      return null; // Don't validate empty values (use required validator separately)
    }

    let items: string[];

    // Handle both string (comma-separated) and array formats
    if (typeof control.value === 'string') {
      items = control.value
        .split(',')
        .map((item: string) => item.trim())
        .filter((item: string) => item.length > 0);
    } else if (Array.isArray(control.value)) {
      items = control.value
        .map((item: string) => typeof item === 'string' ? item.trim() : String(item).trim())
        .filter((item: string) => item.length > 0);
    } else {
      return { housekeepingItemsList: { invalidFormat: true } };
    }

    // Check minimum items
    if (items.length === 0) {
      return { housekeepingItemsList: { minItems: true } };
    }

    // Check maximum items
    if (items.length > 100) {
      return { housekeepingItemsList: { maxItems: true, actualLength: items.length } };
    }

    // Check each item is not empty
    const emptyItems = items.filter(item => !item || item.trim().length === 0);
    if (emptyItems.length > 0) {
      return { housekeepingItemsList: { emptyItems: true } };
    }

    return null;
  };
}

/**
 * Validates that a date is in the future
 */
export function futureDateValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (!control.value) {
      return null; // Don't validate empty values (use required validator separately)
    }

    const date = new Date(control.value);
    const now = new Date();

    if (date <= now) {
      return {
        futureDate: true
      };
    }

    return null;
  };
}

/**
 * Validates that new password is different from current password
 * 
 * This validator should be applied to the FormGroup, not individual controls
 * It checks that newPassword is not equal to currentPassword/oldPassword
 */
export function passwordNotEqualValidator(currentPasswordFieldName: string = 'currentPassword'): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const formGroup = control as FormGroup;
    if (!formGroup) {
      return null;
    }

    const newPassword = formGroup.get('newPassword')?.value;
    const currentPassword = formGroup.get(currentPasswordFieldName)?.value;

    // Only validate if both passwords are provided
    if (!newPassword || !currentPassword) {
      return null;
    }

    if (newPassword === currentPassword) {
      return {
        passwordNotEqual: true
      };
    }

    return null;
  };
}

/**
 * Validates that duration is a multiple of the slot alignment minutes (15 minutes)
 * Matches backend validation: Duration must be divisible by SlotAlignmentMinutes
 * 
 * @param slotAlignmentMinutes - The slot alignment interval (default: 15)
 */
export function spaDurationAlignmentValidator(slotAlignmentMinutes: number = 15): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (!control.value) {
      return null; // Don't validate empty values (use required validator separately)
    }

    const duration = Number(control.value);
    
    // Check if duration is a multiple of slot alignment
    if (duration % slotAlignmentMinutes !== 0) {
      return {
        spaDurationAlignment: {
          slotAlignmentMinutes,
          actualValue: duration
        }
      };
    }

    return null;
  };
}

