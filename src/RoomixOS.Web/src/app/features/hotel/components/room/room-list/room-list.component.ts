import { Component, OnInit, OnDestroy, Input, OnChanges, SimpleChanges, ViewChild, AfterViewInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Subject, takeUntil } from 'rxjs';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule, MatTable, MatTableDataSource } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { RoomDialogComponent, RoomDialogData } from '../room-dialog/room-dialog.component';
import { RoomDetailsDialogComponent, RoomDetailsDialogData } from '../room-details-dialog/room-details-dialog.component';
import { BulkRoomCreationDialogComponent, BulkRoomCreationDialogData } from '../bulk-room-creation-dialog/bulk-room-creation-dialog.component';
import { BulkRoomResultDialogComponent, BulkRoomResultDialogData } from '../bulk-room-result-dialog/bulk-room-result-dialog.component';
import { MatMenuModule } from '@angular/material/menu';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule, MatPaginator } from '@angular/material/paginator';
import { MatSelectModule } from '@angular/material/select';
import { MatDividerModule } from '@angular/material/divider';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';

import { AppState } from '../../../../../store/app.state';
import * as AppSelectors from '../../../../../store/app.selectors';
import * as HotelActions from '../../../store/hotel.actions';
import * as HotelSelectors from '../../../store/hotel.selectors';
import { Room, RoomType, RoomStatus, getRoomTypeDisplayName, getRoomStatusDisplayName, getRoomStatusColor, getRoomAmenityDisplayName, getRoomAmenityIcon } from '../../../models/hotel.models';
import { QrCodeStatus } from '../../../../../api-client/models';

@Component({
  selector: 'app-room-list',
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
    MatSelectModule,
    MatChipsModule,
    MatDividerModule,
    TranslateModule,
    TablerIconsModule
  ],
  templateUrl: './room-list.component.html'
})
export class RoomListComponent implements OnInit, OnDestroy, AfterViewInit {
  @Input() hotelId!: string;
  @ViewChild(MatTable, { static: true }) table: MatTable<Room> = Object.create(null);
  @ViewChild(MatPaginator, { static: true }) paginator: MatPaginator = Object.create(null);
  
  // MatTableDataSource for the table - initialize with empty array like kitchen-sink
  dataSource = new MatTableDataSource<Room>([]);

  rooms$ = this.store.select(HotelSelectors.selectRooms);
  loading$ = this.store.select(HotelSelectors.selectLoading);
  error$ = this.store.select(HotelSelectors.selectError);
  currentHotelId$ = this.store.select(AppSelectors.selectCurrentHotelId);
  
  

  displayedColumns: string[] = ['roomNumber', 'type', 'floor', 'status', 'maxOccupancy', 'qrCode', 'amenities', 'action'];

  // Filter properties
  selectedStatus: RoomStatus | null = null;
  selectedType: RoomType | null = null;
  selectedFloor: number | null = null;
  activeOnly = false;

  // Enum references for template
  RoomStatus = RoomStatus;
  RoomType = RoomType;

  private destroy$ = new Subject<void>();

  constructor(
    private store: Store<AppState>,
    private router: Router,
    private snackBar: MatSnackBar,
    private dialog: MatDialog
  ) {}

  ngOnInit(): void {
    // Use hotelId from @Input if available, otherwise get from app state
    if (this.hotelId) {
      this.loadRooms();
    } else {
      // Get current hotel ID synchronously
      this.currentHotelId$.pipe(
        takeUntil(this.destroy$)
      ).subscribe(hotelId => {
        if (hotelId) {
          this.hotelId = hotelId;
          this.loadRooms();
        }
      });
    }

    // Subscribe to rooms$ to update dataSource - reactive like kitchen-sink
    this.rooms$.pipe(
      takeUntil(this.destroy$)
    ).subscribe(rooms => {
      this.updateDataSource(rooms || []);
    });
  }

