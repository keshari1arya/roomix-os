import { ChangeDetectionStrategy, Component, OnInit, OnDestroy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { Store } from '@ngrx/store';
import { Actions, ofType } from '@ngrx/effects';
import { Observable, Subject, combineLatest, firstValueFrom } from 'rxjs';
import { takeUntil, map, filter, take, switchMap } from 'rxjs/operators';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatChipsModule } from '@angular/material/chips';
import { MatRadioModule } from '@angular/material/radio';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';
import { AppState } from '../../../../store/app.state';
import { selectCurrentHotelId } from '../../../../store/app.selectors';
import * as SpaActions from '../../store/spa.actions';
import * as SpaSelectors from '../../store/spa.selectors';
import { TreatmentResponse, TherapistResponse, TimeSlotResponse } from '../../store/spa.models';
import { TokenService } from '../../../../core/services/token.service';
import { BookAppointmentRequest } from '../../../../api-client/models';
import { HotelTimePipe } from '../../../../pipe/hotel-time.pipe';
import { GenderPreference } from '../../../../api-client/models/gender-preference';
import { spaBookingLeadTimeValidator } from '../../../../shared/validators';

@Component({
  selector: 'app-booking-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatProgressSpinnerModule,
    MatIconModule,
    MatTooltipModule,
    MatChipsModule,
    MatRadioModule,
    TranslateModule,
    TablerIconsModule,
    HotelTimePipe
  ],
  templateUrl: './booking-form.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BookingFormComponent implements OnInit, OnDestroy {
  private store = inject(Store<AppState>);
  private actions$ = inject(Actions);
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private tokenService = inject(TokenService);
  private destroy$ = new Subject<void>();

  bookingForm!: FormGroup;

  // Observables
  treatments$: Observable<TreatmentResponse[]> = this.store.select(SpaSelectors.selectTreatments);
  therapists$: Observable<TherapistResponse[]> = this.store.select(SpaSelectors.selectTherapists);
  availability$: Observable<TimeSlotResponse[]> = this.store.select(SpaSelectors.selectAvailability);
  loading$: Observable<boolean> = this.store.select(SpaSelectors.selectLoading);

  // Selected values
  selectedTreatment: TreatmentResponse | null = null;
  selectedTherapist: TherapistResponse | null = null;
  selectedDate: Date | null = null;
  selectedTimeSlot: TimeSlotResponse | null = null;
  availableTimeSlots: TimeSlotResponse[] = [];

  // Guest session data
  guestSessionId: string | null = null;
  hotelId$: Observable<string | null> = this.store.select(selectCurrentHotelId);
  hotelId: string | null = null;

  // Enums for template
  GenderPreference = GenderPreference;

  async ngOnInit(): Promise<void> {
    this.loadSessionData();
    this.initializeForm();
    await this.loadInitialData();

    // Load treatment from route if provided
    const params = await firstValueFrom(this.route.queryParams.pipe(take(1)));
    const treatmentId = params['treatmentId'];
    if (treatmentId && this.hotelId) {
      const treatments = await firstValueFrom(this.treatments$.pipe(
        filter(t => t.length > 0),
        take(1)
      ));
      const treatment = treatments.find(t => t.id === treatmentId);
      if (treatment) {
        this.onTreatmentSelected(treatment);
      }
    }
  }

  private async loadSessionData(): Promise<void> {
    this.guestSessionId = this.tokenService.getGuestId(); // Using guestId as sessionId

    // Get hotelId from token service first, then fallback to store
    const tokenHotelId = this.tokenService.getHotelId();
    if (tokenHotelId) {
      this.hotelId = tokenHotelId;
    } else {
      // Fallback to store
      this.hotelId = await firstValueFrom(this.hotelId$.pipe(
        filter(id => !!id),
        take(1)
      ));
    }

    if (!this.guestSessionId) {
      this.router.navigate(['/guest/pin']);
    }
  }

  private initializeForm(): void {
    this.bookingForm = this.fb.group({
      treatmentId: ['', Validators.required],
      variantId: [null],
      therapistId: [null],
      genderPreference: [GenderPreference.$0], // NoPreference = 0
      desiredStartUtc: ['', [Validators.required, spaBookingLeadTimeValidator(2)]], // Default 2 hours lead time
      customizationNotes: ['', [Validators.maxLength(200)]],
    });
  }

  private async loadInitialData(): Promise<void> {
    // Wait for hotelId to be available before loading data
    const hotelId = await firstValueFrom(this.hotelId$.pipe(
      filter(id => !!id),
      take(1)
    ));
    this.hotelId = hotelId;
    if (hotelId) {
      this.store.dispatch(SpaActions.loadTreatments({ hotelId }));
    }
  }

  onTreatmentSelected(treatment: TreatmentResponse): void {
    this.selectedTreatment = treatment;
    this.bookingForm.patchValue({ treatmentId: treatment.id });

    // Load therapists for this treatment - need hotelId
    if (this.hotelId) {
      this.store.dispatch(SpaActions.loadTherapists({ hotelId: this.hotelId, treatmentId: treatment.id || undefined }));
    }

    // Reset dependent fields
    this.selectedTherapist = null;
    this.selectedTimeSlot = null;
    this.availableTimeSlots = [];
    this.bookingForm.patchValue({ therapistId: null, desiredStartUtc: '' });
  }

  async onTherapistSelected(therapistId: string): Promise<void> {
    if (!therapistId) {
      this.selectedTherapist = null;
      return;
    }

    const therapists = await firstValueFrom(this.therapists$.pipe(take(1)));
    this.selectedTherapist = therapists.find(t => t.id === therapistId) || null;
    this.loadAvailability();
  }

  onDateSelected(date: Date): void {
    this.selectedDate = date;
    this.loadAvailability();
  }

  private loadAvailability(): void {
    if (!this.selectedTreatment || !this.selectedTherapist || !this.selectedDate || !this.hotelId) {
      return;
    }

    const dateStr = this.selectedDate.toISOString().split('T')[0];
    this.store.dispatch(SpaActions.loadAvailability({
      hotelId: this.hotelId,
      therapistId: this.selectedTherapist.id || '',
      date: dateStr
    }));

    // Update available slots when availability changes
    this.availability$.pipe(takeUntil(this.destroy$)).subscribe(slots => {
      this.availableTimeSlots = slots;
    });
  }

  onTimeSlotSelected(timeUtc: string): void {
    // Find the slot from available slots
    const slot = this.availableTimeSlots.find(s => s.startUtc === timeUtc);
    if (slot) {
      this.selectedTimeSlot = slot;
    }
    // The form value is already set by mat-select
  }

  onSubmit(): void {
    if (this.bookingForm.invalid || !this.guestSessionId || !this.hotelId) {
      return;
    }

    const formValue = this.bookingForm.value;
    const request: BookAppointmentRequest = {
      treatmentId: formValue.treatmentId,
      variantId: formValue.variantId || null,
      therapistId: formValue.therapistId || undefined,
      genderPreference: formValue.genderPreference || GenderPreference.$0, // NoPreference = 0
      desiredStartUtc: formValue.desiredStartUtc,
      customizationNotes: formValue.customizationNotes || null,
      guestSessionId: this.guestSessionId,
    };

    // Note: hotelId is set in the effect, not in the request
    this.store.dispatch(SpaActions.bookAppointment({ hotelId: this.hotelId!, request }));

    // Navigate to catalog on success
    this.actions$.pipe(
      ofType(SpaActions.bookAppointmentSuccess),
      take(1),
      takeUntil(this.destroy$)
    ).subscribe(() => {
      setTimeout(() => {
        this.router.navigate(['/spa/catalog']);
      }, 1000);
    });
  }

  onCancel(): void {
    this.router.navigate(['/spa/catalog']);
  }

  getTreatmentDisplayName(treatment: TreatmentResponse): string {
    return treatment.name || 'Unknown Treatment';
  }

  getTherapistDisplayName(therapist: TherapistResponse): string {
    return therapist.fullName || 'Unknown Therapist';
  }

  getSlotEndTime(startUtc: string, treatmentDurationMinutes: number): string {
    const start = new Date(startUtc);
    const end = new Date(start);
    end.setUTCMinutes(end.getUTCMinutes() + treatmentDurationMinutes);
    return end.toISOString();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
