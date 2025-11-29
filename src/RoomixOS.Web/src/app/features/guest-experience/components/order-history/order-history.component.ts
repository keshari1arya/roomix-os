import { Component, ChangeDetectionStrategy, OnInit, OnDestroy, AfterViewInit, ViewChild, signal, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatListModule } from '@angular/material/list';
import { MatDividerModule } from '@angular/material/divider';
import { MatTabsModule } from '@angular/material/tabs';
import { MatTableModule, MatTableDataSource } from '@angular/material/table';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Store } from '@ngrx/store';
import { Observable, Subject, combineLatest, of } from 'rxjs';
import { takeUntil, startWith, catchError } from 'rxjs/operators';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';

import { AppState } from 'src/app/store/app.state';
import * as GuestExperienceActions from '../../store/guest-experience.actions';
import * as GuestExperienceSelectors from '../../store/guest-experience.selectors';
import * as GuestSpaActions from '../../spa/store/guest-spa.actions';
import * as GuestSpaSelectors from '../../spa/store/guest-spa.selectors';
import { GuestOrderResponse, OrderStatus, AppointmentResponse, HousekeepingRequestResponse, MaintenanceRequestResponse, AppointmentStatus, RequestStatus, MaintenanceStatus } from 'src/app/api-client/models';
import { OrderStatusUtils } from 'src/app/shared/utils';
import { TokenService } from 'src/app/core/services/token.service';

// Constants
const TAB_NAMES = ['Food', 'Spa', 'Housekeeping', 'Maintenance'] as const;
const VALID_ORDER_TYPES = ['RoomService', 'DineIn', 'Takeout'] as const;
const DEFAULT_TRANSPARENT_COLOR = { backgroundColor: 'transparent', color: 'inherit' } as const;
const DEFAULT_WHITE_COLOR = 'white' as const;

type TabType = typeof TAB_NAMES[number];
type OrderType = 'food' | 'spa' | 'housekeeping' | 'maintenance';

// Unified interface for table display
interface OrderHistoryItem {
  id?: string;
  orderNumber?: string | null;
  orderType?: string | null;
  itemCount?: number;
  totalAmount?: number;
  placedAt?: string;
  status?: string | null;
  type: OrderType;
  treatmentName?: string | null;
  requestType?: string | null;
}

// Status color mappings
interface StatusColorMap {
  [key: number]: { backgroundColor: string; color: string };
}

const SPA_STATUS_COLORS: StatusColorMap = {
  0: { backgroundColor: 'rgb(255, 174, 31)', color: DEFAULT_WHITE_COLOR }, // Pending
  1: { backgroundColor: 'rgb(93, 135, 255)', color: DEFAULT_WHITE_COLOR }, // Confirmed
  2: { backgroundColor: 'rgb(93, 135, 255)', color: DEFAULT_WHITE_COLOR }, // In Progress
  3: { backgroundColor: 'rgb(19, 222, 185)', color: DEFAULT_WHITE_COLOR }, // Completed
  4: { backgroundColor: 'rgb(239, 68, 68)', color: DEFAULT_WHITE_COLOR }, // Cancelled
};

const HOUSEKEEPING_STATUS_COLORS: StatusColorMap = {
  1: { backgroundColor: 'rgb(255, 174, 31)', color: DEFAULT_WHITE_COLOR }, // Pending
  2: { backgroundColor: 'rgb(93, 135, 255)', color: DEFAULT_WHITE_COLOR }, // In Progress
  3: { backgroundColor: 'rgb(19, 222, 185)', color: DEFAULT_WHITE_COLOR }, // Completed
  4: { backgroundColor: 'rgb(239, 68, 68)', color: DEFAULT_WHITE_COLOR }, // Cancelled
  5: { backgroundColor: 'rgb(239, 68, 68)', color: DEFAULT_WHITE_COLOR }, // Rejected
  6: { backgroundColor: 'rgb(255, 174, 31)', color: DEFAULT_WHITE_COLOR }, // On Hold
};