  ngAfterViewInit(): void {
    // Initialize paginator - exactly like kitchen-sink
    this.dataSource.paginator = this.paginator;
    
    // Set up custom filter predicate to search across all columns
    this.dataSource.filterPredicate = (data: Room, filter: string) => {
      const searchTerm = filter.toLowerCase();
      
      // Search in room number
      const roomNumber = data.roomNumber?.toLowerCase() || '';
      if (roomNumber.includes(searchTerm)) return true;
      
      // Search in room type
      if (data.type !== undefined) {
        const roomType = this.getRoomTypeDisplayName(data.type)?.toLowerCase() || '';
        if (roomType.includes(searchTerm)) return true;
      }
      
      // Search in floor
      const floor = data.floor?.toString() || '';
      if (floor.includes(searchTerm)) return true;
      
      // Search in room status
      if (data.status !== undefined) {
        const roomStatus = this.getRoomStatusDisplayName(data.status)?.toLowerCase() || '';
        if (roomStatus.includes(searchTerm)) return true;
      }
      
      // Search in max occupancy
      const maxOccupancy = data.maxOccupancy?.toString() || '';
      if (maxOccupancy.includes(searchTerm)) return true;
      
      // Search in hotel name
      const hotelName = data.hotelName?.toLowerCase() || '';
      if (hotelName.includes(searchTerm)) return true;
      
      // Search in description
      const description = data.description?.toLowerCase() || '';
      if (description.includes(searchTerm)) return true;
      
      // Search in special instructions
      const specialInstructions = data.specialInstructions?.toLowerCase() || '';
      if (specialInstructions.includes(searchTerm)) return true;
      
      // Search in amenities
      if (data.amenities && data.amenities.length > 0) {
        const amenities = data.amenities.map(amenity => 
          this.getRoomAmenityDisplayName(amenity)?.toLowerCase() || ''
        ).join(' ');
        if (amenities.includes(searchTerm)) return true;
      }
      
      return false;
    };
    
  }


  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadRooms(): void {
    this.store.dispatch(HotelActions.loadRooms({ hotelId: this.hotelId }));
  }

  // Update dataSource with new data - like kitchen-sink data updates
  private updateDataSource(rooms: Room[]): void {
    this.dataSource.data = rooms;
    
    // Ensure paginator is connected after data is loaded
    if (this.paginator && !this.dataSource.paginator) {
      this.dataSource.paginator = this.paginator;
    }
    
    // Refresh table after data changes - like kitchen-sink
    if (this.table) {
      this.table.renderRows();
    }
  }

  // Refresh dataSource - like kitchen-sink refresh methods
  private refreshDataSource(): void {
    this.dataSource.data = [...this.dataSource.data];
    if (this.table) {
      this.table.renderRows();
    }
  }

  onCreateRoom(): void {
    this.openCreateRoomDialog();
  }

  onBulkCreateRooms(): void {
    this.openBulkRoomCreationDialog();
  }

  onViewDetails(room: Room): void {
    this.openRoomDetailsDialog(room);
  }

  onEditRoom(room: Room): void {
    this.openEditRoomDialog(room);
  }

  onUpdateStatus(room: Room, status: RoomStatus): void {
    this.store.dispatch(HotelActions.updateRoomStatus({ 
      hotelId: this.hotelId, 
      roomId: room.id!, 
      request: { status } 
    }));
  }

  onSetMaintenance(room: Room): void {
    const requiresMaintenance = true; // Default to true since property doesn't exist
    const notes = requiresMaintenance ? prompt('Maintenance notes (optional):') : undefined;
    
    this.store.dispatch(HotelActions.setRoomMaintenance({ 
      hotelId: this.hotelId, 
      roomId: room.id!, 
      request: { requiresMaintenance, notes: notes || undefined } 
    }));
  }

  onRecordCleaning(room: Room): void {
    this.store.dispatch(HotelActions.recordRoomCleaning({ 
      hotelId: this.hotelId, 
      roomId: room.id!, 
      request: { cleanedAt: new Date().toISOString() } 
    }));
  }

  onDeleteRoom(room: Room): void {
    if (confirm(`Are you sure you want to delete room "${room.roomNumber}"? This action cannot be undone.`)) {
      this.store.dispatch(HotelActions.deleteRoom({ hotelId: this.hotelId, roomId: room.id! }));
    }
  }

  applyFilter(filterValue: string): void {
    this.dataSource.filter = filterValue.trim().toLowerCase();
  }

  clearFilters(): void {
    this.dataSource.filter = '';
    this.selectedStatus = null;
    this.selectedType = null;
    this.selectedFloor = null;
    this.activeOnly = false;
  }

  // Helper methods for template
  getRoomTypeDisplayName = getRoomTypeDisplayName;
  getRoomStatusDisplayName = getRoomStatusDisplayName;
  getRoomStatusColor = getRoomStatusColor;
  getRoomAmenityDisplayName = getRoomAmenityDisplayName;
  getRoomAmenityIcon = getRoomAmenityIcon;

