import { Component, ChangeDetectionStrategy, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { Store } from '@ngrx/store';
import { Observable, Subject, takeUntil } from 'rxjs';
import { TranslateModule } from '@ngx-translate/core';

import { AppState } from 'src/app/store/app.state';
import * as GuestExperienceActions from '../../store/guest-experience.actions';
import * as GuestExperienceSelectors from '../../store/guest-experience.selectors';
import { GuestLoginSessionResponse, HotelAndRoomResponse } from 'src/app/api-client/models';

@Component({
  selector: 'app-pin-entry',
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
    MatSnackBarModule,
    TranslateModule
  ],
  templateUrl: './pin-entry.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PinEntryComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  pinForm: FormGroup;
  qrCodeData: string | null = null;
  isLoading$: Observable<boolean>;
  error$: Observable<string | null>;
  session$: Observable<GuestLoginSessionResponse | null>;
  hotelAndRoom$: Observable<HotelAndRoomResponse | null>;

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private store: Store<AppState>,
    private snackBar: MatSnackBar
  ) {
    this.pinForm = this.fb.group({
      qrCodeData: ['', [Validators.required]],
      pinCode: ['', [Validators.required, Validators.minLength(4), Validators.maxLength(4)]]
    });

    this.isLoading$ = this.store.select(GuestExperienceSelectors.selectIsLoading);
    this.error$ = this.store.select(GuestExperienceSelectors.selectError);
    this.session$ = this.store.select(GuestExperienceSelectors.selectSession);
    this.hotelAndRoom$ = this.store.select(GuestExperienceSelectors.selectHotelAndRoom);
  }

  ngOnInit(): void {
    // Clear any previous session data (but preserve hotel/room info in localStorage)
    this.store.dispatch(GuestExperienceActions.clearSession());

    // First, check localStorage for existing hotel/room info
    // This allows the PIN entry page to show the same hotel/room when session expires
    const storedHotelName = localStorage.getItem('guest_hotel_name');
    const storedRoomNumber = localStorage.getItem('guest_room_number');
    const storedQrCodeData = localStorage.getItem('guest_qr_code_data');

    if (storedHotelName && storedRoomNumber) {
      // Load hotel/room info from localStorage into the store
      const hotelAndRoom: HotelAndRoomResponse = {
        hotelName: storedHotelName,
        roomNumber: storedRoomNumber
      };
      this.store.dispatch(GuestExperienceActions.getHotelAndRoomSuccess({ hotelAndRoom }));

      // If we have stored QR code data, use it for PIN validation
      if (storedQrCodeData) {
        this.qrCodeData = storedQrCodeData;
        this.pinForm.patchValue({ qrCodeData: storedQrCodeData });
      }
    }

    // Get QR code data from query parameters (if provided - means new QR scan)
    this.route.queryParams.pipe(takeUntil(this.destroy$)).subscribe(params => {
      const queryQrCode = params['token'] || null;

      if (queryQrCode) {
        // New QR code scanned - update the form and fetch new hotel/room info
        this.qrCodeData = queryQrCode;
        this.pinForm.patchValue({ qrCodeData: queryQrCode });
        
        // Fetch hotel/room info for the new QR code
        // This will update localStorage if it's a different QR code
        this.store.dispatch(GuestExperienceActions.getHotelAndRoom({ qrCodeData: queryQrCode }));
      }
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onSubmit(): void {
    if (this.pinForm.valid) {
      const { qrCodeData, pinCode } = this.pinForm.value;

      this.store.dispatch(GuestExperienceActions.validatePIN({
        qrCodeData: qrCodeData,
        pinCode
      }));
    }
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

  onBackToQR(): void {
    // No longer needed - guests come directly to PIN entry
    this.router.navigate(['/guest/pin']);
  }

  onForgotPIN(): void {
    this.snackBar.open(
      'Please contact reception for assistance with your PIN',
      'Close',
      { duration: 5000 }
    );
  }
}
