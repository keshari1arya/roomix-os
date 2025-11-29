import { Component, OnInit, ChangeDetectionStrategy, Inject, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { take } from 'rxjs/operators';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatDividerModule } from '@angular/material/divider';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogTitle, MatDialogContent, MatDialogActions } from '@angular/material/dialog';
import { MatMenuModule } from '@angular/material/menu';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';
import { QrCodeComponent } from 'ng-qrcode';


import { AppState } from '../../../../../store/app.state';
import * as HotelActions from '../../../store/hotel.actions';
import * as HotelSelectors from '../../../store/hotel.selectors';
import { Room, RoomType, RoomStatus, getRoomTypeDisplayName, getRoomStatusDisplayName, getRoomStatusColor, getRoomAmenityDisplayName, getRoomAmenityIcon } from '../../../models/hotel.models';
import { QrCodeResponse, RoomAmenity, QrCodeStatus } from 'src/app/api-client/models';
import { DateTimeService } from '../../../../../core/services/date-time.service';
// Removed explicit service - using NgRx store instead

export interface RoomDetailsDialogData {
  room: Room;
  hotelId: string;
}

@Component({
  selector: 'app-room-details-dialog',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    MatButtonModule,
    MatCardModule,
    MatChipsModule,
    MatDividerModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    MatDialogTitle,
    MatDialogContent,
    MatDialogActions,
    MatMenuModule,
    MatTooltipModule,
    MatIconModule,
    MatTabsModule,
    TranslateModule,
    TablerIconsModule,
    QrCodeComponent
  ],
  templateUrl: './room-details-dialog.component.html',
})
export class RoomDetailsDialogComponent implements OnInit {
  private dateTimeService = inject(DateTimeService);
  loading$: Observable<boolean> = this.store.select(HotelSelectors.selectLoading);
  qrCodeLoading$: Observable<boolean> = this.store.select(HotelSelectors.selectQRCodeLoading);
  qrCode$: Observable<QrCodeResponse | null>;

  RoomType = RoomType;
  RoomStatus = RoomStatus;
  QrCodeStatus = QrCodeStatus; // Expose enum to template

  // QR Code properties
  showQRCode = false;
  qrCodeImageUrl: string | null = null;
  qrCodeStatus: any = null;
  isGeneratingQR = false;

  constructor(
    private store: Store<AppState>,
    private dialogRef: MatDialogRef<RoomDetailsDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: RoomDetailsDialogData
  ) { }

  ngOnInit(): void {
    // Initialize QR code selector (will be null initially, populated when "Show QR" is clicked)
    this.qrCode$ = this.store.select(HotelSelectors.selectQRCodeByRoomId(this.data.room.id!));

    // Load the specific room if not already loaded
    this.store.dispatch(HotelActions.loadRoom({
      hotelId: this.data.hotelId,
      roomId: this.data.room.id!
    }));

    // DO NOT load QR code here - only load when "Show QR" is clicked
    // Use room.qrCodeStatus from RoomResponse for initial button states
  }

  onEditRoom(): void {
    this.dialogRef.close({ action: 'edit', room: this.data.room });
  }

  onUpdateStatus(status: RoomStatus): void {
    this.store.dispatch(HotelActions.updateRoomStatus({
      hotelId: this.data.hotelId,
      roomId: this.data.room.id!,
      request: { status }
    }));
  }

  onSetMaintenance(): void {
    const requiresMaintenance = true;
    const notes = requiresMaintenance ? prompt('Maintenance notes (optional):') : undefined;

    this.store.dispatch(HotelActions.setRoomMaintenance({
      hotelId: this.data.hotelId,
      roomId: this.data.room.id!,
      request: { requiresMaintenance, notes: notes || undefined }
    }));
  }

  onRecordCleaning(): void {
    this.store.dispatch(HotelActions.recordRoomCleaning({
      hotelId: this.data.hotelId,
      roomId: this.data.room.id!,
      request: { cleanedAt: new Date().toISOString() }
    }));
  }

  onDeleteRoom(): void {
    if (confirm(`Are you sure you want to delete room "${this.data.room.roomNumber}"? This action cannot be undone.`)) {
      this.store.dispatch(HotelActions.deleteRoom({
        hotelId: this.data.hotelId,
        roomId: this.data.room.id!
      }));
      this.dialogRef.close({ action: 'delete', room: this.data.room });
    }
  }

  onClose(): void {
    this.dialogRef.close();
  }

  // Helper methods for template
  getRoomTypeDisplayName = getRoomTypeDisplayName;
  getRoomStatusDisplayName = getRoomStatusDisplayName;
  getRoomStatusColor = getRoomStatusColor;
  getRoomAmenityDisplayName = getRoomAmenityDisplayName;
  getRoomAmenityIcon = getRoomAmenityIcon;

  getDecodedAmenities(): RoomAmenity[] {
    if (!this.data.room.amenities || this.data.room.amenities.length === 0) {
      return [];
    }

    // If amenities is an array of numbers (bit flags), decode them
    const decodedAmenities: RoomAmenity[] = [];

    for (const amenityValue of this.data.room.amenities) {
      // Check each bit flag to see if it's set
      Object.values(RoomAmenity).forEach(amenity => {
        if (typeof amenity === 'number' && amenity > 0 && (amenityValue & amenity) === amenity) {
          decodedAmenities.push(amenity);
        }
      });
    }

    return decodedAmenities;
  }

