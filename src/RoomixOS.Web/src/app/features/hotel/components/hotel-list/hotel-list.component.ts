import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Subject } from 'rxjs';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatMenuModule } from '@angular/material/menu';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule } from '@angular/material/paginator';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';

import { AppState } from '../../../../store/app.state';
import * as HotelActions from '../../store/hotel.actions';
import * as HotelSelectors from '../../store/hotel.selectors';
import { Hotel, getHotelTypeDisplayName, getHotelStatusDisplayName, getHotelStatusColor } from '../../models/hotel.models';

@Component({
  selector: 'app-hotel-list',
  standalone: true,
  imports: [
    CommonModule,
    MatButtonModule,
    MatCardModule,
    MatTableModule,
    MatIconModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    MatDialogModule,
    MatMenuModule,
    MatTooltipModule,
    MatFormFieldModule,
    MatInputModule,
    MatPaginatorModule,
    TranslateModule,
    TablerIconsModule
  ],
  templateUrl: './hotel-list.component.html'
})
export class HotelListComponent implements OnInit, OnDestroy {
  hotels$ = this.store.select(HotelSelectors.selectHotels);
  loading$ = this.store.select(HotelSelectors.selectLoading);
  error$ = this.store.select(HotelSelectors.selectError);

  displayedColumns: string[] = ['name', 'type', 'starRating', 'status', 'location', 'action'];

  private destroy$ = new Subject<void>();

  constructor(
    private store: Store<AppState>,
    private router: Router,
    private snackBar: MatSnackBar,
    private dialog: MatDialog
  ) {}

  ngOnInit(): void {
    this.loadHotels();
  }



  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadHotels(): void {
    this.store.dispatch(HotelActions.loadHotels({ page: 1, pageSize: 50 }));
  }

  onCreateHotel(): void {
    this.router.navigate(['/hotel/create']);
  }

  onViewDetails(hotel: Hotel): void {
    this.router.navigate(['/hotel', hotel.id]);
  }

  applyFilter(filterValue: string): void {
    // Filtering will be handled by the template using async pipe
    // This method can be removed or implemented differently if needed
  }

  onEditHotel(hotel: Hotel): void {
    this.router.navigate(['/hotel', hotel.id, 'edit']);
  }

  onViewStats(hotel: Hotel): void {
    this.router.navigate(['/hotel', hotel.id, 'stats']);
  }

  onActivateHotel(hotel: Hotel): void {
    this.store.dispatch(HotelActions.activateHotel({ hotelId: hotel.id }));
  }

  onDeactivateHotel(hotel: Hotel): void {
    // TODO: Open dialog to get reason
    const reason = prompt('Please provide a reason for deactivation:');
    if (reason) {
      this.store.dispatch(HotelActions.deactivateHotel({ 
        hotelId: hotel.id, 
        request: { reason } 
      }));
    }
  }

  onDeleteHotel(hotel: Hotel): void {
    if (confirm(`Are you sure you want to delete "${hotel.name}"? This action cannot be undone.`)) {
      this.store.dispatch(HotelActions.deleteHotel({ hotelId: hotel.id }));
    }
  }

  // Helper methods for template
  getHotelTypeDisplayName = getHotelTypeDisplayName;
  getHotelStatusDisplayName = getHotelStatusDisplayName;
  getHotelStatusColor = getHotelStatusColor;
}
