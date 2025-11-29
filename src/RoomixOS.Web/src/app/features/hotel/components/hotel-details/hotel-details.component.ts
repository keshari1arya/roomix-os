import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Subject, combineLatest, Observable } from 'rxjs';
import { finalize, map } from 'rxjs/operators';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { MatTabsModule } from '@angular/material/tabs';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { RoomDialogComponent, RoomDialogData } from '../room/room-dialog/room-dialog.component';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';

import { AppState } from '../../../../store/app.state';
import * as HotelActions from '../../store/hotel.actions';
import * as HotelSelectors from '../../store/hotel.selectors';
import { Hotel, getHotelTypeDisplayName, getHotelStatusDisplayName, getHotelStatusColor, getServiceDepartmentsList } from '../../models/hotel.models';
import { RoomListComponent } from '../room/room-list/room-list.component';
import { GuestAdministrationComponent } from '../guest-administration/guest-administration.component';
import { HotelsQrCodesService } from '../../../../api-client/services/hotels-qr-codes.service';
import { BulkQrCodeRequest, BulkQrCodeOperationResponse } from '../../../../api-client/models';
import { BulkQrActionDialogComponent, BulkQrActionDialogResult, BulkQrActionType } from './bulk-qr-action-dialog.component';
import { BulkQrResultDialogComponent } from './bulk-qr-result-dialog.component';
import { extractApiErrorMessage } from 'src/app/core/utils/error-handler.util';
// Removed explicit service - using NgRx store instead

@Component({
  selector: 'app-hotel-details',
  standalone: true,
  imports: [
    CommonModule,
    MatButtonModule,
    MatCardModule,
    MatIconModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    MatTabsModule,
    MatTooltipModule,
    MatDialogModule,
    TranslateModule,
    TablerIconsModule,
    RoomListComponent,
    GuestAdministrationComponent
  ],
  templateUrl: './hotel-details.component.html',
  styleUrls: ['./hotel-details.component.scss']
})
export class HotelDetailsComponent implements OnInit, OnDestroy {
  hotel$ = this.store.select(HotelSelectors.selectSelectedHotel);
  loading$ = this.store.select(HotelSelectors.selectLoading);
  error$ = this.store.select(HotelSelectors.selectError);
  rooms$ = this.store.select(HotelSelectors.selectRooms);
  roomAvailabilitySummary$ = this.store.select(HotelSelectors.selectRoomAvailabilitySummary);

  // Computed observables for room counts
  totalRoomsCount$ = combineLatest([
    this.hotel$,
    this.rooms$,
    this.roomAvailabilitySummary$
  ]).pipe(
    map(([hotel, rooms, summary]) => {
      // Priority 1: Room availability summary (most accurate)
      if (summary?.totalRooms !== undefined) {
        return summary.totalRooms;
      }
      // Priority 2: Count from rooms array
      if (rooms && Array.isArray(rooms)) {
        return rooms.length;
      }
      // Priority 3: Hotel object property
      if (hotel?.totalRooms !== undefined) {
        return hotel.totalRooms;
      }
      return 0;
    })
  );

  occupiedRoomsCount$ = combineLatest([
    this.hotel$,
    this.rooms$,
    this.roomAvailabilitySummary$
  ]).pipe(
    map(([hotel, rooms, summary]) => {
      // Priority 1: Room availability summary (most accurate)
      if (summary?.occupiedRooms !== undefined) {
        return summary.occupiedRooms;
      }
      // Priority 2: Calculate from rooms array
      if (rooms && Array.isArray(rooms)) {
        return rooms.filter(room => room.status === 1).length; // Status 1 = Occupied
      }
      // Priority 3: Hotel object property
      if (hotel?.occupiedRooms !== undefined) {
        return hotel.occupiedRooms;
      }
      return 0;
    })
  );

  // Tab management
  selectedTab = 0;

  private destroy$ = new Subject<void>();
  bulkOperationInProgress: BulkQrActionType | null = null;
  lastBulkResult: BulkQrCodeOperationResponse | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private store: Store<AppState>,
    private dialog: MatDialog,
    private readonly qrCodesService: HotelsQrCodesService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    const hotelId = this.route.snapshot.paramMap.get('id');
    if (hotelId) {
      this.store.dispatch(HotelActions.loadHotel({ hotelId }));
      // Load rooms and room availability summary to get accurate counts
      this.store.dispatch(HotelActions.loadRooms({ hotelId }));
      this.store.dispatch(HotelActions.loadRoomAvailabilitySummary({ hotelId }));
    }
    
    // Check for tab query parameter to auto-select tab
    const tabParam = this.route.snapshot.queryParamMap.get('tab');
    if (tabParam === 'guests') {
      this.selectedTab = 3; // Guests tab index
    }
    
    // Error handling will be done through template or other means
    // No need for .subscribe() calls
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onEditHotel(hotel: Hotel): void {
    this.router.navigate(['/hotel', hotel.id, 'edit']);
  }

