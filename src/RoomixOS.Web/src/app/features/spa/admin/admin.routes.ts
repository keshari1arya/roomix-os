import { Routes } from '@angular/router';
import { TherapistsComponent } from './therapists/therapists.component';
import { SchedulesComponent } from './schedules/schedules.component';
import { AppointmentsAdminComponent } from './appointments/appointments-admin.component';
import { SettingsComponent } from './settings/settings.component';

export const AdminSpaChildRoutes: Routes = [
  { path: '', redirectTo: 'therapists', pathMatch: 'full' },
  { path: 'therapists', component: TherapistsComponent },
  { path: 'schedules', component: SchedulesComponent },
  { path: 'appointments', component: AppointmentsAdminComponent },
  { path: 'settings', component: SettingsComponent },
];
