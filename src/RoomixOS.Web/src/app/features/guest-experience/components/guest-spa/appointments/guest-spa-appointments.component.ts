import { ChangeDetectionStrategy, Component, inject, OnInit } from '@angular/core';
import { CommonModule, NgFor, NgIf, DatePipe } from '@angular/common';
import { MaterialModule } from 'src/app/material.module';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';
import { Store } from '@ngrx/store';
import { AppState } from 'src/app/store/app.state';
import * as GuestSpaSelectors from '../../../spa/store/guest-spa.selectors';
import * as GuestSpaActions from '../../../spa/store/guest-spa.actions';
import { Observable } from 'rxjs';
import { AppointmentResponse } from 'src/app/api-client/models';
import { TokenService } from 'src/app/core/services/token.service';
import { RouterModule, ActivatedRoute } from '@angular/router';
import { filter, take } from 'rxjs/operators';
import { MatDialog } from '@angular/material/dialog';
import { GuestSpaRatingDialogComponent, RatingDialogData, RatingDialogResult } from '../rating/guest-spa-rating-dialog.component';
import { HotelDateTimePipe } from 'src/app/pipe/hotel-date-time.pipe';

@Component({
    selector: 'app-guest-spa-appointments',
    standalone: true,
    imports: [CommonModule, MaterialModule, TranslateModule, RouterModule, TablerIconsModule, HotelDateTimePipe],
    templateUrl: './guest-spa-appointments.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
    providers: [DatePipe]
})
export class GuestSpaAppointmentsComponent implements OnInit {
    private store = inject(Store<AppState>);
    private tokenService = inject(TokenService);
    private route = inject(ActivatedRoute);
    private dialog = inject(MatDialog);

    appointments$: Observable<AppointmentResponse[]> = this.store.select(GuestSpaSelectors.selectGuestSpaMyAppointments);
    loading$: Observable<boolean> = this.store.select(GuestSpaSelectors.selectGuestSpaLoading);
    highlightedAppointmentId: string | null = null;

    ngOnInit(): void {
        const hotelId = this.tokenService.getHotelId();
        if (hotelId) {
            this.store.dispatch(GuestSpaActions.loadMyAppointments({ hotelId }));
        }

        // Check for appointmentId query param (from booking success navigation)
        this.route.queryParams.pipe(
            filter(params => !!params['appointmentId']),
            take(1)
        ).subscribe(params => {
            this.highlightedAppointmentId = params['appointmentId'];
        });
    }

    canCancel(appt: AppointmentResponse): boolean {
        if (!appt || appt.status !== 0 /* Pending */) return false;
        const nowPlus24h = new Date(Date.now() + 24 * 60 * 60 * 1000);
        return new Date(appt.startUtc as any) > nowPlus24h;
    }

    statusLabel(appt: AppointmentResponse): string {
        switch (appt.status) {
            case 0: return 'GUEST.SPA.STATUS.PENDING';
            case 1: return 'GUEST.SPA.STATUS.CONFIRMED';
            case 3: return 'GUEST.SPA.STATUS.COMPLETED';
            case 4: return 'GUEST.SPA.STATUS.CANCELLED';
            default: return 'GUEST.SPA.STATUS.UNKNOWN';
        }
    }

    statusColor(appt: AppointmentResponse): 'primary' | 'accent' | 'warn' | undefined {
        switch (appt.status) {
            case 0: return 'primary';
            case 1: return 'accent';
            case 3: return 'accent';
            case 4: return 'warn';
            default: return undefined;
        }
    }

    cancel(appt: AppointmentResponse): void {
        const hotelId = this.tokenService.getHotelId();
        if (!hotelId || !appt.id) return;
        if (!confirm('Cancel this appointment?')) return;
        this.store.dispatch(GuestSpaActions.cancelAppointment({ hotelId, appointmentId: appt.id }));
    }

    isHighlighted(appt: AppointmentResponse): boolean {
        return this.highlightedAppointmentId === appt.id;
    }

    canRate(appt: AppointmentResponse): boolean {
        // Status 3 = Completed, and no rating yet
        return appt.status === 3 && !appt.rating && appt.canRate === true;
    }

    hasRating(appt: AppointmentResponse): boolean {
        return !!appt.rating && appt.rating > 0;
    }

    getRatingStars(appt: AppointmentResponse): number[] {
        const rating = appt.rating || 0;
        return Array.from({ length: 5 }, (_, i) => i < rating ? 1 : 0);
    }

    openRatingDialog(appt: AppointmentResponse): void {
        const dialogData: RatingDialogData = { appointment: appt };
        const dialogRef = this.dialog.open(GuestSpaRatingDialogComponent, {
            width: '500px',
            data: dialogData
        });

        dialogRef.afterClosed().subscribe((result: RatingDialogResult | undefined) => {
            if (result?.success && appt.id) {
                const hotelId = this.tokenService.getHotelId();
                if (hotelId) {
                    this.store.dispatch(GuestSpaActions.rateAppointment({
                        hotelId,
                        appointmentId: appt.id,
                        rating: result.rating,
                        review: result.review
                    }));
                }
            }
        });
    }
}


