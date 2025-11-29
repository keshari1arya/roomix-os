import { Component, OnInit, OnDestroy, ViewChild, AfterViewInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Store } from '@ngrx/store';
import { Actions, ofType } from '@ngrx/effects';
import { Subject, takeUntil, Observable } from 'rxjs';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule, MatTable, MatTableDataSource } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatMenuModule } from '@angular/material/menu';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule, MatPaginator, PageEvent } from '@angular/material/paginator';
import { MatSelectModule } from '@angular/material/select';
import { MatDividerModule } from '@angular/material/divider';
import { FormsModule } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';
import { Router } from '@angular/router';
import { ChangeDetectionStrategy } from '@angular/core';

import { AppState } from '../../../../store/app.state';
import * as AppSelectors from '../../../../store/app.selectors';
import * as HotelActions from '../../store/hotel.actions';
import * as HotelSelectors from '../../store/hotel.selectors';
import { GuestPinDialogComponent, GuestPinDialogData } from '../guest-pin-dialog/guest-pin-dialog.component';
import { ExtendStayDialogComponent } from '../extend-stay-dialog/extend-stay-dialog.component';
import { EarlyCheckoutDialogComponent } from '../early-checkout-dialog/early-checkout-dialog.component';
import { ResetPinConfirmationDialogComponent, ResetPinConfirmationDialogData } from '../reset-pin-confirmation-dialog/reset-pin-confirmation-dialog.component';
import { GuestListResponse, GuestResponse } from 'src/app/api-client/models';