  onBackToList(): void {
    this.router.navigate(['/hotel']);
  }

  onManageRooms(hotel: Hotel): void {
    this.router.navigate(['/hotel', hotel.id, 'rooms']);
  }

  onAddRoom(hotel: Hotel): void {
    const dialogData: RoomDialogData = {
      mode: 'create',
      hotelId: hotel.id!
    };

    const dialogRef = this.dialog.open(RoomDialogComponent, {
      width: '800px',
      maxWidth: '90vw',
      data: dialogData,
      disableClose: false
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        // Refresh rooms list after successful creation
        this.store.dispatch(HotelActions.loadRooms({ hotelId: hotel.id! }));
      }
    });
  }


  // Helper methods for template
  getHotelTypeDisplayName = getHotelTypeDisplayName;
  getHotelStatusDisplayName = getHotelStatusDisplayName;
  getHotelStatusColor = getHotelStatusColor;
  getServiceDepartmentsList = getServiceDepartmentsList;

  // Helper method to get service department count
  getServiceCount(hotel: Hotel): number {
    if (!hotel.services) return 0;
    return getServiceDepartmentsList(hotel.services).length;
  }

  // Helper method to get room count (deprecated - use totalRoomsCount$ observable instead)
  getRoomCount(hotel: Hotel): number {
    // This method is kept for backward compatibility but should use totalRoomsCount$ in template
    return hotel.totalRooms || 0;
  }

  // Helper method to get guest count (deprecated - use occupiedRoomsCount$ observable instead)
  getGuestCount(hotel: Hotel): number {
    // This method is kept for backward compatibility but should use occupiedRoomsCount$ in template
    return hotel.occupiedRooms || 0;
  }

  // Helper method to get full address
  getFullAddress(hotel: Hotel): string {
    const parts = [
      hotel.addressLine1,
      hotel.addressLine2,
      hotel.city,
      hotel.state,
      hotel.postalCode,
      hotel.country
    ].filter(Boolean);
    
    return parts.join(', ') || 'No address provided';
  }

  // QR Code bulk management methods
  onGenerateAllQRCodes(hotel: Hotel): void {
    this.handleBulkOperation(hotel, 'generate');
  }

  onRegenerateAllQRCodes(hotel: Hotel): void {
    this.handleBulkOperation(hotel, 'regenerate');
  }

  onRevokeAllQRCodes(hotel: Hotel): void {
    this.handleBulkOperation(hotel, 'revoke');
  }

  viewBulkResultDetails(): void {
    if (!this.lastBulkResult) {
      return;
    }

    this.dialog.open(BulkQrResultDialogComponent, {
      width: '720px',
      maxHeight: '80vh',
      data: { result: this.lastBulkResult }
    });
  }

  private handleBulkOperation(hotel: Hotel, action: BulkQrActionType): void {
    const dialogRef = this.dialog.open(BulkQrActionDialogComponent, {
      width: '500px',
      data: {
        hotelName: hotel.name,
        action
      }
    });

    dialogRef.afterClosed().subscribe((result: BulkQrActionDialogResult | undefined) => {
      if (!result?.confirmed || !hotel.id) {
        return;
      }

      this.bulkOperationInProgress = action;
      this.performBulkOperation(hotel.id, action, result.reason)
        .pipe(finalize(() => {
          this.bulkOperationInProgress = null;
        }))
        .subscribe({
          next: response => {
            this.lastBulkResult = response;
            this.snackBar.open(
              `${this.getActionLabel(action)} completed: ${response.successful ?? 0} updated, ${response.skipped ?? 0} skipped, ${response.failed ?? 0} failed`,
              'Close',
              { duration: 5000 }
            );
            this.store.dispatch(HotelActions.loadRooms({ hotelId: hotel.id! }));
          },
          error: error => {
            const message = extractApiErrorMessage(error);
            this.snackBar.open(message || 'Bulk QR operation failed', 'Close', { duration: 6000 });
          }
        });
    });
  }

  private performBulkOperation(hotelId: string, action: BulkQrActionType, reason?: string | null): Observable<BulkQrCodeOperationResponse> {
    const payload: BulkQrCodeRequest = reason ? { reason } : {};
    const params = { hotelId, body: payload };
    
    switch (action) {
      case 'generate':
        return this.qrCodesService.apiHotelsHotelIdQrCodesBulkGeneratePost$Json(params);
      case 'regenerate':
        return this.qrCodesService.apiHotelsHotelIdQrCodesBulkRegeneratePost$Json(params);
      case 'revoke':
        return this.qrCodesService.apiHotelsHotelIdQrCodesBulkRevokePost$Json(params);
    }
  }

  private getActionLabel(action: BulkQrActionType): string {
    switch (action) {
      case 'generate':
        return 'Generation';
      case 'regenerate':
        return 'Regeneration';
      case 'revoke':
        return 'Revocation';
    }
  }
}