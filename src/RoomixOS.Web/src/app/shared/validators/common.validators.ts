import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

/**
 * Common pattern validators for form validation
 * These validators match the API FluentValidation rules
 */

/**
 * Validates password strength:
 * - Minimum 8 characters
 * - Maximum 100 characters
 * - At least one uppercase letter
 * - At least one lowercase letter
 * - At least one digit
 * - At least one special character (@$!%*?&)
 */
export function passwordStrengthValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (!control.value) {
      return null; // Don't validate empty values (use required validator separately)
    }

    const password = control.value as string;

    // Check minimum length
    if (password.length < 8) {
      return { passwordStrength: { minLength: true } };
    }

    // Check maximum length
    if (password.length > 100) {
      return { passwordStrength: { maxLength: true } };
    }

    // Check for uppercase letter
    if (!/[A-Z]/.test(password)) {
      return { passwordStrength: { uppercase: true } };
    }

    // Check for lowercase letter
    if (!/[a-z]/.test(password)) {
      return { passwordStrength: { lowercase: true } };
    }

    // Check for digit
    if (!/\d/.test(password)) {
      return { passwordStrength: { digit: true } };
    }

    // Check for special character
    if (!/[@$!%*?&]/.test(password)) {
      return { passwordStrength: { specialChar: true } };
    }

    return null;
  };
}

/**
 * Validates business email (blocks personal email domains)
 * Blocks: gmail.com, yahoo.com, hotmail.com, outlook.com, aol.com, icloud.com, live.com, msn.com
 */
export function businessEmailValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (!control.value) {
      return null; // Don't validate empty values (use required validator separately)
    }

    const email = control.value as string;
    const personalDomains = [
      'gmail.com',
      'yahoo.com',
      'hotmail.com',
      'outlook.com',
      'aol.com',
      'icloud.com',
      'live.com',
      'msn.com'
    ];

    const domain = email.split('@').pop()?.toLowerCase();
    if (domain && personalDomains.includes(domain)) {
      return { businessEmail: true };
    }

    return null;
  };
}

/**
 * Validates name pattern: letters, spaces, hyphens, and apostrophes only
 * Pattern: ^[a-zA-Z\s'-]+$
 */
export function namePatternValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (!control.value) {
      return null; // Don't validate empty values (use required validator separately)
    }

    const name = control.value as string;
    const pattern = /^[a-zA-Z\s'-]+$/;

    if (!pattern.test(name)) {
      return { namePattern: true };
    }

    return null;
  };
}

/**
 * Validates phone number pattern
 * Standard pattern: ^\+?[1-9]\d{1,14}$ (1-14 digits after country code)
 * Strict pattern: ^\+?[1-9]\d{6,14}$ (6-14 digits after country code)
 * 
 * @param strict - If true, uses strict pattern (6-14 digits), otherwise uses standard (1-14 digits)
 */
export function phonePatternValidator(strict: boolean = false): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (!control.value) {
      return null; // Don't validate empty values (use required validator separately)
    }

    const phone = control.value as string;
    const pattern = strict ? /^\+?[1-9]\d{6,14}$/ : /^\+?[1-9]\d{1,14}$/;

    if (!pattern.test(phone)) {
      return { phonePattern: true };
    }

    return null;
  };
}

/**
 * Validates code pattern for hotel/restaurant codes
 * Pattern with underscore: ^[A-Z0-9_]+$
 * Pattern with underscore and hyphen: ^[A-Z0-9_-]+$
 * 
 * @param allowHyphen - If true, allows hyphen in addition to underscore
 */
export function codePatternValidator(allowHyphen: boolean = false): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (!control.value) {
      return null; // Don't validate empty values (use required validator separately)
    }

    const code = control.value as string;
    const pattern = allowHyphen ? /^[A-Z0-9_-]+$/ : /^[A-Z0-9_]+$/;

    if (!pattern.test(code)) {
      return { codePattern: { allowHyphen } };
    }

    return null;
  };
}

/**
 * Validates currency code pattern
 * Pattern: ^[A-Z]{3}$ (exactly 3 uppercase letters)
 */
export function currencyPatternValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (!control.value) {
      return null; // Don't validate empty values (use required validator separately)
    }

    const currency = control.value as string;
    const pattern = /^[A-Z]{3}$/;

    if (!pattern.test(currency)) {
      return { currencyPattern: true };
    }

    return null;
  };
}

/**
 * Validates URL format (absolute URL with http/https scheme)
 */
export function urlValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (!control.value) {
      return null; // Don't validate empty values (use required validator separately)
    }

    const url = control.value as string;

    try {
      const parsedUrl = new URL(url);
      if (parsedUrl.protocol !== 'http:' && parsedUrl.protocol !== 'https:') {
        return { url: true };
      }
      return null;
    } catch {
      return { url: true };
    }
  };
}

