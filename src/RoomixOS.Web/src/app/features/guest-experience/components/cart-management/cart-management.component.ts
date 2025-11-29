import { Component, ChangeDetectionStrategy, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { Store } from '@ngrx/store';
import { Actions, ofType } from '@ngrx/effects';
import { PlaceOrderRequest, OrderPlacedResponse } from 'src/app/api-client/models';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';

import { MaterialModule } from 'src/app/material.module';
import * as GuestExperienceActions from '../../store/guest-experience.actions';
import { selectCart, selectCartTotal, selectIsPlacingOrder } from '../../store/guest-experience.selectors';
import { OrderConfirmationComponent } from './order-confirmation/order-confirmation.component';
import { OrderTrackingComponent } from './order-tracking/order-tracking.component';
import { NotificationService } from 'src/app/core/services/notification.service';

@Component({
  selector: 'app-cart-management',
  imports: [
    CommonModule,
    MaterialModule,
    RouterModule,
    TranslateModule,
    OrderConfirmationComponent,
    OrderTrackingComponent
  ],
  templateUrl: './cart-management.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CartManagementComponent implements OnInit, OnDestroy {
  cart$ = this.store.select(selectCart);
  cartTotal$ = this.store.select(selectCartTotal);
  isPlacingOrder$ = this.store.select(selectIsPlacingOrder);
  
  currentStep: 'cart' | 'confirmation' | 'tracking' = 'cart';
  lastPlacedOrder: OrderPlacedResponse | null = null;
  private destroy$ = new Subject<void>();

  constructor(
    private store: Store,
    private actions$: Actions,
    private router: Router,
    private notificationService: NotificationService
  ) {}

  ngOnInit(): void {
    this.store.dispatch(GuestExperienceActions.loadCart());
    this.subscribeToOrderPlacement();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private subscribeToOrderPlacement(): void {
    this.actions$.pipe(
      ofType(GuestExperienceActions.placeOrderSuccess),
      takeUntil(this.destroy$)
    ).subscribe(({ order }) => {
      this.lastPlacedOrder = order;
      this.currentStep = 'tracking';
      this.notificationService.success('Order placed successfully!');
      
      // Navigate to guest dashboard after a short delay  
      setTimeout(() => {
        this.router.navigate(['/guest/dashboard']);
      }, 3000);
    });
  }

  onUpdateQuantity(itemId: string, quantity: number): void {
    if (quantity <= 0) {
      this.store.dispatch(GuestExperienceActions.removeFromCart({ itemId }));
    } else {
      this.store.dispatch(GuestExperienceActions.updateCartItemQuantity({ itemId, quantity }));
    }
  }

  onClearCart(): void {
    this.store.dispatch(GuestExperienceActions.clearCart());
  }

  onProceedToCheckout(): void {
    this.currentStep = 'confirmation';
  }

  onPlaceOrder(orderData: PlaceOrderRequest): void {
    this.store.dispatch(GuestExperienceActions.placeOrder({ request: orderData }));
    // Don't set currentStep here - let the effect handler do it on success
  }

  onBackToCart(): void {
    this.currentStep = 'cart';
  }
}
