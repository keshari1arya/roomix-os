import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HotelFormComponent } from '../hotel-form/hotel-form.component';

@Component({
  selector: 'app-create-hotel',
  standalone: true,
  imports: [
    CommonModule,
    HotelFormComponent
  ],
  templateUrl: './create-hotel.component.html'
})
export class CreateHotelComponent {
  // This component now simply wraps the reusable hotel-form component
  // All logic is handled by HotelFormComponent with mode="create"
}