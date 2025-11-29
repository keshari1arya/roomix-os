import { createReducer, on } from '@ngrx/store';
import * as KitchenActions from './kitchen.actions';
import { initialKitchenState } from './kitchen.state';

export const kitchenReducer = createReducer(
  initialKitchenState,

  // Load Orders
  on(KitchenActions.loadOrders, (state, { dashboardType }) => ({
    ...state,
    loading: true,
    error: null,
    currentDashboardType: (dashboardType as 'kitchen' | 'delivery') || state.currentDashboardType || 'kitchen'
  })),

  on(KitchenActions.loadOrdersSuccess, (state, { orders }) => ({
    ...state,
    orders,
    loading: false,
    lastRefresh: new Date(),
    error: null
  })),

  on(KitchenActions.loadOrdersFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Refresh Orders
  on(KitchenActions.refreshOrders, (state, { dashboardType }) => ({
    ...state,
    loading: false, // Don't show loading for background refresh
    error: null,
    // Preserve existing orders during refresh to prevent empty state flicker
    // Orders will be replaced when loadOrdersSuccess is dispatched
    currentDashboardType: (dashboardType as 'kitchen' | 'delivery') || state.currentDashboardType || 'kitchen'
  })),

  // Auto Refresh
  on(KitchenActions.startAutoRefresh, (state) => ({
    ...state,
    autoRefreshEnabled: true // Ensure auto-refresh is enabled when starting
  })),

  on(KitchenActions.toggleAutoRefresh, (state) => ({
    ...state,
    autoRefreshEnabled: !state.autoRefreshEnabled
  })),

  on(KitchenActions.stopAutoRefresh, (state) => ({
    ...state,
    autoRefreshEnabled: false
  })),

  // Order Management
  on(KitchenActions.selectOrder, (state, { order }) => ({
    ...state,
    selectedOrder: order
  })),

  on(KitchenActions.updateOrderStatus, (state, { orderId }) => ({
    ...state,
    updatingOrderId: orderId,
    error: null
  })),

  on(KitchenActions.updateOrderStatusSuccess, (state, { order }) => ({
    ...state,
    updatingOrderId: null,
    orders: state.orders.map(o => o.id === order.id ? order : o),
    selectedOrder: state.selectedOrder?.id === order.id ? order : state.selectedOrder
  })),

  on(KitchenActions.updateOrderStatusFailure, (state, { error }) => ({
    ...state,
    updatingOrderId: null,
    error
  })),

  // Filters
  on(KitchenActions.setStatusFilter, (state, { status }) => ({
    ...state,
    selectedStatus: status
  })),

  on(KitchenActions.clearFilters, (state) => ({
    ...state,
    selectedStatus: null
  })),

  // Error Management
  on(KitchenActions.clearError, (state) => ({
    ...state,
    error: null
  })),

  on(KitchenActions.setError, (state, { error }) => ({
    ...state,
    error
  })),

  // Restaurant Actions
  on(KitchenActions.loadRestaurants, (state) => ({
    ...state,
    restaurantsLoading: true,
    error: null
  })),

  on(KitchenActions.loadRestaurantsSuccess, (state, { restaurants }) => ({
    ...state,
    restaurants,
    restaurantsLoading: false,
    error: null,
    // Auto-select first restaurant if none selected
    selectedRestaurantId: state.selectedRestaurantId || (restaurants.length > 0 ? restaurants[0].id || null : null)
  })),

  on(KitchenActions.loadRestaurantsFailure, (state, { error }) => ({
    ...state,
    restaurantsLoading: false,
    error
  })),

  on(KitchenActions.selectRestaurant, (state, { restaurantId }) => ({
    ...state,
    selectedRestaurantId: restaurantId,
    orders: [], // Clear orders when switching restaurants
    selectedOrder: null
  }))
);