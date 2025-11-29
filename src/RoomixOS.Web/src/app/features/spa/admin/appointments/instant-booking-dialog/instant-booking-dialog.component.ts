import { ChangeDetectionStrategy, ChangeDetectorRef, Component, Inject, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatIconModule } from '@angular/material/icon';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatRadioModule } from '@angular/material/radio';
import { MatDividerModule } from '@angular/material/divider';
import { Store } from '@ngrx/store';
import { Observable, Subject } from 'rxjs';
import { debounceTime, distinctUntilChanged, filter, map, startWith, takeUntil, withLatestFrom } from 'rxjs/operators';
import { SpaFacade } from '../../../shared/facades/spa.facade';
import { AppointmentResponse, InstantBookAppointmentBody, TimeSlotResponse, TreatmentResponse, TreatmentVariantResponse } from '../../../store/spa.models';
import { AppState } from '../../../../../store/app.state';
import { Room, RoomStatus } from '../../../../hotel/models/hotel.models';
import * as HotelSelectors from '../../../../hotel/store/hotel.selectors';
import * as HotelActions from '../../../../hotel/store/hotel.actions';
import { MatTooltipModule } from '@angular/material/tooltip';
import { HotelsGuestManagementService } from '../../../../../api-client/services/hotels-guest-management.service';
import { GuestResponse } from '../../../../../api-client/models/guest-response';
import { HotelTimePipe } from '../../../../../pipe/hotel-time.pipe';
import { DateTimeService } from '../../../../../core/services/date-time.service';

interface InstantBookingDialogData {
  hotelId: string;
}

