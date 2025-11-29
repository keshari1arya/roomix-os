import { Routes } from '@angular/router';
import { StaffScheduleComponent } from './schedule/staff-schedule.component';
import { SpaDashboardComponent } from './dashboard/spa-dashboard.component';

export const StaffSpaChildRoutes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  { path: 'dashboard', component: SpaDashboardComponent },
  { path: 'schedule', component: StaffScheduleComponent },
];
