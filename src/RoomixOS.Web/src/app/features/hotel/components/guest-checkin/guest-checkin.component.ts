import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Store } from '@ngrx/store';
import { Actions, ofType } from '@ngrx/effects';
import { Subject, takeUntil, first, firstValueFrom } from 'rxjs';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { MatDividerModule } from '@angular/material/divider';
import { MatChipsModule } from '@angular/material/chips';
import { MatTooltipModule } from '@angular/material/tooltip';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';

import { AppState } from '../../../../store/app.state';
import * as AppSelectors from '../../../../store/app.selectors';
import * as HotelActions from '../../store/hotel.actions';
import * as HotelSelectors from '../../store/hotel.selectors';
import { Hotel, Room, RoomStatus, getRoomStatusDisplayName, getRoomStatusColor } from '../../models/hotel.models';
import { RoomResponse, RoomType } from 'src/app/api-client/models';
import { GuestPinDialogComponent, GuestPinDialogData } from '../guest-pin-dialog/guest-pin-dialog.component';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatRadioModule } from '@angular/material/radio';
import { provideNativeDateAdapter } from '@angular/material/core';
import { DateTimeService } from '../../../../core/services/date-time.service';
import { namePatternValidator, phonePatternValidator } from '../../../../shared/validators';

@Component({
  selector: 'app-guest-checkin',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    MatDividerModule,
    MatChipsModule,
    MatTooltipModule,
    TranslateModule,
    TablerIconsModule,

    MatDatepickerModule,
    MatRadioModule,
    MatDialogModule
  ],
  templateUrl: './guest-checkin.component.html',
  providers: [
    provideNativeDateAdapter()
  ],
})
export class GuestCheckInComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  // Data
  rooms$ = this.store.select(HotelSelectors.selectRooms);
  loading$ = this.store.select(HotelSelectors.selectLoading);

  selectedRoom: Room | null = null;
  isSubmitting = false;

  // Single merged form
  guestForm: FormGroup;
  currentHotel$ = this.store.select(AppSelectors.selectCurrentHotel);

  constructor(
    private fb: FormBuilder,
    private store: Store<AppState>,
    private snackBar: MatSnackBar,
    private dialog: MatDialog,
    private actions$: Actions,
    private dateTimeService: DateTimeService
  ) {
    this.guestForm = this.fb.group({
      // Room Selection
      roomId: ['', Validators.required],

      // Personal Information (optional)
      firstName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50), namePatternValidator()]],
      lastName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50), namePatternValidator()]],
      email: ['', [Validators.required, Validators.email, Validators.maxLength(255)]],
      phoneNumber: ['', [phonePatternValidator(), Validators.maxLength(20)]],

      // Stay Information
      checkInDate: [new Date(), Validators.required],
      checkInTime: ['12:00', Validators.required], // Default check-in time (12:00 PM / noon)
      checkOutDate: ['', Validators.required],
      checkOutTime: ['11:00', Validators.required], // Default check-out time (11:00 AM)
      numberOfAdults: [1, [Validators.required, Validators.min(1), Validators.max(8)]],
      numberOfKids: [0, [Validators.min(0), Validators.max(6)]],
      numberOfPets: [0, [Validators.min(0), Validators.max(3)]],

      // Preferences
      specialRequests: ['', Validators.maxLength(500)],
      dietaryRestrictions: ['', Validators.maxLength(200)],

      // Emergency Contact
      emergencyContactName: ['', Validators.maxLength(100)],
      emergencyContactPhone: ['', [phonePatternValidator(), Validators.maxLength(20)]]
    });

    // Set default checkout date to tomorrow
    const tomorrow = new Date();
    tomorrow.setDate(tomorrow.getDate() + 1);
    this.guestForm.patchValue({
      checkOutDate: tomorrow
    });
  }

  ngOnInit(): void {
    this.store.dispatch(HotelActions.loadCurrentHotelRooms());

    // Load hotel defaults for check-in/check-out times
    this.currentHotel$.pipe(
      takeUntil(this.destroy$),
      first(hotel => !!hotel) // Wait for hotel to be available
    ).subscribe(hotel => {
      if (hotel?.checkInTimeFormatted) {
        // Use formatted time (HH:mm format from backend)
        this.guestForm.patchValue({
          checkInTime: hotel.checkInTimeFormatted
        });
      }
      if (hotel?.checkOutTimeFormatted) {
        // Use formatted time (HH:mm format from backend)
        this.guestForm.patchValue({
          checkOutTime: hotel.checkOutTimeFormatted
        });
      }
    });

    // Listen for PIN dialog action (secure - no PIN stored in state)
    this.actions$.pipe(
      ofType(HotelActions.showGuestPinDialog),
      takeUntil(this.destroy$)
    ).subscribe(action => {
      this.isSubmitting = false;

      // Open PIN dialog with the data
      const dialogData: GuestPinDialogData = {
        guestId: action.guestId,
        pinCode: action.pinCode,
        hotelName: action.hotelName,
        roomNumber: action.roomNumber,
        guestName: action.guestName
      };

      const dialogRef = this.dialog.open(GuestPinDialogComponent, {
        width: '500px',
        maxWidth: '90vw',
        data: dialogData,
        disableClose: true,
        autoFocus: true
      });

      // Reset form after dialog closes
      dialogRef.afterClosed().subscribe(() => {
        this.resetForm();
      });
    });

    // Handle check-in errors
    this.store.select(HotelSelectors.selectError)
      .pipe(takeUntil(this.destroy$))
      .subscribe(error => {
        if (error) {
          this.isSubmitting = false;
          this.snackBar.open(`Error: ${error}`, 'Close', { duration: 5000 });
        }
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onHotelChange(hotelId: string): void {
    this.selectedRoom = null;
  }

  onRoomChange(rooms: RoomResponse[], roomId: string): void {
    this.selectedRoom = rooms.find(room => room.id === roomId) || null;
  }

  async onSubmitCheckIn(): Promise<void> {
    if (!this.guestForm.valid || !this.selectedRoom) {
      this.snackBar.open('Please fill in all required fields and select a room', 'Close', { duration: 3000 });
      return;
    }

    this.isSubmitting = true;

    const formValue = this.guestForm.value;
    const currentHotel = await firstValueFrom(this.store.select(AppSelectors.selectCurrentHotel).pipe(first()));

    if (!currentHotel) {
      this.snackBar.open('No hotel selected', 'Close', { duration: 3000 });
      this.isSubmitting = false;
      return;
    }

    // Combine date + time in hotel timezone, then convert to UTC for server
    const checkInUtc = this.dateTimeService.combineDateAndTime(
      formValue.checkInDate,
      formValue.checkInTime
    );

    const checkOutUtc = this.dateTimeService.combineDateAndTime(
      formValue.checkOutDate,
      formValue.checkOutTime
    );

    // Dispatch check-in action to NgRx store with UTC ISO strings
    this.store.dispatch(HotelActions.checkInGuest({
      hotelId: currentHotel.id!,
      data: {
        hotelId: currentHotel.id!,
        roomId: formValue.roomId,
        firstName: formValue.firstName,
        lastName: formValue.lastName,
        email: formValue.email || undefined,
        phoneNumber: formValue.phoneNumber || undefined,
        checkInDate: checkInUtc,
        checkOutDate: checkOutUtc,
        specialRequests: formValue.specialRequests || undefined,
      }
    }));
  }

  onCancel(): void {
    this.resetForm();
  }

  private resetForm(): void {
    this.guestForm.reset();
    this.selectedRoom = null;

    // Reset form to initial state
    const tomorrow = new Date();
    tomorrow.setDate(tomorrow.getDate() + 1);

    // Get hotel defaults for times
    this.currentHotel$.pipe(
      takeUntil(this.destroy$),
      first(hotel => !!hotel)
    ).subscribe(hotel => {
      this.guestForm.patchValue({
        checkInDate: new Date(),
        checkInTime: hotel?.checkInTimeFormatted || '12:00',
        checkOutDate: tomorrow,
        checkOutTime: hotel?.checkOutTimeFormatted || '11:00',
        numberOfAdults: 1,
        numberOfKids: 0,
        numberOfPets: 0
      });
    });
  }

  getRoomStatusColor(status: RoomStatus | undefined): string {
    return status ? getRoomStatusColor(status) : 'default';
  }

  getRoomStatusIcon(status: RoomStatus | undefined): string {
    if (!status) return 'help-circle';
    switch (Number(status)) {
      case 0: return 'check-circle'; // Available
      case 1: return 'user'; // Occupied
      case 2: return 'alert-circle'; // Out of Order
      case 3: return 'wrench'; // Maintenance
      case 4: return 'broom'; // Cleaning
      case 5: return 'clock'; // Reserved
      case 6: return 'alert-triangle'; // Dirty
      case 7: return 'x-circle'; // Inactive
      default: return 'help-circle';
    }
  }

  getRoomTypeDisplayName(type: RoomType): string {
    switch (type) {
      case RoomType.$0: return 'Standard';
      case RoomType.$1: return 'Superior';
      case RoomType.$2: return 'Deluxe';
      case RoomType.$3: return 'Junior Suite';
      case RoomType.$4: return 'Executive Suite';
      case RoomType.$5: return 'Presidential Suite';
      case RoomType.$6: return 'Penthouse';
      case RoomType.$7: return 'Accessible';
      case RoomType.$8: return 'Family Room';
      case RoomType.$9: return 'Connecting Room';
      default: return 'Unknown';
    }
  }

  getRoomStatusDisplayName(status: RoomStatus | undefined): string {
    return status ? getRoomStatusDisplayName(status) : 'Unknown';
  }
}
