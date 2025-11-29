import { ChangeDetectionStrategy, Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { MaterialModule } from 'src/app/material.module';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';
import * as GuestSpaActions from '../../../spa/store/guest-spa.actions';
import * as GuestSpaSelectors from '../../../spa/store/guest-spa.selectors';
import { Store } from '@ngrx/store';
import { AppState } from 'src/app/store/app.state';
import { Observable } from 'rxjs';
import { TreatmentResponse } from 'src/app/features/spa/store/spa.models';
import { TokenService } from 'src/app/core/services/token.service';
import { AppointmentResponse } from 'src/app/api-client/models';

@Component({
    selector: 'app-guest-spa-selection',
    standalone: true,
    imports: [CommonModule, MaterialModule, TranslateModule, TablerIconsModule, RouterModule],
    templateUrl: './guest-spa-selection.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class GuestSpaSelectionComponent implements OnInit {
    private store = inject(Store<AppState>);
    private router = inject(Router);
    private tokenService = inject(TokenService);

    treatments$: Observable<TreatmentResponse[]> = this.store.select(GuestSpaSelectors.selectGuestSpaTreatments);
    myAppointments$: Observable<AppointmentResponse[]> = this.store.select(GuestSpaSelectors.selectGuestSpaMyAppointments);
    private hotelId: string | null = null;

    ngOnInit(): void {
        this.hotelId = this.tokenService.getHotelId();
        if (!this.hotelId) {
            this.router.navigate(['/guest/pin']);
            return;
        }
        this.store.dispatch(GuestSpaActions.loadTreatments({ hotelId: this.hotelId }));
        this.store.dispatch(GuestSpaActions.loadMyAppointments({ hotelId: this.hotelId }));
    }

    bookNow(treatment: TreatmentResponse): void {
        this.router.navigate(['/guest/spa/booking'], { queryParams: { treatmentId: treatment.id } });
    }

    openDetails(treatment: TreatmentResponse): void {
        if (treatment.id)
            this.router.navigate(['/guest/spa/treatments', treatment.id]);
    }

    goBack(): void {
        this.router.navigate(['/guest/dashboard']);
    }
}



