import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
  selector: 'app-spa-admin-schedules',
  standalone: true,
  templateUrl: './schedules.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SchedulesComponent {}