@Component({
  selector: 'app-guest-administration',
  standalone: true,
  imports: [
    CommonModule,
    MatButtonModule,
    MatCardModule,
    MatTableModule,
    MatIconModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatDialogModule,
    MatMenuModule,
    MatTooltipModule,
    MatFormFieldModule,
    MatInputModule,
    MatPaginatorModule,
    MatSelectModule,
    MatDividerModule,
    FormsModule,
    TranslateModule,
    TablerIconsModule
  ],
  templateUrl: './guest-administration.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class GuestAdministrationComponent implements OnInit, OnDestroy, AfterViewInit {
  @ViewChild(MatTable, { static: true }) table: MatTable<GuestListResponse> = Object.create(null);
  @ViewChild(MatPaginator, { static: true }) paginator: MatPaginator = Object.create(null);
  
  dataSource = new MatTableDataSource<GuestListResponse>([]);

  guests$ = this.store.select(HotelSelectors.selectGuests);
  loading$ = this.store.select(HotelSelectors.selectGuestsLoading);
  error$ = this.store.select(HotelSelectors.selectGuestsError);
  pagination$ = this.store.select(HotelSelectors.selectGuestsPagination);
  currentHotel$ = this.store.select(AppSelectors.selectCurrentHotel);
  checkedInGuestsCount$ = this.store.select(HotelSelectors.selectCheckedInGuestsCount);
  totalGuestsCount$ = this.store.select(HotelSelectors.selectTotalGuestsCount);

  displayedColumns: string[] = ['name', 'email', 'phone', 'room', 'checkInDate', 'checkOutDate', 'status', 'isTemporaryPin', 'actions'];

  // Filter properties
  selectedStatus: string | null = null;
  searchTerm: string = '';
  selectedRoomId: string | null = null;

  // Pagination
  pageNumber = 1;
  pageSize = 50;

  private destroy$ = new Subject<void>();

  constructor(
    private store: Store<AppState>,
    private dialog: MatDialog,
    private actions$: Actions,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.currentHotel$.pipe(takeUntil(this.destroy$)).subscribe(hotel => {
      if (hotel?.id) {
        this.loadGuests(hotel.id);
      }
    });

    this.guests$.pipe(takeUntil(this.destroy$)).subscribe(guests => {
      this.dataSource.data = guests;
    });

    // Listen for PIN dialog action (reuse same dialog as check-in)
    this.actions$.pipe(
      ofType(HotelActions.showGuestPinDialog),
      takeUntil(this.destroy$)
    ).subscribe(action => {
      // Open PIN dialog with the data (same UI as check-in)
      const dialogData: GuestPinDialogData = {
        guestId: action.guestId,
        pinCode: action.pinCode,
        hotelName: action.hotelName,
        roomNumber: action.roomNumber,
        guestName: action.guestName
      };

      const dialogRef = this.dialog.open(GuestPinDialogComponent, {
        width: '500px',
        maxWidth: '90vw',
        data: dialogData,
        disableClose: true,
        autoFocus: true
      });

      // Reload guests after dialog closes
      dialogRef.afterClosed().subscribe(() => {
        this.currentHotel$.pipe(takeUntil(this.destroy$)).subscribe(hotel => {
          if (hotel?.id) {
            this.loadGuests(hotel.id);
          }
        });
      });
    });
  }

  ngAfterViewInit(): void {
    if (this.paginator) {
      this.dataSource.paginator = this.paginator;
    }
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadGuests(hotelId: string): void {
    this.store.dispatch(HotelActions.loadGuests({
      hotelId: hotelId,
      status: this.selectedStatus || undefined,
      roomId: this.selectedRoomId || undefined,
      searchTerm: this.searchTerm || undefined,
      pageNumber: this.pageNumber,
      pageSize: this.pageSize
    }));
  }

  applyFilter(event: Event): void {
    const filterValue = (event.target as HTMLInputElement).value;
    this.searchTerm = filterValue.trim().toLowerCase();
    this.currentHotel$.pipe(takeUntil(this.destroy$)).subscribe(hotel => {
      if (hotel?.id) {
        this.loadGuests(hotel.id);
      }
    });
  }

  onStatusFilterChange(status: string | null): void {
    this.selectedStatus = status;
    this.currentHotel$.pipe(takeUntil(this.destroy$)).subscribe(hotel => {
      if (hotel?.id) {
        this.loadGuests(hotel.id);
      }
    });
  }

  clearFilters(): void {
    this.selectedStatus = null;
    this.searchTerm = '';
    this.selectedRoomId = null;
    this.currentHotel$.pipe(takeUntil(this.destroy$)).subscribe(hotel => {
      if (hotel?.id) {
        this.loadGuests(hotel.id);
      }
    });
  }

  onResetPin(guest: GuestListResponse): void {
    if (!guest.id) {
      return;
    }

    // Open confirmation dialog
    const dialogData: ResetPinConfirmationDialogData = {
      guest: guest
    };

    const dialogRef = this.dialog.open(ResetPinConfirmationDialogComponent, {
      width: '500px',
      data: dialogData
    });

    // Dispatch action only if confirmed
    dialogRef.afterClosed().subscribe(result => {
      if (result?.confirmed) {
        const guestId = guest.id!;
        this.currentHotel$.pipe(takeUntil(this.destroy$)).subscribe(hotel => {
          if (hotel?.id) {
            this.store.dispatch(HotelActions.resetGuestPin({
              hotelId: hotel.id,
              guestId: guestId,
              reason: 'PIN reset requested by staff'
            }));
          }
        });
      }
    });
  }

  onExtendStay(guest: GuestListResponse): void {
    const dialogRef = this.dialog.open(ExtendStayDialogComponent, {
      width: '500px',
      data: {
        guest: guest,
        currentCheckOutDate: guest.checkOutDate
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result && result.newCheckOutDate && guest.id) {
        const guestId = guest.id;
        this.currentHotel$.pipe(takeUntil(this.destroy$)).subscribe(hotel => {
          if (hotel?.id) {
            this.store.dispatch(HotelActions.extendGuestStay({
              hotelId: hotel.id,
              guestId: guestId,
              newCheckOutDate: result.newCheckOutDate
            }));
          }
        });
      }
    });
  }

  onEarlyCheckout(guest: GuestListResponse): void {
    const dialogRef = this.dialog.open(EarlyCheckoutDialogComponent, {
      width: '500px',
      data: {
        guest: guest
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result && result.confirmed && guest.id) {
        const guestId = guest.id;
        this.currentHotel$.pipe(takeUntil(this.destroy$)).subscribe(hotel => {
          if (hotel?.id) {
            this.store.dispatch(HotelActions.earlyCheckoutGuest({
              hotelId: hotel.id,
              guestId: guestId,
              reason: result.reason
            }));
          }
        });
      }
    });
  }

  onPageChange(event: PageEvent): void {
    this.pageNumber = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.currentHotel$.pipe(takeUntil(this.destroy$)).subscribe(hotel => {
      if (hotel?.id) {
        this.loadGuests(hotel.id);
      }
    });
  }

  getGuestFullName(guest: GuestListResponse): string {
    return `${guest.firstName || ''} ${guest.lastName || ''}`.trim() || 'Unknown Guest';
  }

  getStatusDisplay(status: string): string {
    return status || 'Unknown';
  }

  formatDate(date: string | Date): string {
    if (!date) return '-';
    const d = typeof date === 'string' ? new Date(date) : date;
    return d.toLocaleDateString();
  }

  onViewPinResetLogs(guest: GuestListResponse): void {
    this.router.navigate(['/hotel/pin-reset-logs/guests', guest.id]);
  }
}

