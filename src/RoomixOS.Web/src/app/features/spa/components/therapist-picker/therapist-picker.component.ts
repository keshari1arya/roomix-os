import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
  selector: 'app-therapist-picker',
  standalone: true,
  template: `
    <div class="mat-elevation-z1 p-3">
      <h2>Select Therapist</h2>
      <p>Coming soon...</p>
    </div>
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TherapistPickerComponent { }