const MAINTENANCE_STATUS_COLORS: StatusColorMap = {
  1: { backgroundColor: 'rgb(255, 174, 31)', color: DEFAULT_WHITE_COLOR }, // Pending
  2: { backgroundColor: 'rgb(93, 135, 255)', color: DEFAULT_WHITE_COLOR }, // Assigned
  3: { backgroundColor: 'rgb(93, 135, 255)', color: DEFAULT_WHITE_COLOR }, // In Progress
  4: { backgroundColor: 'rgb(19, 222, 185)', color: DEFAULT_WHITE_COLOR }, // Completed
  5: { backgroundColor: 'rgb(239, 68, 68)', color: DEFAULT_WHITE_COLOR }, // Cancelled
  6: { backgroundColor: 'rgb(255, 174, 31)', color: DEFAULT_WHITE_COLOR }, // Escalated
};

const FOOD_STATUS_COLORS: StatusColorMap = {
  1: { backgroundColor: 'rgb(255, 174, 31)', color: DEFAULT_WHITE_COLOR }, // Pending
  2: { backgroundColor: 'rgb(93, 135, 255)', color: DEFAULT_WHITE_COLOR }, // Accepted/Confirmed
  3: { backgroundColor: 'rgb(93, 135, 255)', color: DEFAULT_WHITE_COLOR }, // Preparing
  4: { backgroundColor: 'rgb(19, 222, 185)', color: DEFAULT_WHITE_COLOR }, // Ready
  5: { backgroundColor: 'rgb(19, 222, 185)', color: DEFAULT_WHITE_COLOR }, // Delivered
  6: { backgroundColor: 'rgb(239, 68, 68)', color: DEFAULT_WHITE_COLOR }, // Rejected
  7: { backgroundColor: 'rgb(19, 222, 185)', color: DEFAULT_WHITE_COLOR }, // Delivered
  8: { backgroundColor: 'rgb(239, 68, 68)', color: DEFAULT_WHITE_COLOR }, // Rejected
  9: { backgroundColor: 'rgb(239, 68, 68)', color: DEFAULT_WHITE_COLOR }, // Cancelled
};

// Status label mappings
const SPA_STATUS_LABELS: { [key: number]: string } = {
  0: 'SPA.STATUS.PENDING',
  1: 'SPA.STATUS.CONFIRMED',
  2: 'SPA.STATUS.IN_PROGRESS',
  3: 'SPA.STATUS.COMPLETED',
  4: 'SPA.STATUS.CANCELLED',
};

const HOUSEKEEPING_STATUS_LABELS: { [key: number]: string } = {
  1: 'GUEST.HOUSEKEEPING.PENDING',
  2: 'GUEST.HOUSEKEEPING.IN_PROGRESS',
  3: 'GUEST.HOUSEKEEPING.COMPLETED',
  4: 'GUEST.HOUSEKEEPING.CANCELED',
  5: 'GUEST.SERVICE_REQUESTS.REJECTED',
  6: 'GUEST.SERVICE_REQUESTS.ON_HOLD',
};

const MAINTENANCE_STATUS_LABELS: { [key: number]: string } = {
  1: 'GUEST.MAINTENANCE.PENDING',
  2: 'GUEST.MAINTENANCE.ASSIGNED',
  3: 'GUEST.MAINTENANCE.IN_PROGRESS',
  4: 'GUEST.MAINTENANCE.COMPLETED',
  5: 'GUEST.MAINTENANCE.CANCELLED',
  6: 'GUEST.MAINTENANCE.ESCALATED',
};

