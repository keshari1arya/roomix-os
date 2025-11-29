import { Component, ChangeDetectionStrategy, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { Store } from '@ngrx/store';
import { Observable, Subject, takeUntil } from 'rxjs';
import { TranslateModule } from '@ngx-translate/core';
import { MaterialModule } from 'src/app/material.module';

import { AppState } from 'src/app/store/app.state';
import * as GuestExperienceActions from '../../store/guest-experience.actions';
import * as GuestExperienceSelectors from '../../store/guest-experience.selectors';

@Component({
  selector: 'app-token-refresh-pin-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    MatProgressSpinnerModule,
    TranslateModule,
    MaterialModule
  ],
  templateUrl: './token-refresh-pin-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TokenRefreshPinDialogComponent implements OnInit, OnDestroy {
  private readonly destroy$ = new Subject<void>();

  pinForm: FormGroup;
  isRefreshing$: Observable<boolean>;
  error$: Observable<string | null>;

  constructor(
    private fb: FormBuilder,
    private store: Store<AppState>,
    private dialogRef: MatDialogRef<TokenRefreshPinDialogComponent>
  ) {
    this.pinForm = this.fb.group({
      pinCode: ['', [Validators.required, Validators.minLength(4), Validators.maxLength(4)]]
    });

    this.isRefreshing$ = this.store.select(GuestExperienceSelectors.selectIsRefreshingToken);
    this.error$ = this.store.select(GuestExperienceSelectors.selectTokenRefreshError);

    // Disable closing dialog by clicking outside or pressing escape
    this.dialogRef.disableClose = true;
  }

  ngOnInit(): void {
    // Subscribe to refresh success to close dialog
    this.store.select(GuestExperienceSelectors.selectIsSessionValid)
      .pipe(takeUntil(this.destroy$))
      .subscribe(isValid => {
        if (isValid) {
          // Session refreshed successfully, close dialog
          this.dialogRef.close();
        }
      });

    // Subscribe to dismiss action
    this.store.select(GuestExperienceSelectors.selectShowTokenRefreshDialog)
      .pipe(takeUntil(this.destroy$))
      .subscribe(show => {
        if (!show) {
          this.dialogRef.close();
        }
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onSubmit(): void {
    if (this.pinForm.valid) {
      const { pinCode } = this.pinForm.value;
      this.store.dispatch(GuestExperienceActions.refreshTokenWithPin({ pinCode }));
    }
  }

  onCancel(): void {
    // User cancelled - dismiss dialog and logout
    this.store.dispatch(GuestExperienceActions.dismissTokenRefreshDialog());
    this.dialogRef.close();
  }

  onKeyPress(event: KeyboardEvent): void {
    // Only allow numeric input
    const charCode = event.which ? event.which : event.keyCode;
    if (charCode < 48 || charCode > 57) {
      event.preventDefault();
    }
  }

  onPinInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const value = input.value.replace(/\D/g, ''); // Remove non-numeric characters
    input.value = value;
    this.pinForm.patchValue({ pinCode: value });
  }
}