@Component({
  selector: 'app-instant-booking-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatIconModule,
    MatCheckboxModule,
    MatProgressSpinnerModule,
    MatRadioModule,
    MatDividerModule,
    MatTooltipModule,
    HotelTimePipe
  ],
  templateUrl: './instant-booking-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class InstantBookingDialogComponent implements OnInit, OnDestroy {
  readonly hotelId: string;

  form: FormGroup;

  readonly treatments$ = this.facade.treatments$;
  readonly therapists$ = this.facade.therapists$;
  readonly availability$ = this.facade.instantAvailability$;
  readonly availabilityLoading$ = this.facade.instantAvailabilityLoading$;
  readonly availabilityError$ = this.facade.instantAvailabilityError$;
  readonly bookingSaving$ = this.facade.instantBookingSaving$;
  readonly bookingError$ = this.facade.instantBookingError$;
  readonly bookingSuccess$ = this.facade.instantBookingSuccess$;
  readonly rooms$: Observable<Room[]> = this.store.select(HotelSelectors.selectRooms).pipe(
    map(rooms => rooms
      .filter(room => room.status === RoomStatus.$1)
      .sort((a, b) => (a.roomNumber || '').localeCompare(b.roomNumber || '')))
  );

  treatmentVariants: TreatmentVariantResponse[] = [];
  private selectedTreatment: TreatmentResponse | undefined;

  get currentTreatment(): TreatmentResponse | null {
    return this.selectedTreatment ?? null;
  }
  private destroy$ = new Subject<void>();

  constructor(
    private fb: FormBuilder,
    private facade: SpaFacade,
    private dialogRef: MatDialogRef<InstantBookingDialogComponent>,
    private store: Store<AppState>,
    private cdr: ChangeDetectorRef,
    private hotelsGuestManagementService: HotelsGuestManagementService,
    private dateTimeService: DateTimeService,
    @Inject(MAT_DIALOG_DATA) data: InstantBookingDialogData
  ) {
    this.hotelId = data.hotelId;
    this.form = this.fb.group({
      treatmentId: ['', Validators.required],
      variantId: [null],
      therapistId: [null],
      date: [new Date(), Validators.required],
      timeSlot: ['', Validators.required],
      roomId: [null],
      guestName: ['', []],
      guestPhone: ['', []],
      guestEmail: ['', [Validators.email]],
      customizationNotes: ['', [Validators.maxLength(200)]],
      notifyGuest: [true]
    });
  }

  ngOnInit(): void {
    this.facade.resetInstantBookingState();
    this.facade.loadTreatments(this.hotelId);
    this.store.dispatch(HotelActions.loadRooms({ hotelId: this.hotelId }));

    this.setupSubscriptions();
  }

  private hotelTimezone: string | null = null;

  private setupSubscriptions(): void {
    this.dateTimeService.getHotelTimezone()
      .pipe(takeUntil(this.destroy$))
      .subscribe((tz) => {
        this.hotelTimezone = tz;
      });

    const treatmentControl = this.form.get('treatmentId');
    const variantControl = this.form.get('variantId');
    const therapistControl = this.form.get('therapistId');
    const dateControl = this.form.get('date');
    const roomControl = this.form.get('roomId');

    if (treatmentControl) {
      treatmentControl.valueChanges.pipe(
        takeUntil(this.destroy$),
        debounceTime(150),
        distinctUntilChanged(),
        withLatestFrom(this.treatments$)
      ).subscribe(([treatmentId, treatments]) => {
        this.selectedTreatment = treatments.find(t => t.id === treatmentId);
        this.treatmentVariants = this.selectedTreatment?.variants ?? [];

        const defaultVariant = this.selectedTreatment?.variants?.find(v => v.isDefault)?.id ?? null;
        variantControl?.setValue(defaultVariant, { emitEvent: false });

        if (typeof treatmentId === 'string' && treatmentId) {
          this.facade.loadTherapists(this.hotelId, treatmentId);
        }

        this.form.patchValue({ timeSlot: '' }, { emitEvent: false });
        this.triggerAvailability();
        this.cdr.markForCheck();
      });
    }

    if (variantControl) {
      variantControl.valueChanges.pipe(
        takeUntil(this.destroy$),
        distinctUntilChanged()
      ).subscribe(() => {
        this.form.patchValue({ timeSlot: '' }, { emitEvent: false });
        this.triggerAvailability();
      });
    }

    if (therapistControl) {
      therapistControl.valueChanges.pipe(
        takeUntil(this.destroy$),
        distinctUntilChanged()
      ).subscribe(() => {
        this.form.patchValue({ timeSlot: '' }, { emitEvent: false });
        this.triggerAvailability();
      });
    }

    if (dateControl) {
      dateControl.valueChanges.pipe(
        takeUntil(this.destroy$),
        distinctUntilChanged()
      ).subscribe(() => {
        this.form.patchValue({ timeSlot: '' }, { emitEvent: false });
        this.triggerAvailability();
      });
    }

    if (roomControl) {
      roomControl.valueChanges
        .pipe(takeUntil(this.destroy$))
        .subscribe(roomId => {
          const isWalkIn = !roomId;
          const guestNameControl = this.form.get('guestName');
          const guestPhoneControl = this.form.get('guestPhone');
          if (!guestNameControl || !guestPhoneControl) {
            return;
          }

          if (isWalkIn) {
            guestNameControl.setValidators([Validators.required, Validators.maxLength(200)]);
            guestPhoneControl.setValidators([Validators.required, Validators.maxLength(50)]);
            guestNameControl.setValue('');
            guestPhoneControl.setValue('');
            this.form.get('guestEmail')?.setValue('');
          } else {
            guestNameControl.clearValidators();
            guestPhoneControl.clearValidators();
            this.prefillGuestFromRoom(roomId as string, guestNameControl, guestPhoneControl);
          }

          guestNameControl.updateValueAndValidity({ emitEvent: false });
          guestPhoneControl.updateValueAndValidity({ emitEvent: false });
          this.cdr.markForCheck();
        });

      const initialRoomId = roomControl.value;
      if (!initialRoomId) {
        this.form.get('guestName')?.setValidators([Validators.required, Validators.maxLength(200)]);
        this.form.get('guestPhone')?.setValidators([Validators.required, Validators.maxLength(50)]);
      } else {
        this.form.get('guestName')?.clearValidators();
        this.form.get('guestPhone')?.clearValidators();
        this.prefillGuestFromRoom(initialRoomId as string, this.form.get('guestName')!, this.form.get('guestPhone')!);
      }
      this.form.get('guestName')?.updateValueAndValidity({ emitEvent: false });
      this.form.get('guestPhone')?.updateValueAndValidity({ emitEvent: false });
    }

    this.bookingSuccess$.pipe(
      takeUntil(this.destroy$),
      filter((appointment): appointment is AppointmentResponse => !!appointment)
    ).subscribe(appointment => {
      this.dialogRef.close({ appointment });
    });
  }

  private triggerAvailability(): void {
    const treatmentId = this.form.get('treatmentId')?.value;
    const date: Date | null = this.form.get('date')?.value;

    if (!treatmentId || !date) {
      return;
    }

    const therapistId = this.form.get('therapistId')?.value || undefined;
    const variantId = this.form.get('variantId')?.value || undefined;

    const formattedDate = this.formatDateForHotel(date);
    if (!formattedDate) {
      return;
    }

    this.facade.loadInstantAvailability({
      hotelId: this.hotelId,
      treatmentId,
      date: formattedDate,
      therapistId: therapistId || undefined,
      variantId: variantId || undefined
    });
  }

  private prefillGuestFromRoom(roomId: string | null, guestNameControl: AbstractControl, guestPhoneControl: AbstractControl): void {
    if (!roomId || !this.hotelId || !guestNameControl || !guestPhoneControl) {
      return;
    }

    this.hotelsGuestManagementService.apiHotelsHotelIdGuestsRoomsRoomIdCurrentGuestGet$Json({
      hotelId: this.hotelId,
      roomId
    })
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (guest: GuestResponse) => {
          if (!guest) {
            guestNameControl.setValue('');
            guestPhoneControl.setValue('');
            this.form.get('guestEmail')?.setValue('');
            this.cdr.markForCheck();
            return;
          }

          const fullName = [guest.firstName, guest.lastName].filter(Boolean).join(' ').trim();
          guestNameControl.setValue(fullName || `Guest - Room ${guest.roomNumber ?? ''}`);
          guestPhoneControl.setValue(guest.phoneNumber ?? '');
          this.form.get('guestEmail')?.setValue(guest.email ?? '');
          this.cdr.markForCheck();
        },
        error: () => {
          guestNameControl.setValue('');
          guestPhoneControl.setValue('');
          this.form.get('guestEmail')?.setValue('');
          this.cdr.markForCheck();
        }
      });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.value;
    const normalizedStartUtc = value.timeSlot ? new Date(value.timeSlot).toISOString() : null;

    if (!normalizedStartUtc) {
      this.form.get('timeSlot')?.setErrors({ required: true });
      return;
    }
    const request: InstantBookAppointmentBody = {
      treatmentId: value.treatmentId,
      variantId: value.variantId || null,
      therapistId: value.therapistId || null,
      roomId: value.roomId || null,
      startUtc: normalizedStartUtc,
      customizationNotes: value.customizationNotes || null,
      notifyGuest: value.notifyGuest,
      guestName: value.roomId ? null : (value.guestName || null),
      guestPhone: value.roomId ? null : (value.guestPhone || null),
      guestEmail: value.guestEmail || null
    };

    this.facade.createInstantBooking(this.hotelId, request);
  }

  private formatDateForHotel(date: Date): string | null {
    if (!date) {
      return null;
    }

    try {
      // Extract year, month, day from the Date object as selected by user
      // This ensures we use the date as the user sees it, regardless of timezone
      const year = date.getFullYear();
      const month = String(date.getMonth() + 1).padStart(2, '0');
      const day = String(date.getDate()).padStart(2, '0');

      return `${year}-${month}-${day}`;
    } catch {
      return null;
    }
  }

  private getBrowserTimezone(): string {
    try {
      return Intl.DateTimeFormat().resolvedOptions().timeZone;
    } catch {
      return 'UTC';
    }
  }

  getSlotEndTime(startUtc: string, treatment: TreatmentResponse | null, variantId?: string | null): string {
    if (!treatment) {
      return startUtc; // Return start time if no treatment
    }
    
    let duration = treatment.durationMinutes || 60;
    
    // Check if variant is selected and has different duration
    if (variantId) {
      const variant = treatment.variants?.find(v => v.id === variantId);
      if (variant && variant.durationMinutes) {
        duration = variant.durationMinutes;
      }
    }
    
    const start = new Date(startUtc);
    const end = new Date(start);
    end.setUTCMinutes(end.getUTCMinutes() + duration);
    return end.toISOString();
  }

  cancel(): void {
    this.dialogRef.close();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    this.facade.resetInstantBookingState();
  }
}
