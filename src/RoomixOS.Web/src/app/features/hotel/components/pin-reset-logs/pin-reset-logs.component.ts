import { Component, OnInit, OnDestroy, ViewChild, AfterViewInit, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Subject, takeUntil, Observable } from 'rxjs';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule, MatTable, MatTableDataSource } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule, MatPaginator, PageEvent } from '@angular/material/paginator';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { FormsModule } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';

import { AppState } from '../../../../store/app.state';
import * as AppSelectors from '../../../../store/app.selectors';
import * as HotelActions from '../../store/hotel.actions';
import * as HotelSelectors from '../../store/hotel.selectors';
import { PinResetLogResponse, PinResetType, GetPinResetLogsRequest, getPinResetTypeDisplayName, getPinResetTypeColor } from '../../models/hotel.models';

@Component({
  selector: 'app-pin-reset-logs',
  standalone: true,
  imports: [
    CommonModule,
    MatButtonModule,
    MatCardModule,
    MatTableModule,
    MatIconModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatFormFieldModule,
    MatInputModule,
    MatPaginatorModule,
    MatSelectModule,
    MatDatepickerModule,
    MatNativeDateModule,
    FormsModule,
    TranslateModule,
    TablerIconsModule
  ],
  templateUrl: './pin-reset-logs.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PinResetLogsComponent implements OnInit, OnDestroy, AfterViewInit {
  @ViewChild(MatTable, { static: true }) table: MatTable<PinResetLogResponse> = Object.create(null);
  @ViewChild(MatPaginator, { static: true }) paginator: MatPaginator = Object.create(null);

  dataSource = new MatTableDataSource<PinResetLogResponse>([]);

  logs$ = this.store.select(HotelSelectors.selectPinResetLogs);
  loading$ = this.store.select(HotelSelectors.selectPinResetLogsLoading);
  error$ = this.store.select(HotelSelectors.selectPinResetLogsPagination);
  currentHotel$ = this.store.select(AppSelectors.selectCurrentHotel);

  displayedColumns: string[] = [
    'resetAt',
    'resetType',
    'resetBy',
    'roomNumber',
    'isTemporaryPin',
    'deviceType',
    'ipAddress',
    'success'
  ];

  // Filter properties
  selectedResetType: PinResetType | null = null;
  dateFrom: Date | null = null;
  dateTo: Date | null = null;
  successFilter: boolean | null = null;

  // Pagination
  pageNumber = 1;
  pageSize = 50;
  totalCount = 0;

  // Reset type options
  resetTypeOptions = [
    { value: null, label: 'PIN_RESET_LOGS.ALL_TYPES' },
    { value: PinResetType.StaffInitiated, label: 'PIN_RESET_LOGS.STAFF_INITIATED' },
    { value: PinResetType.GuestInitiated, label: 'PIN_RESET_LOGS.GUEST_INITIATED' },
    { value: PinResetType.TemporaryPinGenerated, label: 'PIN_RESET_LOGS.TEMPORARY_PIN_GENERATED' }
  ];

  successFilterOptions = [
    { value: null, label: 'PIN_RESET_LOGS.ALL' },
    { value: true, label: 'PIN_RESET_LOGS.SUCCESS' },
    { value: false, label: 'PIN_RESET_LOGS.FAILED' }
  ];

  private destroy$ = new Subject<void>();
  guestId: string | null = null;

  constructor(
    private store: Store<AppState>,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    // Get guestId from route params if present
    this.route.params.pipe(takeUntil(this.destroy$)).subscribe(params => {
      const newGuestId = params['guestId'] || null;
      if (newGuestId !== this.guestId) {
        this.guestId = newGuestId;
        this.pageNumber = 1; // Reset to first page when guest filter changes
        this.currentHotel$.pipe(takeUntil(this.destroy$)).subscribe(hotel => {
          if (hotel?.id) {
            this.loadLogs(hotel.id);
          }
        });
      }
    });

    this.currentHotel$.pipe(takeUntil(this.destroy$)).subscribe(hotel => {
      if (hotel?.id && !this.guestId) {
        this.loadLogs(hotel.id);
      }
    });

    this.logs$.pipe(takeUntil(this.destroy$)).subscribe(logs => {
      this.updateDataSource(logs || []);
    });

    this.error$.pipe(takeUntil(this.destroy$)).subscribe(pagination => {
      if (pagination) {
        this.totalCount = pagination.totalCount;
        this.pageNumber = pagination.pageNumber;
        this.pageSize = pagination.pageSize;
      }
    });
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadLogs(hotelId: string): void {
    const request: GetPinResetLogsRequest = {
      pageNumber: this.pageNumber,
      pageSize: this.pageSize,
      guestId: this.guestId,
      resetType: this.selectedResetType,
      dateFrom: this.dateFrom ? this.dateFrom.toISOString().split('T')[0] : null,
      dateTo: this.dateTo ? this.dateTo.toISOString().split('T')[0] : null,
      success: this.successFilter
    };

    if (this.guestId) {
      this.store.dispatch(HotelActions.loadGuestPinResetLogs({
        hotelId,
        guestId: this.guestId,
        request
      }));
    } else {
      this.store.dispatch(HotelActions.loadPinResetLogs({
        hotelId,
        request
      }));
    }
  }

  updateDataSource(logs: PinResetLogResponse[]): void {
    this.dataSource.data = logs;
  }

  onPageChange(event: PageEvent): void {
    this.pageNumber = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.currentHotel$.pipe(takeUntil(this.destroy$), takeUntil(this.destroy$)).subscribe(hotel => {
      if (hotel?.id) {
        this.loadLogs(hotel.id);
      }
    });
  }

  applyFilters(): void {
    this.pageNumber = 1;
    this.currentHotel$.pipe(takeUntil(this.destroy$), takeUntil(this.destroy$)).subscribe(hotel => {
      if (hotel?.id) {
        this.loadLogs(hotel.id);
      }
    });
  }

  clearFilters(): void {
    this.selectedResetType = null;
    this.dateFrom = null;
    this.dateTo = null;
    this.successFilter = null;
    this.pageNumber = 1;
    // Navigate to general logs page if viewing guest-specific logs
    if (this.guestId) {
      this.router.navigate(['/hotel/pin-reset-logs']);
    } else {
      this.applyFilters();
    }
  }

  getResetTypeDisplay(type: PinResetType): string {
    return getPinResetTypeDisplayName(type);
  }

  getResetTypeColor(type: PinResetType): string {
    return getPinResetTypeColor(type);
  }

  formatDate(date: string | null | undefined): string {
    if (!date) return '-';
    const d = new Date(date);
    return d.toLocaleDateString();
  }

  formatDateTime(date: string | null | undefined): string {
    if (!date) return '-';
    const d = new Date(date);
    return d.toLocaleString();
  }
}

