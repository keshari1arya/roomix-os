import { Component, ChangeDetectionStrategy, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Store } from '@ngrx/store';
import { Observable, Subject, combineLatest } from 'rxjs';
import { takeUntil, tap, switchMap, map, filter, distinctUntilChanged } from 'rxjs/operators';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { MatOptionModule } from '@angular/material/core';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatBadgeModule } from '@angular/material/badge';
import { MatToolbarModule } from '@angular/material/toolbar';
import { TranslateModule } from '@ngx-translate/core';
import { RouterModule, ActivatedRoute } from '@angular/router';

import * as KitchenActions from '../../store/kitchen.actions';
import {
  selectFilteredOrders,
  selectKitchenLoading,
  selectKitchenError,
  selectAutoRefreshEnabled,
  selectLastRefresh,
  selectOrdersByStatus,
  selectActiveRestaurants,
  selectSelectedRestaurant,
  selectSelectedRestaurantId,
  selectRestaurantsLoading
} from '../../store/kitchen.selectors';
import { selectCurrentHotel } from '../../../../store/app.selectors';
import { OrderCardComponent } from '../order-card/order-card.component';
import { StatusUpdateDialogComponent } from '../status-update-dialog/status-update-dialog.component';
import { OrderStatus, OrderType, KitchenOrderResponse } from '../../../../api-client/models';
import { MatDialog } from '@angular/material/dialog';
import { OrderStatusUtils } from '../../../../shared/utils';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatTooltipModule } from '@angular/material/tooltip';
import { TablerIconsModule } from 'angular-tabler-icons';
import { AudioService } from '../../../../core/services/audio.service';
import { NewOrderDetectionService } from '../../../../core/services/new-order-detection.service';
import { OrderAlertQueueService } from '../../../../core/services/order-alert-queue.service';
import { NoHotelComponent } from '../../../../shared/components/no-hotel/no-hotel.component';
import { selectHasHotels } from '../../../../store/app.selectors';

interface AlertSystemDebugInfo {
  audio: {
    isBuzzing: boolean;
  };
  detection: unknown;
  queue: unknown;
}

