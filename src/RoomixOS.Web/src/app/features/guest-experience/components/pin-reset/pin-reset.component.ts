import { Component, ChangeDetectionStrategy, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, AbstractControl, ValidationErrors } from '@angular/forms';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { Store } from '@ngrx/store';
import { Observable, Subject, takeUntil } from 'rxjs';
import { TranslateModule } from '@ngx-translate/core';

import { AppState } from 'src/app/store/app.state';
import * as GuestExperienceActions from '../../store/guest-experience.actions';
import * as GuestExperienceSelectors from '../../store/guest-experience.selectors';
import { TokenService } from 'src/app/core/services/token.service';

@Component({
  selector: 'app-pin-reset',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    MatProgressSpinnerModule,
    TranslateModule
  ],
  templateUrl: './pin-reset.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PinResetComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  pinResetForm: FormGroup;
  isLoading$: Observable<boolean>;
  error$: Observable<string | null>;
  session$: Observable<any>;

  constructor(
    private fb: FormBuilder,
    private router: Router,
    private store: Store<AppState>,
    private tokenService: TokenService
  ) {
    this.pinResetForm = this.fb.group({
      newPin: ['', [Validators.required, Validators.pattern(/^\d{4}$/)]],
      confirmPin: ['', [Validators.required, Validators.pattern(/^\d{4}$/)]]
    }, {
      validators: [this.pinMatchValidator]
    });

    this.isLoading$ = this.store.select(GuestExperienceSelectors.selectIsLoading);
    this.error$ = this.store.select(GuestExperienceSelectors.selectError);
    this.session$ = this.store.select(GuestExperienceSelectors.selectSession);
  }

  ngOnInit(): void {
    // Check if user is authenticated (has JWT token)
    const accessToken = this.tokenService.getAccessToken();
    if (!accessToken || this.tokenService.isTokenExpired()) {
      // No session, redirect to PIN entry
      this.router.navigate(['/guest/verify-pin']);
    }

    // Subscribe to error messages
    this.error$.pipe(takeUntil(this.destroy$)).subscribe(error => {
      if (error) {
        // Error handling is done in effects
      }
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onSubmit(): void {
    if (this.pinResetForm.valid) {
      const newPin = this.pinResetForm.get('newPin')?.value;
      this.store.dispatch(GuestExperienceActions.resetPinByGuest({
        newPin: newPin
      }));
    }
  }

  private pinMatchValidator(control: AbstractControl): ValidationErrors | null {
    const newPin = control.get('newPin');
    const confirmPin = control.get('confirmPin');
    
    if (newPin && confirmPin && newPin.value !== confirmPin.value) {
      return { pinMismatch: true };
    }
    return null;
  }

  onKeyPress(event: KeyboardEvent): void {
    // Only allow numeric input
    const charCode = event.which ? event.which : event.keyCode;
    if (charCode < 48 || charCode > 57) {
      event.preventDefault();
    }
  }

  onPinInput(event: Event, fieldName: string): void {
    const input = event.target as HTMLInputElement;
    const value = input.value.replace(/\D/g, ''); // Remove non-numeric characters
    input.value = value;
    this.pinResetForm.patchValue({ [fieldName]: value });
  }

  get newPin() { return this.pinResetForm.get('newPin'); }
  get confirmPin() { return this.pinResetForm.get('confirmPin'); }
}