  // QR Code helper methods
  getQRCodeStatusColor(status: QrCodeStatus | undefined | null): string {
    if (!status) return 'default';
    switch (status) {
      case QrCodeStatus.$1:
        return 'primary'; // Pending
      case QrCodeStatus.$2:
        return 'warn';    // Active
      case QrCodeStatus.$3:
        return 'warn';    // Disabled
      default:
        return 'default';
    }
  }

  getQRCodeStatusText(status: QrCodeStatus | undefined | null): string {
    if (!status) return 'No QR Code';
    switch (status) {
      case QrCodeStatus.$1:
        return 'Pending';
      case QrCodeStatus.$2:
        return 'Active';
      case QrCodeStatus.$3:
        return 'Disabled';
      default:
        return 'Unknown';
    }
  }

  onManageQRCode(room: Room): void {
    // Open room details dialog with QR code tab
    this.openRoomDetailsDialog(room);
  }

  // // Get available room statuses for filter dropdown
  // get availableStatuses(): { value: RoomStatus; label: string }[] {
  //   return Object.values(RoomStatus)
  //     .filter(value => typeof value === 'number')
  //     .map(value => ({
  //       value: value as RoomStatus,
  //       label: getRoomStatusDisplayName(value as RoomStatus)
  //     }));
  // }

  // // Get available room types for filter dropdown
  // get availableTypes(): { value: RoomType; label: string }[] {
  //   return Object.values(RoomType)
  //     .filter(value => typeof value === 'number')
  //     .map(value => ({
  //       value: value as RoomType,
  //       label: getRoomTypeDisplayName(value as RoomType)
  //     }));
  // }

  // // Get available floors (assuming 0-20 floors)
  // get availableFloors(): number[] {
  //   return Array.from({ length: 21 }, (_, i) => i);
  // }

  // Dialog methods
  openRoomDetailsDialog(room: Room): void {
    const dialogData: RoomDetailsDialogData = {
      room: room,
      hotelId: this.hotelId
    };

    const dialogRef = this.dialog.open(RoomDetailsDialogComponent, {
      width: '900px',
      maxWidth: '95vw',
      data: dialogData,
      disableClose: false
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result?.action === 'edit') {
        // Open edit dialog
        this.openEditRoomDialog(room);
      } else if (result?.action === 'delete') {
        // Refresh rooms list after deletion - like kitchen-sink
        this.store.dispatch(HotelActions.loadRooms({ hotelId: this.hotelId }));
        this.refreshDataSource();
      }
    });
  }

  openCreateRoomDialog(): void {
    const dialogData: RoomDialogData = {
      mode: 'create',
      hotelId: this.hotelId
    };

    const dialogRef = this.dialog.open(RoomDialogComponent, {
      width: '800px',
      maxWidth: '90vw',
      data: dialogData,
      disableClose: false
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        // Refresh rooms list after successful creation - like kitchen-sink
        this.store.dispatch(HotelActions.loadRooms({ hotelId: this.hotelId }));
        this.refreshDataSource();
      }
    });
  }

  openEditRoomDialog(room: Room): void {
    const dialogData: RoomDialogData = {
      mode: 'edit',
      hotelId: this.hotelId,
      room: room
    };

    const dialogRef = this.dialog.open(RoomDialogComponent, {
      width: '800px',
      maxWidth: '90vw',
      data: dialogData,
      disableClose: false
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        // Refresh rooms list after successful update - like kitchen-sink
        this.store.dispatch(HotelActions.loadRooms({ hotelId: this.hotelId }));
        this.refreshDataSource();
      }
    });
  }

  openBulkRoomCreationDialog(): void {
    // Get hotel name from state or use a default
    const hotelName = 'Hotel'; // TODO: Get from hotel state
    
    const dialogData: BulkRoomCreationDialogData = {
      hotelId: this.hotelId,
      hotelName: hotelName
    };

    const dialogRef = this.dialog.open(BulkRoomCreationDialogComponent, {
      width: '900px',
      maxWidth: '95vw',
      maxHeight: '90vh',
      data: dialogData,
      disableClose: true
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        // Refresh rooms list after successful bulk creation
        this.store.dispatch(HotelActions.loadRooms({ hotelId: this.hotelId }));
        this.refreshDataSource();
      }
    });
  }
}