@Component({
  selector: 'app-order-history',
  standalone: true,
  imports: [
    CommonModule,
    MatButtonModule,
    MatCardModule,
    MatIconModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatToolbarModule,
    MatListModule,
    MatDividerModule,
    MatTabsModule,
    MatTableModule,
    MatPaginatorModule,
    MatSortModule,
    MatTooltipModule,
    TranslateModule,
    TablerIconsModule
  ],
  templateUrl: './order-history.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class OrderHistoryComponent implements OnInit, OnDestroy, AfterViewInit {
  private readonly destroy$ = new Subject<void>();

  // UI state
  readonly activeTab = signal<TabType>('Food');
  readonly displayedColumns: string[] = ['orderNumber', 'orderType', 'items', 'totalAmount', 'placedAt', 'status', 'action'];

  // Observables
  readonly orderHistory$: Observable<GuestOrderResponse[]>;
  readonly spaAppointments$: Observable<AppointmentResponse[]>;
  readonly housekeepingRequests$: Observable<HousekeepingRequestResponse[]>;
  readonly maintenanceRequests$: Observable<MaintenanceRequestResponse[]>;
  readonly ordersLoading$: Observable<boolean>;
  readonly spaLoading$: Observable<boolean>;
  readonly housekeepingLoading$: Observable<boolean>;
  readonly maintenanceLoading$: Observable<boolean>;
  readonly error$: Observable<string | null>;

  // Data storage
  private allFoodOrders: GuestOrderResponse[] = [];
  private allSpaAppointments: AppointmentResponse[] = [];
  private allHousekeepingRequests: HousekeepingRequestResponse[] = [];
  private allMaintenanceRequests: MaintenanceRequestResponse[] = [];

  // Data sources - use single source pattern
  readonly orderList = new MatTableDataSource<OrderHistoryItem>([]);

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  constructor(
    private readonly store: Store<AppState>,
    private readonly router: Router,
    private readonly cdr: ChangeDetectorRef,
    private readonly tokenService: TokenService
  ) {
    this.orderHistory$ = this.store.select(GuestExperienceSelectors.selectOrderHistory);
    this.spaAppointments$ = this.store.select(GuestSpaSelectors.selectGuestSpaMyAppointments);
    this.housekeepingRequests$ = this.store.select(GuestExperienceSelectors.selectHousekeepingRequests);
    this.maintenanceRequests$ = this.store.select(GuestExperienceSelectors.selectMaintenanceRequests);
    this.ordersLoading$ = this.store.select(GuestExperienceSelectors.selectOrdersLoading);
    this.spaLoading$ = this.store.select(GuestSpaSelectors.selectGuestSpaLoading);
    this.housekeepingLoading$ = this.store.select(GuestExperienceSelectors.selectHousekeepingLoading);
    this.maintenanceLoading$ = this.store.select(GuestExperienceSelectors.selectMaintenanceLoading);
    this.error$ = this.store.select(GuestExperienceSelectors.selectError);
  }

  ngOnInit(): void {
    this.loadInitialData();
    this.subscribeToData();
  }

  private loadInitialData(): void {
    this.store.dispatch(GuestExperienceActions.loadOrderHistory());
    this.store.dispatch(GuestExperienceActions.loadMyHousekeepingRequests());
    this.store.dispatch(GuestExperienceActions.loadMyMaintenanceRequests());

    const hotelId = this.tokenService.getHotelId();
    if (hotelId) {
      this.store.dispatch(GuestSpaActions.loadMyAppointments({ hotelId }));
    }
  }

  private subscribeToData(): void {
    combineLatest([
      this.orderHistory$.pipe(startWith([]), catchError(() => of([]))),
      this.spaAppointments$.pipe(startWith([]), catchError(() => of([]))),
      this.housekeepingRequests$.pipe(startWith([]), catchError(() => of([]))),
      this.maintenanceRequests$.pipe(startWith([]), catchError(() => of([])))
    ]).pipe(takeUntil(this.destroy$))
      .subscribe(([orders, appointments, housekeepingRequests, maintenanceRequests]) => {
        this.allFoodOrders = Array.isArray(orders) ? orders : [];
        this.allSpaAppointments = Array.isArray(appointments) ? appointments : [];
        this.allHousekeepingRequests = Array.isArray(housekeepingRequests) ? housekeepingRequests : [];
        this.allMaintenanceRequests = Array.isArray(maintenanceRequests) ? maintenanceRequests : [];
        this.updateTableData();
      });
  }

  ngAfterViewInit(): void {
    this.orderList.paginator = this.paginator;
    this.orderList.sort = this.sort;
    this.cdr.detectChanges();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  handleTabChange(index: number): void {
    const tabName = TAB_NAMES[index] || TAB_NAMES[0];
    this.activeTab.set(tabName);
    this.loadDataForTab(tabName);
    this.updateTableData();
  }

  private loadDataForTab(tabName: TabType): void {
    switch (tabName) {
      case 'Food':
        this.store.dispatch(GuestExperienceActions.loadOrderHistory());
        break;
      case 'Spa':
        const hotelId = this.tokenService.getHotelId();
        if (hotelId) {
          this.store.dispatch(GuestSpaActions.loadMyAppointments({ hotelId }));
        }
        break;
      case 'Housekeeping':
        this.store.dispatch(GuestExperienceActions.loadMyHousekeepingRequests());
        break;
      case 'Maintenance':
        this.store.dispatch(GuestExperienceActions.loadMyMaintenanceRequests());
        break;
    }
  }

  private updateTableData(): void {
    const activeTab = this.activeTab();
    const tableData = this.getTableDataForTab(activeTab);
    
    this.orderList.data = tableData;
    
    if (this.paginator) {
      this.paginator.firstPage();
    }
    
    this.cdr.detectChanges();
  }

  private getTableDataForTab(tabName: TabType): OrderHistoryItem[] {
    switch (tabName) {
      case 'Food':
        return this.allFoodOrders
          .filter(order => order.orderType && VALID_ORDER_TYPES.includes(order.orderType as any))
          .map(order => this.transformFoodOrder(order));
      case 'Spa':
        return this.allSpaAppointments.map(appointment => this.transformSpaAppointment(appointment));
      case 'Housekeeping':
        return this.allHousekeepingRequests.map(request => this.transformHousekeepingRequest(request));
      case 'Maintenance':
        return this.allMaintenanceRequests.map(request => this.transformMaintenanceRequest(request));
      default:
        return [];
    }
  }

  private transformFoodOrder(order: GuestOrderResponse): OrderHistoryItem {
    return {
      id: order.orderId,
      orderNumber: order.orderNumber,
      orderType: order.orderType,
      itemCount: order.itemCount,
      totalAmount: order.totalAmount,
      placedAt: order.placedAt,
      status: order.status,
      type: 'food'
    };
  }

  private transformSpaAppointment(appointment: AppointmentResponse): OrderHistoryItem {
    return {
      id: appointment.id,
      orderNumber: appointment.id,
      orderType: 'Spa',
      itemCount: 1,
      totalAmount: 0, // Spa appointments may not have price in this model
      placedAt: appointment.startUtc,
      status: appointment.status?.toString(),
      type: 'spa',
      treatmentName: appointment.treatmentName
    };
  }

  private transformHousekeepingRequest(request: HousekeepingRequestResponse): OrderHistoryItem {
    return {
      id: request.id,
      orderNumber: request.id,
      orderType: 'Housekeeping',
      itemCount: 1,
      totalAmount: 0, // Housekeeping requests may not have price
      placedAt: request.requestedUtc || request.createdAt,
      status: request.status?.toString(),
      type: 'housekeeping',
      requestType: request.requestType?.toString()
    };
  }

  private transformMaintenanceRequest(request: MaintenanceRequestResponse): OrderHistoryItem {
    return {
      id: request.id,
      orderNumber: request.id,
      orderType: 'Maintenance',
      itemCount: 1,
      totalAmount: 0, // Maintenance requests may not have price
      placedAt: request.requestedAt || request.createdAt,
      status: request.status?.toString(),
      type: 'maintenance',
      requestType: request.requestType?.toString()
    };
  }

  onOrderClick(item: OrderHistoryItem): void {
    if (!item.id) return;
    
    switch (item.type) {
      case 'food':
        this.router.navigate(['/guest/orders', item.id]);
        break;
      case 'spa':
        // Navigate to spa appointment details if route exists
        this.router.navigate(['/guest/spa/appointments']);
        break;
      case 'housekeeping':
        this.router.navigate(['/guest/housekeeping', item.id]);
        break;
      case 'maintenance':
        this.router.navigate(['/guest/maintenance', item.id]);
        break;
    }
  }

  onBackToProfile(): void {
    this.router.navigate(['/guest/dashboard']);
  }

  onClearError(): void {
    this.store.dispatch(GuestExperienceActions.clearError());
  }
  
  onTrackOrder(event: Event, item: OrderHistoryItem): void {
    event.stopPropagation(); // Prevent card click
    if (item.id && item.type === 'food' && this.canTrackOrder(item.status)) {
      this.router.navigate(['/guest/orders', item.id, 'track']);
    }
  }

  viewOrderDetails(item: OrderHistoryItem): void {
    this.onOrderClick(item);
  }
  
  canTrackOrder(status: string | null | undefined): boolean {
    const numericStatus = this.parseStatus(status, 'food');
    if (!numericStatus) return false;
    
    // Can track if order is not delivered, rejected, or cancelled
    return numericStatus !== OrderStatus.$7 && // Delivered
           numericStatus !== OrderStatus.$8 && // Rejected
           numericStatus !== OrderStatus.$9;   // Cancelled
  }

  getStatusColor(status: string | null | undefined, type: OrderType): { backgroundColor: string; color: string } {
    const numericStatus = this.parseStatus(status, type);
    if (numericStatus === null) {
      return DEFAULT_TRANSPARENT_COLOR;
    }

    const colorMap = this.getStatusColorMap(type);
    return colorMap[numericStatus] || DEFAULT_TRANSPARENT_COLOR;
  }

  private getStatusColorMap(type: OrderType): StatusColorMap {
    switch (type) {
      case 'spa':
        return SPA_STATUS_COLORS;
      case 'housekeeping':
        return HOUSEKEEPING_STATUS_COLORS;
      case 'maintenance':
        return MAINTENANCE_STATUS_COLORS;
      default:
        return FOOD_STATUS_COLORS;
    }
  }

  getStatusIcon(status: string | null | undefined): string {
    const numericStatus = this.parseStatus(status, 'food');
    return OrderStatusUtils.getStatusIcon(numericStatus as OrderStatus);
  }

  getStatusString(status: string | null | undefined, type: OrderType): string {
    const numericStatus = this.parseStatus(status, type);
    
    if (numericStatus === null) {
      if (type === 'spa') return 'SPA.STATUS.UNKNOWN';
      if (type === 'housekeeping') return 'GUEST.HOUSEKEEPING.STATUS';
      if (type === 'maintenance') return 'GUEST.MAINTENANCE.STATUS';
      return '';
    }

    switch (type) {
      case 'spa':
        return SPA_STATUS_LABELS[numericStatus] || 'SPA.STATUS.UNKNOWN';
      case 'housekeeping':
        return HOUSEKEEPING_STATUS_LABELS[numericStatus] || 'GUEST.HOUSEKEEPING.STATUS';
      case 'maintenance':
        return MAINTENANCE_STATUS_LABELS[numericStatus] || 'GUEST.MAINTENANCE.STATUS';
      default:
        return OrderStatusUtils.getStatusLabel(numericStatus as OrderStatus);
    }
  }

  formatOrderType(orderType: string | null | undefined, type: OrderType): string {
    if (type === 'spa') {
      return 'GUEST.ORDER_HISTORY.SERVICE_SPA';
    }
    if (type === 'housekeeping') {
      return 'GUEST.ORDER_HISTORY.SERVICE_HOUSEKEEPING';
    }
    if (type === 'maintenance') {
      return 'GUEST.ORDER_HISTORY.SERVICE_MAINTENANCE';
    }
    
    if (!orderType) {
      return 'GUEST.ORDER_HISTORY.ORDER_TYPE.ROOM_SERVICE';
    }
    
    const orderTypeMap: { [key: string]: string } = {
      'roomservice': 'GUEST.ORDER_HISTORY.ORDER_TYPE.ROOM_SERVICE',
      'dinein': 'GUEST.ORDER_HISTORY.ORDER_TYPE.DINE_IN',
      'takeout': 'GUEST.ORDER_HISTORY.ORDER_TYPE.TAKEOUT',
    };
    
    return orderTypeMap[orderType.toLowerCase()] || 'GUEST.ORDER_HISTORY.ORDER_TYPE.UNKNOWN';
  }

  trackByOrderId(index: number, item: OrderHistoryItem): string | undefined {
    return item.id;
  }

  private parseStatus(status: string | null | undefined, type: OrderType): number | null {
    if (!status) return null;
    
    const numericStatus = parseInt(status, 10);
    if (isNaN(numericStatus)) return null;

    // Validate status ranges based on type
    if (type === 'food' && (numericStatus < 1 || numericStatus > 9)) return null;
    
    return numericStatus;
  }
}
