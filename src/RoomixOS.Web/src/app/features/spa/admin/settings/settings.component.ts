import { ChangeDetectionStrategy, Component, inject, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MaterialModule } from '../../../../material.module';
import { IconModule } from '../../../../icon/icon.module';
import { SpaFacade } from '../../shared/facades/spa.facade';
import { Store } from '@ngrx/store';
import { AppState } from '../../../../store/app.state';
import { selectCurrentHotelId } from '../../../../store/app.selectors';
import { Observable, Subject, firstValueFrom } from 'rxjs';
import { take, filter, takeUntil } from 'rxjs/operators';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { TablerIconsModule } from 'angular-tabler-icons';

@Component({
  selector: 'app-spa-admin-settings',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MaterialModule,
    IconModule,
    MatDatepickerModule,
    MatNativeDateModule,
    TablerIconsModule,
  ],
  templateUrl: './settings.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SettingsComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  private fb = inject(FormBuilder);
  private spaFacade = inject(SpaFacade);
  private store = inject(Store<AppState>);

  selectedDayCapacity$: Observable<{ date: string, maxTherapists: number | null, isClosed: boolean, effectiveCap: number, isOverride: boolean } | undefined>;
  spaSettings$: Observable<{ defaultMaxTherapists: number; bookingLeadTimeHours: number; cancellationWindowHours: number } | undefined>;
  hotelId$: Observable<string | null>;

  dayCapacityForm: FormGroup;
  spaSettingsForm: FormGroup;

  constructor() {
    this.hotelId$ = this.store.select(selectCurrentHotelId);
    this.selectedDayCapacity$ = this.spaFacade.selectedDayCapacity$;
    this.spaSettings$ = this.spaFacade.spaSettings$;

    this.dayCapacityForm = this.fb.group({
      date: ['', Validators.required],
      maxTherapists: [null, [Validators.min(0)]],
      isClosed: [false],
    });

    this.spaSettingsForm = this.fb.group({
      defaultMaxTherapists: ['', [Validators.required, Validators.min(1), Validators.max(100)]],
      bookingLeadTimeHours: ['', [Validators.required, Validators.min(1), Validators.max(168)]],
      cancellationWindowHours: ['', [Validators.required, Validators.min(0), Validators.max(168)]]
    });
  }

  async ngOnInit(): Promise<void> {
    const hotelId = await firstValueFrom(this.hotelId$.pipe(take(1)));
    if (hotelId) {
      // Load unified spa settings
      this.spaFacade.loadSpaSettings(hotelId);
      
      // Subscribe to settings changes to populate form
      this.spaFacade.spaSettings$.pipe(
        filter(s => s !== undefined),
        takeUntil(this.destroy$)
      ).subscribe(settings => {
        if (settings) {
          this.spaSettingsForm.patchValue({
            defaultMaxTherapists: settings.defaultMaxTherapists,
            bookingLeadTimeHours: settings.bookingLeadTimeHours,
            cancellationWindowHours: settings.cancellationWindowHours
          }, { emitEvent: false });
        }
      });
    }

    // Populate form when day capacity is loaded
    this.selectedDayCapacity$.pipe(takeUntil(this.destroy$)).subscribe(cap => {
      if (cap && cap.date) {
        const date = new Date(cap.date);
        this.dayCapacityForm.patchValue({
          date: date,
          maxTherapists: cap.maxTherapists ?? null,
          isClosed: cap.isClosed ?? false
        }, { emitEvent: false });
      } else if (cap === undefined && this.dayCapacityForm.value.date) {
        // Override was deleted, reset form fields but keep the date
        this.dayCapacityForm.patchValue({
          maxTherapists: null,
          isClosed: false
        }, { emitEvent: false });
      }
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  async saveSpaSettings(): Promise<void> {
    if (!this.spaSettingsForm.valid) return;
    const hotelId = await firstValueFrom(this.hotelId$.pipe(take(1)));
    if (!hotelId) return;
    const formValue = this.spaSettingsForm.value;
    this.spaFacade.updateSpaSettings(hotelId, {
      defaultMaxTherapists: formValue.defaultMaxTherapists,
      bookingLeadTimeHours: formValue.bookingLeadTimeHours,
      cancellationWindowHours: formValue.cancellationWindowHours
    });
  }

  async onDateSelected(): Promise<void> {
    const date = this.dayCapacityForm.value.date;
    if (!date) return;
    const hotelId = await firstValueFrom(this.hotelId$.pipe(take(1)));
    if (!hotelId) return;
    const dateStr = this.formatDateForApi(date);
    this.spaFacade.loadDayCapacity(hotelId, dateStr);
  }

  async saveDayCapacity(): Promise<void> {
    if (!this.dayCapacityForm.valid || !this.dayCapacityForm.value.date) return;
    const formValue = this.dayCapacityForm.value;
    const hotelId = await firstValueFrom(this.hotelId$.pipe(take(1)));
    if (!hotelId) return;
    const dateStr = this.formatDateForApi(formValue.date);
    const maxTherapists = formValue.maxTherapists && formValue.maxTherapists > 0 ? formValue.maxTherapists : undefined;
    const isClosed = formValue.isClosed ? true : undefined;
    this.spaFacade.upsertDayCapacity(hotelId, dateStr, maxTherapists, isClosed);
  }

  async clearDayCapacityOverride(): Promise<void> {
    const date = this.dayCapacityForm.value.date;
    if (!date) return;
    const hotelId = await firstValueFrom(this.hotelId$.pipe(take(1)));
    if (!hotelId) return;
    const dateStr = this.formatDateForApi(date);
    this.spaFacade.deleteDayCapacity(hotelId, dateStr);
    // Reload capacity to show default values
    setTimeout(() => {
      this.spaFacade.loadDayCapacity(hotelId, dateStr);
    }, 500);
  }

  private formatDateForApi(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }
}
