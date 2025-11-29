import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { HotelFormComponent } from '../hotel-form/hotel-form.component';

@Component({
  selector: 'app-edit-hotel',
  standalone: true,
  imports: [
    CommonModule,
    HotelFormComponent
  ],
  templateUrl: './edit-hotel.component.html'
})
export class EditHotelComponent implements OnInit {
  hotelId: string | undefined = undefined;

  constructor(private route: ActivatedRoute) {}

  ngOnInit(): void {
    this.hotelId = this.route.snapshot.paramMap.get('id') || undefined;
  }
}