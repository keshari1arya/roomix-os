import { Component, ChangeDetectionStrategy, OnInit, OnDestroy, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatChipsModule } from '@angular/material/chips';
import { MatToolbarModule } from '@angular/material/toolbar';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { Store } from '@ngrx/store';
import { interval, Observable } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { map, filter, switchMap, takeUntil } from 'rxjs/operators';
import { OrderPlacedResponse, GuestOrderResponse } from 'src/app/api-client/models';
import { OrderStatusUtils } from '../../../../../shared/utils';
import { Subject } from 'rxjs';

import * as GuestExperienceActions from '../../../store/guest-experience.actions';
import { selectCurrentOrder, selectOrderHistory, selectOrderDetails } from '../../../store/guest-experience.selectors';

@Component({
  selector: 'app-order-tracking',
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatChipsModule,
    MatToolbarModule,
    RouterModule,
    TranslateModule
  ],
  templateUrl: './order-tracking.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class OrderTrackingComponent implements OnInit, OnDestroy {
  @Input() order: OrderPlacedResponse | null = null;
  
  private destroy$ = new Subject<void>();

  // Observables
  currentOrder$ = this.store.select(selectCurrentOrder);
  orderDetails$ = this.store.select(selectOrderDetails);
  orderHistory$ = this.store.select(selectOrderHistory);
  orderId$: Observable<string>;
  
  // Route-based tracking support
  isStandalone = false;
  trackingOrderId: string | null = null;

  constructor(
    private store: Store,
    private route: ActivatedRoute,
    private router: Router
  ) {
    // Check if component is used standalone (with route params) or as part of cart flow
    this.orderId$ = this.route.params.pipe(
      map(params => params['orderId']),
      filter(orderId => !!orderId)
    );
    
    // Determine if this is standalone mode
    this.route.params.subscribe(params => {
      if (params['orderId']) {
        this.isStandalone = true;
        this.trackingOrderId = params['orderId'];
      }
    });
  }

  ngOnInit(): void {
    // Handle both input-based and route-based order tracking
    const orderIdToTrack = this.trackingOrderId || this.order?.orderId;
    
    if (orderIdToTrack) {
      // Load initial order details
      this.store.dispatch(GuestExperienceActions.loadOrderDetails({
        orderId: orderIdToTrack
      }));
      
      // Set up 15-second polling for order status updates
      interval(15000)
        .pipe(takeUntil(this.destroy$))
        .subscribe(() => {
          this.store.dispatch(GuestExperienceActions.loadOrderDetails({
            orderId: orderIdToTrack
          }));
        });
    }
  }
  
  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
  
  // Helpers for template compatibility between OrderPlacedResponse and GuestOrderResponse
  getDisplayMessage(order: any): string {
    return order?.statusMessage || order?.message || '';
  }

  getEstimatedTime(order: any): string | null {
    return order?.estimatedDeliveryAt || order?.estimatedReadyAt || null;
  }

  getRoomNumber(order: any): string | null {
    return order?.roomNumber || null;
  }

  onBackToOrders(): void {
    this.router.navigate(['/guest/orders']);
  }

  onBackToDashboard(): void {
    this.router.navigate(['/guest/dashboard']);
  }

  getStatusColor(status: string | null | undefined): string {
    return OrderStatusUtils.getStatusColor(status);
  }

  getStatusIcon(status: string | null | undefined): string {
    return OrderStatusUtils.getStatusIcon(status);
  }
}
