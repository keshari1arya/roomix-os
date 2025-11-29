import { Injectable, inject } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { Store } from '@ngrx/store';
import { of, timer, EMPTY } from 'rxjs';
import {
  map,
  catchError,
  switchMap,
  takeUntil,
  withLatestFrom,
  filter
} from 'rxjs/operators';
import * as KitchenActions from './kitchen.actions';
import { selectAutoRefreshEnabled, selectSelectedRestaurantId, selectCurrentDashboardType } from './kitchen.selectors';
import { KitchenService } from '../../../api-client/services/kitchen.service';
import { RestaurantsService } from '../../../api-client/services/restaurants.service';
import { NotificationService } from '../../../core/services/notification.service';
import { selectCurrentHotelId } from '../../../store/app.selectors';

@Injectable()
export class KitchenEffects {
  private actions$ = inject(Actions);
  private store = inject(Store);
  private kitchenService = inject(KitchenService);
  private restaurantService = inject(RestaurantsService);
  private notificationService = inject(NotificationService);

  // Load Orders - uses domain-specific endpoints
  loadOrders$ = createEffect(() =>
    this.actions$.pipe(
      ofType(KitchenActions.loadOrders),
      switchMap(({ hotelId, restaurantId, dashboardType }) => {
        // Use appropriate endpoint based on dashboard type
        const apiCall = dashboardType === 'delivery'
          ? this.kitchenService.apiHotelsHotelIdRestaurantKitchenDeliveryOrdersGet({ hotelId, restaurantId })
          : this.kitchenService.apiHotelsHotelIdRestaurantKitchenOrdersGet({ hotelId, restaurantId });

        return apiCall.pipe(
          map(response => {
            return KitchenActions.loadOrdersSuccess({ orders: response });
          }),
          catchError(error => {
            return of(KitchenActions.loadOrdersFailure({
              error: error.message || 'Failed to load orders'
            }));
          })
        );
      })
    )
  );

  // Refresh Orders (background refresh) - uses domain-specific endpoints
  refreshOrders$ = createEffect(() =>
    this.actions$.pipe(
      ofType(KitchenActions.refreshOrders),
      switchMap(({ hotelId, restaurantId, dashboardType }) => {
        // Use appropriate endpoint based on dashboard type
        const apiCall = dashboardType === 'delivery'
          ? this.kitchenService.apiHotelsHotelIdRestaurantKitchenDeliveryOrdersGet({ hotelId, restaurantId })
          : this.kitchenService.apiHotelsHotelIdRestaurantKitchenOrdersGet({ hotelId, restaurantId });

        return apiCall.pipe(
          map(response => KitchenActions.loadOrdersSuccess({ orders: response })),
          catchError(error =>
            of(KitchenActions.setError({
              error: 'Failed to refresh orders'
            }))
          )
        );
      })
    )
  );

  // Auto Refresh Timer
  autoRefresh$ = createEffect(() =>
    this.actions$.pipe(
      ofType(KitchenActions.startAutoRefresh),
      switchMap(({ hotelId, restaurantId, dashboardType }) =>
        timer(0, 30000).pipe( // Refresh every 30 seconds
          withLatestFrom(this.store.select(selectAutoRefreshEnabled)),
          filter(([, autoRefreshEnabled]) => autoRefreshEnabled),
          map(() => KitchenActions.refreshOrders({ hotelId, restaurantId, dashboardType })),
          takeUntil(
            this.actions$.pipe(
              ofType(KitchenActions.stopAutoRefresh)
            )
          )
        )
      )
    )
  );

  // Update Order Status
  updateOrderStatus$ = createEffect(() =>
    this.actions$.pipe(
      ofType(KitchenActions.updateOrderStatus),
      switchMap(({ hotelId, restaurantId, orderId, status, reason }) =>
        this.kitchenService.apiHotelsHotelIdRestaurantKitchenOrdersOrderIdStatusPost({
          hotelId,
          orderId,
          body: { status, reason }
        }).pipe(
          map(response => {
            this.notificationService.success('Order status updated successfully');
            return KitchenActions.updateOrderStatusSuccess({ order: response });
          }),
          catchError(error => {
            this.notificationService.error('Failed to update order status');
            return of(KitchenActions.updateOrderStatusFailure({
              error: error.message || 'Failed to update order status',
              orderId
            }));
          })
        )
      )
    )
  );

  // Refresh orders after status update success (to sync with server state)
  refreshAfterStatusUpdate$ = createEffect(() =>
    this.actions$.pipe(
      ofType(KitchenActions.updateOrderStatusSuccess),
      withLatestFrom(
        this.store.select(selectCurrentHotelId),
        this.store.select(selectSelectedRestaurantId),
        this.store.select(selectCurrentDashboardType)
      ),
      switchMap(([{ order }, hotelId, restaurantId, dashboardType]) => {
        if (hotelId && restaurantId) {
          // Refresh orders after a short delay to ensure server has processed the update
          // Use the current dashboard type to ensure we refresh the correct endpoint
          return timer(500).pipe(
            map(() => KitchenActions.refreshOrders({
              hotelId,
              restaurantId,
              dashboardType: dashboardType || 'kitchen'
            }))
          );
        }
        return EMPTY;
      })
    )
  );

  // Show Error Notifications
  showErrorNotification$ = createEffect(() =>
    this.actions$.pipe(
      ofType(
        KitchenActions.loadOrdersFailure,
        KitchenActions.updateOrderStatusFailure,
        KitchenActions.loadRestaurantsFailure,
        KitchenActions.setError
      ),
      map(({ error }) => {
        this.notificationService.error(error);
        return EMPTY;
      })
    ),
    { dispatch: false }
  );

  // Restaurant Effects
  loadRestaurants$ = createEffect(() =>
    this.actions$.pipe(
      ofType(KitchenActions.loadRestaurants),
      switchMap(({ hotelId }) =>
        this.restaurantService.apiHotelsHotelIdRestaurantsGet({ hotelId }).pipe(
          map(response => {
            return KitchenActions.loadRestaurantsSuccess({ restaurants: response as any });
          }),
          catchError(error => {
            return of(KitchenActions.loadRestaurantsFailure({
              error: error.message || 'Failed to load restaurants'
            }));
          })
        )
      )
    )
  );

  // Restaurant Selection Effect - Load Orders When Restaurant Selected
  selectRestaurant$ = createEffect(() =>
    this.actions$.pipe(
      ofType(KitchenActions.selectRestaurant),
      withLatestFrom(this.store.select(selectCurrentHotelId)),
      switchMap(([{ restaurantId }, hotelId]) => {
        if (hotelId) {
          return of(KitchenActions.loadOrders({
            hotelId,
            restaurantId,
            dashboardType: 'kitchen' // Default to kitchen, will be overridden by route data
          }));
        }
        return EMPTY;
      })
    )
  );
}