  // Get available room statuses for status change dropdown
  get availableStatuses(): { value: RoomStatus; label: string }[] {
    return Object.values(RoomStatus)
      .filter(value => typeof value === 'number')
      .map(value => ({
        value: value as RoomStatus,
        label: getRoomStatusDisplayName(value as RoomStatus)
      }));
  }

  // Get status change options (exclude current status)
  getStatusChangeOptions(): { value: RoomStatus; label: string }[] {
    return this.availableStatuses.filter(status => status.value !== this.data.room.status);
  }

  // Format date for display
  formatDate(date: Date | string | null): Observable<string> {
    if (!date) return new Observable(observer => observer.next('Never'));
    const dateStr = typeof date === 'string' ? date : date.toISOString();
    return this.dateTimeService.formatDateTime(dateStr);
  }

  // QR Code methods
  onShowQRCode(): void {
    this.showQRCode = true;
    // Load QR code when user clicks "Show QR"
    this.loadQRCode();
  }

  /**
   * Constructs the QR code URL from the QR code data
   */
  getQrCodeUrl(qrCode: QrCodeResponse | null): string {
    if (!qrCode?.qrCodeData) {
      return '';
    }
    // Construct guest verification URL directly
    const baseUrl = window.location.origin;
    const qrUrl = `${baseUrl}/guest/verify-pin?token=${encodeURIComponent(qrCode.qrCodeData)}`;
    console.log('qrUrl', qrUrl);
    return qrUrl;
  }

  onGenerateQRCode(): void {
    this.store.dispatch(HotelActions.generateQRCode({
      hotelId: this.data.hotelId,
      roomId: this.data.room.id!,
      roomNumber: this.data.room.roomNumber || ''
    }));
  }

  onPrintQRCode(): void {
    this.qrCode$.subscribe(qrCode => {
      if (qrCode?.qrCodeData) {
        const qrUrl = this.getQrCodeUrl(qrCode);
        const printWindow = window.open('', '_blank');
        if (printWindow) {
          printWindow.document.write(`
            <html>
              <head>
                <title>QR Code - Room ${this.data.room.roomNumber}</title>
                <script src="https://cdn.jsdelivr.net/npm/qrcode@1.5.4/build/qrcode.min.js"></script>
              </head>
              <body style="text-align: center; padding: 20px;">
                <h2>Room ${this.data.room.roomNumber} - QR Code</h2>
                <div id="qrcode"></div>
                <p>Scan this QR code to access room services</p>
                <script>
                  QRCode.toCanvas(document.getElementById('qrcode'), '${qrUrl}', {
                    width: 300,
                    errorCorrectionLevel: 'M'
                  });
                </script>
              </body>
            </html>
          `);
          printWindow.document.close();
          printWindow.print();
        }
      }
    });
  }

  onActivateQRCode(): void {
    this.store.dispatch(HotelActions.activateQRCode({
      hotelId: this.data.hotelId,
      roomId: this.data.room.id!
    }));
  }

  onDeactivateQRCode(): void {
    this.store.dispatch(HotelActions.deactivateQRCode({
      hotelId: this.data.hotelId,
      roomId: this.data.room.id!
    }));
  }

  onRegenerateQRCode(): void {
    this.store.dispatch(HotelActions.regenerateQRCode({
      hotelId: this.data.hotelId,
      roomId: this.data.room.id!,
      roomNumber: this.data.room.roomNumber || ''
    }));
  }

  private loadQRCode(): void {
    // Load existing QR code for the room
    this.store.dispatch(HotelActions.loadQRCode({
      hotelId: this.data.hotelId,
      roomId: this.data.room.id!
    }));
  }


  // QR Code Status Helper Methods
  getStatusIcon(status: number | undefined): string {
    switch (status) {
      case 1: return 'clock'; // Pending
      case 2: return 'circle-check'; // Active
      case 3: return 'circle-x'; // Disabled
      default: return 'circle-x';
    }
  }

  getStatusClass(status: number | undefined): string {
    switch (status) {
      case 1: return 'text-warning'; // Pending
      case 2: return 'text-success'; // Active
      case 3: return 'text-danger'; // Disabled
      default: return 'text-muted';
    }
  }

  getStatusText(status: number | undefined): string {
    switch (status) {
      case 1: return 'ROOM.QR_CODE.PENDING';
      case 2: return 'ROOM.QR_CODE.ACTIVE';
      case 3: return 'ROOM.QR_CODE.DISABLED';
      default: return 'ROOM.QR_CODE.UNKNOWN';
    }
  }

  isPendingStatus(qrCode: any): boolean {
    return qrCode?.status === 1;
  }

  isActiveStatus(qrCode: any): boolean {
    return qrCode?.status === 2;
  }

  isDisabledStatus(qrCode: any): boolean {
    return qrCode?.status === 3;
  }

  // Helper methods for room QR status (used when full QR code not loaded)
  isPendingStatusValue(status: QrCodeStatus | null | undefined): boolean {
    return status === QrCodeStatus.$1;
  }

  isActiveStatusValue(status: QrCodeStatus | null | undefined): boolean {
    return status === QrCodeStatus.$2;
  }

  isDisabledStatusValue(status: QrCodeStatus | null | undefined): boolean {
    return status === QrCodeStatus.$3;
  }
}