@Component({
  selector: 'app-kitchen-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    TranslateModule,
    MatToolbarModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatSelectModule,
    MatOptionModule,
    MatSlideToggleModule,
    MatBadgeModule,
    MatFormFieldModule,
    MatTooltipModule,
    TablerIconsModule,
    OrderCardComponent,
    NoHotelComponent
  ],
  templateUrl: './kitchen-dashboard.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class KitchenDashboardComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  // Dashboard type from route data (kitchen or delivery) - must be declared before orders$
  dashboardType$ = this.route.data.pipe(
    map(data => data['dashboardType'] || 'kitchen')
  );

  // Observables with new order detection
  // Filter orders by dashboard type: kitchen shows Pending/Accepted/Preparing/Ready, delivery shows Ready/PickedUp/OutForDelivery/Delivered
  orders$ = combineLatest([
    this.store.select(selectFilteredOrders),
    this.dashboardType$
  ]).pipe(
    map(([orders, dashboardType]) => {
      if (dashboardType === 'delivery') {
        // Delivery dashboard: Only show Ready, PickedUp, OutForDelivery (exclude Delivered orders)
        return orders.filter(order => 
          order.status === OrderStatus.$4 || // Ready
          order.status === OrderStatus.$5 || // PickedUp
          order.status === OrderStatus.$6    // OutForDelivery
          // Exclude Delivered ($7) - delivered orders should not be shown
        );
      } else {
        // Kitchen dashboard: Only show Pending, Accepted, Preparing, Ready
        return orders.filter(order => 
          order.status === OrderStatus.$1 || // Pending
          order.status === OrderStatus.$2 || // Accepted
          order.status === OrderStatus.$3 || // Preparing
          order.status === OrderStatus.$4    // Ready
        );
      }
    }),
    tap(orders => this.processOrdersForNewAlerts(orders))
  );
  ordersByStatus$ = this.store.select(selectOrdersByStatus);
  loading$ = this.store.select(selectKitchenLoading);
  error$ = this.store.select(selectKitchenError);
  autoRefreshEnabled$ = this.store.select(selectAutoRefreshEnabled);
  lastRefresh$ = this.store.select(selectLastRefresh);
  currentHotel$ = this.store.select(selectCurrentHotel);
  hasHotels$ = this.store.select(selectHasHotels);
  
  // Dashboard title based on type
  dashboardTitle$ = this.dashboardType$.pipe(
    map(type => type === 'delivery' ? 'Delivery Dashboard' : 'Kitchen Dashboard')
  );
  
  // Restaurant selection observables
  restaurants$ = this.store.select(selectActiveRestaurants);
  selectedRestaurant$ = this.store.select(selectSelectedRestaurant);
  selectedRestaurantId$ = this.store.select(selectSelectedRestaurantId);
  restaurantsLoading$ = this.store.select(selectRestaurantsLoading);

  // Dynamic status options based on dashboard type
  statusOptions$ = this.dashboardType$.pipe(
    map(type => OrderStatusUtils.getStatusOptionsForWorkflow(type === 'delivery' ? 'delivery' : 'kitchen'))
  );

  // Expose OrderStatus enum to template
  OrderStatus = OrderStatus;

  // Current selected status for filter
  currentSelectedStatus: OrderStatus | null = null;

  // New Order Alert System
  queueLength$ = this.orderAlertQueueService.queueLength$;
  isShowingDialog$ = this.orderAlertQueueService.isShowingDialog$;
  private forceOrderDetection = false;

  constructor(
    private store: Store,
    private route: ActivatedRoute,
    private dialog: MatDialog,
    private audioService: AudioService,
    private newOrderDetectionService: NewOrderDetectionService,
    private orderAlertQueueService: OrderAlertQueueService
  ) { }

  ngOnInit(): void {
    // Load restaurants when hotel is available
    this.currentHotel$.pipe(
      takeUntil(this.destroy$)
    ).subscribe(hotel => {
      if (hotel?.id) {
        this.store.dispatch(KitchenActions.loadRestaurants({ hotelId: hotel.id }));
      }
    });

    // Watch for selected restaurant and dashboard type changes
    combineLatest([
      this.currentHotel$,
      this.selectedRestaurantId$,
      this.dashboardType$
    ]).pipe(
      takeUntil(this.destroy$),
      filter(([hotel, restaurantId, dashboardType]) => !!(hotel?.id && restaurantId))
    ).subscribe(([hotel, restaurantId, dashboardType]) => {
      this.store.dispatch(KitchenActions.loadOrders({ 
        hotelId: hotel!.id, 
        restaurantId: restaurantId!,
        dashboardType: dashboardType
      }));
      this.store.dispatch(KitchenActions.startAutoRefresh({ 
        hotelId: hotel!.id, 
        restaurantId: restaurantId!,
        dashboardType: dashboardType
      }));
    });
  }

  ngOnDestroy(): void {
    this.store.dispatch(KitchenActions.stopAutoRefresh());
    
    // Cleanup new order alert system
    this.audioService.stopNewOrderAlert();
    this.orderAlertQueueService.stopAllAlerts();
    this.newOrderDetectionService.reset();
    
    this.destroy$.next();
    this.destroy$.complete();
  }

  onRefreshOrders(): void {
    combineLatest([
      this.currentHotel$,
      this.selectedRestaurantId$,
      this.dashboardType$
    ]).pipe(
      takeUntil(this.destroy$)
    ).subscribe(([hotel, restaurantId, dashboardType]) => {
      if (hotel?.id && restaurantId) {
        // Force detection on manual refresh to catch existing pending orders
        this.forceOrderDetection = true;
        this.store.dispatch(KitchenActions.refreshOrders({ 
          hotelId: hotel.id, 
          restaurantId: restaurantId,
          dashboardType: dashboardType
        }));
        console.log('🔄 Manual refresh triggered - will force order detection');
      }
    });
  }
  
  onRestaurantChange(restaurantId: string): void {
    this.store.dispatch(KitchenActions.selectRestaurant({ restaurantId }));
  }

  onToggleAutoRefresh(): void {
    this.store.dispatch(KitchenActions.toggleAutoRefresh());
  }

  onStatusFilterChange(status: OrderStatus | null): void {
    this.currentSelectedStatus = status;
    this.store.dispatch(KitchenActions.setStatusFilter({ status }));
  }

  onUpdateOrderStatus(order: KitchenOrderResponse): void {
    this.dashboardType$.pipe(
      takeUntil(this.destroy$)
    ).subscribe(dashboardType => {
      const dialogRef = this.dialog.open(StatusUpdateDialogComponent, {
        width: '400px',
        data: { 
          order,
          dashboardType: dashboardType === 'delivery' ? 'delivery' : 'kitchen'
        }
      });

      dialogRef.afterClosed().subscribe(result => {
        if (result && result.status) {
          combineLatest([
            this.currentHotel$,
            this.selectedRestaurantId$
          ]).pipe(
            takeUntil(this.destroy$)
          ).subscribe(([hotel, restaurantId]) => {
            if (hotel?.id && restaurantId) {
              this.store.dispatch(KitchenActions.updateOrderStatus({
                hotelId: hotel.id,
                restaurantId: restaurantId,
                orderId: order.id!,
                status: result.status,
                reason: result.reason
              }));
            }
          });
        }
      });
    });
  }

  onSelectOrder(order: KitchenOrderResponse): void {
    this.store.dispatch(KitchenActions.selectOrder({ order }));
  }

  onClearError(): void {
    this.store.dispatch(KitchenActions.clearError());
  }

  getStatusColor(status: OrderStatus | undefined): string {
    return OrderStatusUtils.getStatusColor(status);
  }

  getStatusIcon(status: OrderStatus | undefined): string {
    return OrderStatusUtils.getStatusIcon(status);
  }

  trackOrderById(index: number, order: KitchenOrderResponse): string {
    return order.id || index.toString();
  }

  selectedStatus(): OrderStatus | null {
    return this.currentSelectedStatus;
  }

  /**
   * Process orders for new order alerts
   */
  private processOrdersForNewAlerts(orders: KitchenOrderResponse[]): void {
    if (!orders) return;

    // Check if we should force detection (e.g., on manual refresh)
    const forceDetection = this.forceOrderDetection;
    if (this.forceOrderDetection) {
      this.forceOrderDetection = false; // Reset flag after use
      console.log('🔄 Using force detection for order processing');
    }

    // Detect new orders
    const newOrders = this.newOrderDetectionService.processOrders(orders, forceDetection);
    
    // Add new orders to alert queue
    if (newOrders.length > 0) {
      this.orderAlertQueueService.addOrdersToQueue(newOrders);
      console.log(`🚨 Processing ${newOrders.length} new orders for alerts`);
    }
  }

  /**
   * Handle order status update when acknowledged
   */
  updateOrderStatusAfterAcknowledgment(orderId: string, newStatus: OrderStatus): void {
    combineLatest([
      this.currentHotel$,
      this.selectedRestaurantId$
    ]).pipe(
      takeUntil(this.destroy$)
    ).subscribe(([hotel, restaurantId]) => {
      if (hotel?.id && restaurantId) {
        this.store.dispatch(KitchenActions.updateOrderStatus({
          hotelId: hotel.id,
          restaurantId: restaurantId,
          orderId: orderId,
          status: newStatus,
          reason: 'Order acknowledged by kitchen staff'
        }));
        
        console.log(`📋 Updated order #${orderId?.substring(0, 8)} status to:`, newStatus);
      }
    });
  }

  /**
   * Get alert system status for debugging
   */
  getAlertSystemStatus(): AlertSystemDebugInfo {
    return {
      audio: {
        isBuzzing: this.audioService.isBuzzing
      },
      detection: this.newOrderDetectionService.getDebugInfo(),
      queue: this.orderAlertQueueService.getDebugInfo()
    };
  }

  /**
   * Emergency stop all alerts (for testing/debugging)
   */
  emergencyStopAlerts(): void {
    this.orderAlertQueueService.stopAllAlerts();
    console.log('🛑 Emergency stop triggered from dashboard');
  }

  /**
   * Test audio manually (for debugging)
   */
  testAudio(): void {
    console.log('🎧 Testing audio manually...');
    this.audioService.startNewOrderAlert();
    
    // Auto stop after 10 seconds for testing
    setTimeout(() => {
      this.audioService.stopNewOrderAlert();
      console.log('🎧 Manual audio test completed');
    }, 10000);
  }
}