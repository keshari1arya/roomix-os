import { Routes } from '@angular/router';
import { provideEffects } from '@ngrx/effects';
import { provideState } from '@ngrx/store';
import { spaReducer } from './store/spa.reducer';
import { SpaEffects } from './store/spa.effects';
import { SpaTreatmentsComponent } from './components/spa-treatments/spa-treatments.component';
import { SpaTreatmentDetailsComponent } from './components/spa-treatment-details/spa-treatment-details.component';
import { SpaEditTreatmentComponent } from './components/spa-edit-treatment/spa-edit-treatment.component';
import { BookingFormComponent } from './components/booking-form/booking-form.component';

export const SpaRoutes: Routes = [
  {
    path: '',
    providers: [provideState('spa', spaReducer), provideEffects(SpaEffects)],
    children: [
      { path: 'catalog', component: SpaTreatmentsComponent },
      { path: 'treatments/:id', component: SpaTreatmentDetailsComponent },
      { path: 'booking', component: BookingFormComponent },
      { path: 'admin/treatments/add', component: SpaEditTreatmentComponent },
      { path: 'admin/treatments/edit/:id', component: SpaEditTreatmentComponent },
      {
        path: 'admin',
        loadChildren: () => import('./admin/admin.routes').then(m => m.AdminSpaChildRoutes),
      },
      {
        path: 'staff',
        loadChildren: () => import('./staff/staff.routes').then(m => m.StaffSpaChildRoutes),
      },
    ],
  },
];
