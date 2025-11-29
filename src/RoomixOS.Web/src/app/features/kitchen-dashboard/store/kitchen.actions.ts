import { createAction, props } from '@ngrx/store';
import { KitchenOrderResponse, OrderStatus } from '../../../api-client/models';
import { Restaurant } from '../../../core/models/restaurant.models';

export const loadOrders = createAction(
  '[Kitchen] Load Orders',
  props<{ hotelId: string; restaurantId: string; dashboardType?: string; status?: OrderStatus }>()
);

export const loadOrdersSuccess = createAction(
  '[Kitchen] Load Orders Success',
  props<{ orders: KitchenOrderResponse[] }>()
);

export const loadOrdersFailure = createAction(
  '[Kitchen] Load Orders Failure',
  props<{ error: string }>()
);

export const refreshOrders = createAction(
  '[Kitchen] Refresh Orders',
  props<{ hotelId: string; restaurantId: string; dashboardType?: string }>()
);

export const startAutoRefresh = createAction(
  '[Kitchen] Start Auto Refresh',
  props<{ hotelId: string; restaurantId: string; dashboardType?: string }>()
);

export const stopAutoRefresh = createAction('[Kitchen] Stop Auto Refresh');

export const toggleAutoRefresh = createAction('[Kitchen] Toggle Auto Refresh');

export const selectOrder = createAction(
  '[Kitchen] Select Order',
  props<{ order: KitchenOrderResponse | null }>()
);

export const updateOrderStatus = createAction(
  '[Kitchen] Update Order Status',
  props<{
    hotelId: string;
    restaurantId: string;
    orderId: string;
    status: OrderStatus;
    reason?: string
  }>()
);

export const updateOrderStatusSuccess = createAction(
  '[Kitchen] Update Order Status Success',
  props<{ order: KitchenOrderResponse }>()
);

export const updateOrderStatusFailure = createAction(
  '[Kitchen] Update Order Status Failure',
  props<{ error: string; orderId: string }>()
);

export const setStatusFilter = createAction(
  '[Kitchen] Set Status Filter',
  props<{ status: OrderStatus | null }>()
);

export const clearFilters = createAction('[Kitchen] Clear Filters');

export const clearError = createAction('[Kitchen] Clear Error');

export const setError = createAction(
  '[Kitchen] Set Error',
  props<{ error: string }>()
);

// Restaurant Actions
export const loadRestaurants = createAction(
  '[Kitchen] Load Restaurants',
  props<{ hotelId: string }>()
);

export const loadRestaurantsSuccess = createAction(
  '[Kitchen] Load Restaurants Success',
  props<{ restaurants: Restaurant[] }>()
);

export const loadRestaurantsFailure = createAction(
  '[Kitchen] Load Restaurants Failure',
  props<{ error: string }>()
);

export const selectRestaurant = createAction(
  '[Kitchen] Select Restaurant',
  props<{ restaurantId: string }>()
);
