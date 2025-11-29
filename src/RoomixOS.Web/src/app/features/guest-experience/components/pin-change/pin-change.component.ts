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
  selector: 'app-pin-change',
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
  templateUrl: './pin-change.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PinChangeComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  pinChangeForm: FormGroup;
  isLoading$: Observable<boolean>;
  error$: Observable<string | null>;
  session$: Observable<any>;

  constructor(
    private fb: FormBuilder,
    private router: Router,
    private store: Store<AppState>,
    private tokenService: TokenService
  ) {
    this.pinChangeForm = this.fb.group({
      currentPin: ['', [Validators.required, Validators.pattern(/^\d{4}$/)]],
      newPin: ['', [Validators.required, Validators.pattern(/^\d{4}$/)]],
      confirmPin: ['', [Validators.required, Validators.pattern(/^\d{4}$/)]]
    }, {
      validators: [this.pinMatchValidator, this.differentPinValidator]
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
    if (this.pinChangeForm.valid) {
      const currentPin = this.pinChangeForm.get('currentPin')?.value;
      const newPin = this.pinChangeForm.get('newPin')?.value;

      // Dispatch change PIN action - backend will validate current PIN
      this.store.dispatch(GuestExperienceActions.changePIN({
        currentPin: currentPin,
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

  private differentPinValidator(control: AbstractControl): ValidationErrors | null {
    const currentPin = control.get('currentPin');
    const newPin = control.get('newPin');
    
    if (currentPin && newPin && currentPin.value === newPin.value && currentPin.value !== '') {
      return { samePin: true };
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
    this.pinChangeForm.patchValue({ [fieldName]: value });
  }

  get currentPin() { return this.pinChangeForm.get('currentPin'); }
  get newPin() { return this.pinChangeForm.get('newPin'); }
  get confirmPin() { return this.pinChangeForm.get('confirmPin'); }
}

