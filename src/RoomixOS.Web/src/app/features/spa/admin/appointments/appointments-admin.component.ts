import { ChangeDetectionStrategy, Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Store } from '@ngrx/store';
import { SpaFacade } from '../../shared/facades/spa.facade';
import { AppointmentResponse } from '../../store/spa.models';
import { selectHasHotels } from '../../../../store/app.selectors';
import { NoHotelComponent } from '../../../../shared/components/no-hotel/no-hotel.component';
import { HotelDateTimePipe } from '../../../../pipe/hotel-date-time.pipe';
import { HotelTimePipe } from '../../../../pipe/hotel-time.pipe';

@Component({
  selector: 'app-spa-admin-appointments',
  standalone: true,
  imports: [CommonModule, NoHotelComponent, HotelDateTimePipe, HotelTimePipe],
  templateUrl: './appointments-admin.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AppointmentsAdminComponent {
  // Using dashboard appointments instead (admin view of all appointments)
  appointments$ = this.facade.dashboardAppointments$;
  loading$ = this.facade.loading$;
  error$ = this.facade.error$;
  hasHotels$ = this.store.select(selectHasHotels);

  constructor(
    private facade: SpaFacade,
    private store: Store
  ) { }


  trackById(index: number, item: AppointmentResponse) { return item.id; }
}
