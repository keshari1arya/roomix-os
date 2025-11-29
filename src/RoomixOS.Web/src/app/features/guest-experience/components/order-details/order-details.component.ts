import { Component, ChangeDetectionStrategy, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, ActivatedRoute } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatListModule } from '@angular/material/list';
import { MatDividerModule } from '@angular/material/divider';
import { MatStepperModule } from '@angular/material/stepper';
import { MatTableModule } from '@angular/material/table';
import { Store } from '@ngrx/store';
import { Observable, Subject, combineLatest } from 'rxjs';
import { takeUntil, map, filter, switchMap } from 'rxjs/operators';
import { TranslateModule, TranslateService } from '@ngx-translate/core';

import { AppState } from 'src/app/store/app.state';
import * as GuestExperienceActions from '../../store/guest-experience.actions';
import * as GuestExperienceSelectors from '../../store/guest-experience.selectors';
import { GuestOrderResponse, GuestOrderItemResponse, OrderStatus } from 'src/app/api-client/models';
import { OrderStatusUtils } from 'src/app/shared/utils';

interface OrderStep {
  label: string;
  icon: string;
  completed: boolean;
  active: boolean;
  timestamp?: string | null;
}

@Component({
  selector: 'app-order-details',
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
    MatStepperModule,
    MatTableModule,
    TranslateModule
  ],
  templateUrl: './order-details.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class OrderDetailsComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  // Observables
  orderDetails$: Observable<GuestOrderResponse | null>;
  orderDetailsLoading$: Observable<boolean>;
  error$: Observable<string | null>;
  orderId$: Observable<string>;

  // Computed observables
  orderSteps$: Observable<OrderStep[]>;
  isOrderDelivered$: Observable<boolean>;

  // Table columns
  displayedColumns: string[] = ['itemName', 'quantity', 'unitPrice', 'total'];

  constructor(
    private store: Store<AppState>,
    private router: Router,
    private route: ActivatedRoute,
    private translateService: TranslateService
  ) {
    this.orderDetails$ = this.store.select(GuestExperienceSelectors.selectOrderDetails);
    this.orderDetailsLoading$ = this.store.select(GuestExperienceSelectors.selectOrderDetailsLoading);
    this.error$ = this.store.select(GuestExperienceSelectors.selectError);
    
    this.orderId$ = this.route.params.pipe(
      map(params => params['orderId']),
      filter(orderId => !!orderId)
    );

    this.orderSteps$ = this.orderDetails$.pipe(
      map(order => this.buildOrderSteps(order))
    );

    this.isOrderDelivered$ = this.orderDetails$.pipe(
      map(order => this.isDelivered(order?.status || undefined))
    );
  }

  ngOnInit(): void {
    // Load order details when component initializes
    this.orderId$.pipe(
      takeUntil(this.destroy$)
    ).subscribe(orderId => {
      if (orderId) {
        this.store.dispatch(GuestExperienceActions.loadOrderDetails({ orderId }));
      }
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    // Clear order details when leaving the component
    this.store.dispatch(GuestExperienceActions.clearOrderDetails());
  }

  onBackToOrders(): void {
    this.router.navigate(['/guest/orders']);
  }

  onBackToDashboard(): void {
    this.router.navigate(['/guest/dashboard']);
  }

  onClearError(): void {
    this.store.dispatch(GuestExperienceActions.clearError());
  }

  onReorderItems(order: GuestOrderResponse): void {
    // TODO: Implement reorder functionality
    // This would involve adding items from this order back to the cart
    console.log('Reorder not implemented yet', order);
  }
  
  onTrackOrder(order: GuestOrderResponse): void {
    if (order.orderId && this.canTrackOrder(order.status)) {
      this.router.navigate(['/guest/orders', order.orderId, 'track']);
    }
  }
  
  canTrackOrder(status: string | null | undefined): boolean {
    if (!status) return false;
    const numericStatus = parseInt(status, 10);
    if (isNaN(numericStatus)) return false;
    
    // Can track if order is not delivered, rejected, or cancelled
    return numericStatus !== OrderStatus.$7 && // Delivered
           numericStatus !== OrderStatus.$8 && // Rejected
           numericStatus !== OrderStatus.$9;   // Cancelled
  }

  getStatusColor(status: string | null | undefined): string {
    const numericStatus = this.parseStatusToNumber(status);
    return OrderStatusUtils.getStatusColor(numericStatus);
  }

  getStatusIcon(status: string | null | undefined): string {
    const numericStatus = this.parseStatusToNumber(status);
    return OrderStatusUtils.getStatusIcon(numericStatus);
  }

  getStatusLabel(status: string | null | undefined): string {
    const numericStatus = this.parseStatusToNumber(status);
    const labelKey = OrderStatusUtils.getStatusLabel(numericStatus);
    return this.translateService.instant(labelKey);
  }

  formatOrderType(orderType: string | null | undefined): string {
    if (!orderType) {
      return this.translateService.instant('GUEST.ORDER_DETAILS.ORDER_TYPE.ROOM_SERVICE');
    }
    
    const orderTypeLower = orderType.toLowerCase();
    let translationKey = '';
    
    switch (orderTypeLower) {
      case 'roomservice':
        translationKey = 'GUEST.ORDER_DETAILS.ORDER_TYPE.ROOM_SERVICE';
        break;
      case 'restaurant':
        translationKey = 'GUEST.ORDER_DETAILS.ORDER_TYPE.RESTAURANT';
        break;
      case 'delivery':
        translationKey = 'GUEST.ORDER_DETAILS.ORDER_TYPE.DELIVERY';
        break;
      default:
        return orderType;
    }
    
    return this.translateService.instant(translationKey);
  }

  trackByItemId(index: number, item: GuestOrderItemResponse): string | undefined {
    return `${index}`; // Use index since GuestOrderItemResponse doesn't have an id
  }

  private buildOrderSteps(order: GuestOrderResponse | null): OrderStep[] {
    if (!order) return [];

    const currentStatus = order.status?.toLowerCase();
    const steps: OrderStep[] = [
        {
          label: this.translateService.instant('GUEST.ORDER_DETAILS.TRACKING_STEPS.ORDER_RECEIVED'),
          icon: 'receipt',
          completed: true,
          active: false,
          timestamp: order.placedAt
        },
        {
          label: this.translateService.instant('GUEST.ORDER_DETAILS.TRACKING_STEPS.PREPARING'),
          icon: 'restaurant',
          completed: this.isStatusCompleted(currentStatus, 'preparing'),
          active: currentStatus === 'preparing' || currentStatus === 'in-progress',
          timestamp: undefined // API doesn't provide preparingStartedAt
        },
        {
          label: this.translateService.instant('GUEST.ORDER_DETAILS.TRACKING_STEPS.READY'),
          icon: 'check_circle',
          completed: this.isStatusCompleted(currentStatus, 'ready'),
          active: currentStatus === 'ready',
          timestamp: undefined // API doesn't provide readyAt
        },
        {
          label: this.translateService.instant('GUEST.ORDER_DETAILS.TRACKING_STEPS.OUT_FOR_DELIVERY'),
          icon: 'local_shipping',
          completed: this.isStatusCompleted(currentStatus, 'out-for-delivery'),
          active: currentStatus === 'out-for-delivery',
          timestamp: order.estimatedDeliveryAt
        },
        {
          label: this.translateService.instant('GUEST.ORDER_DETAILS.TRACKING_STEPS.DELIVERED'),
          icon: 'check_circle',
          completed: this.isStatusCompleted(currentStatus, 'delivered'),
          active: currentStatus === 'delivered',
          timestamp: order.deliveredAt
        }
    ];

    // Handle cancelled orders
    if (currentStatus === 'cancelled') {
      return [
        steps[0], // Order Received
        {
          label: this.translateService.instant('GUEST.ORDER_DETAILS.TRACKING_STEPS.CANCELLED'),
          icon: 'cancel',
          completed: true,
          active: true,
          timestamp: undefined // API doesn't provide cancelledAt
        }
      ];
    }

    return steps;
  }

  private isStatusCompleted(currentStatus: string | undefined, targetStatus: string): boolean {
    if (!currentStatus) return false;
    
    const statusOrder = ['pending', 'received', 'preparing', 'in-progress', 'ready', 'out-for-delivery', 'delivered'];
    const currentIndex = statusOrder.indexOf(currentStatus);
    const targetIndex = statusOrder.indexOf(targetStatus);
    
    return currentIndex >= targetIndex;
  }

  private isDelivered(status: string | null | undefined): boolean {
    const numericStatus = this.parseStatusToNumber(status);
    return numericStatus === OrderStatus.$7; // Delivered
  }

  private parseStatusToNumber(status: string | null | undefined): OrderStatus | null {
    if (!status) return null;
    const numericStatus = parseInt(status, 10);
    if (isNaN(numericStatus) || numericStatus < 1 || numericStatus > 9) return null;
    return numericStatus as OrderStatus;
  }
}
