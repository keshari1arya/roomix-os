import { ChangeDetectionStrategy, Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MaterialModule } from 'src/app/material.module';
import { TranslateModule } from '@ngx-translate/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Store } from '@ngrx/store';
import { AppState } from 'src/app/store/app.state';
import { ActivatedRoute, Router } from '@angular/router';
import * as GuestSpaActions from '../../../spa/store/guest-spa.actions';
import * as GuestSpaSelectors from '../../../spa/store/guest-spa.selectors';
import { Observable } from 'rxjs';
import { take, map, switchMap } from 'rxjs/operators';
import { TreatmentResponse } from 'src/app/api-client/models';
import { TablerIconsModule } from 'angular-tabler-icons';
import { TokenService } from 'src/app/core/services/token.service';
import { GuestProfileService } from 'src/app/api-client/services/guest-profile.service';
import { BookAppointmentRequest, GenderPreference, GuestStayWindowResponse } from 'src/app/api-client/models';
import { DateTimeService } from 'src/app/core/services/date-time.service';

@Component({
    selector: 'app-guest-spa-booking',
    standalone: true,
    imports: [CommonModule, MaterialModule, TranslateModule, ReactiveFormsModule, TablerIconsModule],
    templateUrl: './guest-spa-booking.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class GuestSpaBookingComponent implements OnInit {
    private store = inject(Store<AppState>);
    private route = inject(ActivatedRoute);
    private router = inject(Router);
    private fb = inject(FormBuilder);
    private tokenService = inject(TokenService);
    private guestProfileService = inject(GuestProfileService);
    private dateTimeService = inject(DateTimeService);

    form = this.fb.group({
        treatmentId: ['', Validators.required],
        date: ['', Validators.required],
        genderPreference: [GenderPreference.$0, Validators.required],
    });

    treatmentId: string | null = null;
    slots$ = this.store.select(GuestSpaSelectors.selectGuestSpaAvailability);
    treatments$: Observable<TreatmentResponse[]> = this.store.select(GuestSpaSelectors.selectGuestSpaTreatments);
    selectedStartUtc: string | null = null;
    private treatmentDuration: number = 60; // Cache treatment duration
    minDate: Date | null = null;
    maxDate: Date | null = null;
    private stayWindow: GuestStayWindowResponse | null = null;
    // Allow only dates inside stay window
    stayDateFilter = (d: Date | null): boolean => {
        if (!d) return false;
        if (!this.minDate || !this.maxDate) return true;
        const day = new Date(Date.UTC(d.getFullYear(), d.getMonth(), d.getDate()));
        const min = new Date(Date.UTC(this.minDate.getFullYear(), this.minDate.getMonth(), this.minDate.getDate()));
        const max = new Date(Date.UTC(this.maxDate.getFullYear(), this.maxDate.getMonth(), this.maxDate.getDate()));
        return day >= min && day <= max;
    };

    ngOnInit(): void {
        this.treatmentId = this.route.snapshot.queryParamMap.get('treatmentId');
        // Load stay window and set datepicker constraints
        const hotelId = this.tokenService.getHotelId();
        const roomId = this.tokenService.getRoomId();
        if (!hotelId || !roomId) {
            this.router.navigate(['/guest/pin']);
            return;
        }
        // Load treatments list for dropdown
        this.store.dispatch(GuestSpaActions.loadTreatments({ hotelId }));
        // Dispatch stay window load via NgRx
        this.store.dispatch(GuestSpaActions.loadStayWindow({ hotelId, roomId }));
        // Bind datepicker min/max to store stay window
        this.store.select(GuestSpaSelectors.selectGuestSpaStayWindow).subscribe(win => {
            if (!win || !win.checkInDate || !win.checkOutDate) return;
            const ci = new Date(win.checkInDate);
            const co = new Date(win.checkOutDate);
            this.minDate = new Date(ci.getFullYear(), ci.getMonth(), ci.getDate());
            const max = new Date(co.getFullYear(), co.getMonth(), co.getDate());
            max.setDate(max.getDate() - 1);
            this.maxDate = max;
        });
        // Preselect treatment if query param present
        if (this.treatmentId) {
            this.form.patchValue({ treatmentId: this.treatmentId });
            // Update cached treatment duration
            this.treatments$.pipe(take(1)).subscribe(treatments => {
                const treatment = treatments.find(t => t.id === this.treatmentId);
                this.treatmentDuration = treatment?.durationMinutes || 60;
            });
        }
    }

    formatTime(isoUtc: string): Observable<string> {
        if (!isoUtc) return new Observable(observer => observer.next(''));
        return this.dateTimeService.formatTime(isoUtc, 'hh:mm a');
    }

    getSlotEndTime(startUtc: string, treatmentDurationMinutes: number): string {
        const start = new Date(startUtc);
        const end = new Date(start);
        end.setUTCMinutes(end.getUTCMinutes() + treatmentDurationMinutes);
        return end.toISOString();
    }

    getFormattedTimeRange(startUtc: string | null | undefined): string {
        if (!startUtc) return '';
        
        const start = new Date(startUtc);
        const end = new Date(start);
        end.setUTCMinutes(end.getUTCMinutes() + this.treatmentDuration);
        
        // Format using synchronous format method
        const startTime = this.dateTimeService.format(startUtc, 'hh:mm a');
        const endTime = this.dateTimeService.format(end.toISOString(), 'hh:mm a');
        return `${startTime} - ${endTime}`;
    }

    formatTimeRange(startUtc: string): Observable<string> {
        if (!startUtc) return new Observable(observer => observer.next(''));
        
        const treatmentId = this.form.get('treatmentId')?.value as string | null;
        if (!treatmentId) {
            // No treatment selected - show start time only
            return this.formatTime(startUtc);
        }

        // Get treatment duration and calculate end time
        return this.treatments$.pipe(
            take(1),
            switchMap(treatments => {
                const treatment = treatments.find(t => t.id === treatmentId);
                if (!treatment) {
                    return this.formatTime(startUtc);
                }

                const duration = treatment.durationMinutes || 60;
                const endTime = this.getSlotEndTime(startUtc, duration);
                return this.dateTimeService.formatTimeRange(startUtc, endTime);
            })
        );
    }

    onDateChange(date: Date | null): void {
        if (!date) return;
        const hotelId = this.tokenService.getHotelId();
        if (!hotelId) {
            this.router.navigate(['/guest/pin']);
            return;
        }
        // Gate by stay window (normalize to UTC date-only)
        const day = new Date(Date.UTC(date.getFullYear(), date.getMonth(), date.getDate()));
        if (this.minDate) {
            const min = new Date(Date.UTC(this.minDate.getFullYear(), this.minDate.getMonth(), this.minDate.getDate()));
            if (day < min) return;
        }
        if (this.maxDate) {
            const max = new Date(Date.UTC(this.maxDate.getFullYear(), this.maxDate.getMonth(), this.maxDate.getDate()));
            if (day > max) return;
        }
        const y = date.getFullYear();
        const m = (date.getMonth() + 1).toString().padStart(2, '0');
        const d = date.getDate().toString().padStart(2, '0');
        const dateStr = `${y}-${m}-${d}`;
        this.selectedStartUtc = null;
        const treatmentId = this.form.get('treatmentId')?.value as string | null;
        this.store.dispatch(GuestSpaActions.loadAvailability({ 
            hotelId, 
            date: dateStr, 
            treatmentId: treatmentId || undefined 
        }));
    }

    selectSlot(startUtc: string | Date | null): void {
        if (!startUtc) {
            this.selectedStartUtc = null;
            return;
        }
        // Normalize to ISO string for comparison
        const normalized = typeof startUtc === 'string' ? startUtc : startUtc.toISOString();
        this.selectedStartUtc = normalized;
    }

    isSlotSelected(slot: { startUtc?: string | Date | null }): boolean {
        if (!slot.startUtc || !this.selectedStartUtc) return false;
        // Normalize both to ISO strings for comparison
        const slotValue = typeof slot.startUtc === 'string' ? slot.startUtc : slot.startUtc.toISOString();
        return this.selectedStartUtc === slotValue;
    }

    onTreatmentChange(id: string): void {
        this.treatmentId = id;
        this.form.patchValue({ treatmentId: id });
        
        // Update cached treatment duration
        this.treatments$.pipe(take(1)).subscribe(treatments => {
            const treatment = treatments.find(t => t.id === id);
            this.treatmentDuration = treatment?.durationMinutes || 60;
        });
        
        // Reload availability with new treatmentId if date is already selected
        const dateValue = this.form.get('date')?.value;
        if (dateValue) {
            const hotelId = this.tokenService.getHotelId();
            if (hotelId) {
                // Handle both Date object and string date values
                let date: Date;
                if (dateValue && typeof dateValue === 'object' && 'getFullYear' in dateValue) {
                    date = dateValue as Date;
                } else {
                    date = new Date(dateValue as string);
                }
                const y = date.getFullYear();
                const m = (date.getMonth() + 1).toString().padStart(2, '0');
                const d = date.getDate().toString().padStart(2, '0');
                const dateStr = `${y}-${m}-${d}`;
                this.selectedStartUtc = null;
                this.store.dispatch(GuestSpaActions.loadAvailability({ 
                    hotelId, 
                    date: dateStr, 
                    treatmentId: id 
                }));
            }
        }
    }

    book(): void {
        if (!this.form.valid || !this.selectedStartUtc) return;
        const startUtc = this.selectedStartUtc;
        const hotelId = this.tokenService.getHotelId();
        if (!hotelId) {
            this.router.navigate(['/guest/pin']);
            return;
        }
        const request: BookAppointmentRequest = {
            treatmentId: this.form.value.treatmentId as string,
            desiredStartUtc: startUtc,
            genderPreference: this.form.value.genderPreference ?? GenderPreference.$0,
        };
        this.store.dispatch(GuestSpaActions.bookAppointment({ hotelId, request }));
    }

    goBack(): void {
        this.router.navigate(['/guest/spa']);
    }
}

