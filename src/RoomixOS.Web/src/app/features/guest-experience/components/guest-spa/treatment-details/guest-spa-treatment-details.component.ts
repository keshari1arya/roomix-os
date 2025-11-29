import { ChangeDetectionStrategy, Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { AppState } from 'src/app/store/app.state';
import * as GuestSpaSelectors from '../../../spa/store/guest-spa.selectors';
import * as GuestSpaActions from '../../../spa/store/guest-spa.actions';
import { MaterialModule } from 'src/app/material.module';
import { TranslateModule } from '@ngx-translate/core';
import { Observable, map } from 'rxjs';
import { TreatmentResponse } from 'src/app/api-client/models';
import { TokenService } from 'src/app/core/services/token.service';

@Component({
    selector: 'app-guest-spa-treatment-details',
    standalone: true,
    imports: [CommonModule, MaterialModule, TranslateModule],
    templateUrl: './guest-spa-treatment-details.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class GuestSpaTreatmentDetailsComponent implements OnInit {
    private route = inject(ActivatedRoute);
    private router = inject(Router);
    private store = inject(Store<AppState>);
    private tokenService = inject(TokenService);

    treatment$: Observable<TreatmentResponse | undefined> = this.store.select(GuestSpaSelectors.selectGuestSpaTreatments).pipe(
        map(list => list.find(x => x.id === this.route.snapshot.paramMap.get('id')))
    );

    ngOnInit(): void {
        const hotelId = this.tokenService.getHotelId();
        if (hotelId) {
            this.store.dispatch(GuestSpaActions.loadTreatments({ hotelId }));
        }
    }

    book(t: TreatmentResponse): void {
        if (t.id) this.router.navigate(['/guest/spa/booking'], { queryParams: { treatmentId: t.id } });
    }

    viewHistory(): void {
        this.router.navigate(['/guest/spa/appointments']);
    }

    goBack(): void {
        this.router.navigate(['/guest/spa']);
    }
}



