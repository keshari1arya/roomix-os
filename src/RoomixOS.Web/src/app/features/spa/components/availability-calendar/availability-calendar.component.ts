import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
  selector: 'app-availability-calendar',
  standalone: true,
  template: `
    <div class="mat-elevation-z1 p-3">
      <h2>Availability</h2>
      <p>Coming soon...</p>
    </div>
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AvailabilityCalendarComponent { }