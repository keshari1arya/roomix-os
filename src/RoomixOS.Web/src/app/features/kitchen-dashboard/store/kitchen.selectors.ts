import { createFeatureSelector, createSelector } from '@ngrx/store';
import { KitchenState, KITCHEN_FEATURE_KEY } from './kitchen.state';
import { OrderStatus } from '../../../api-client/models';

export const selectKitchenState = createFeatureSelector<KitchenState>(KITCHEN_FEATURE_KEY);

// Basic selectors
export const selectKitchenOrders = createSelector(
  selectKitchenState,
  (state) => state.orders
);

export const selectKitchenLoading = createSelector(
  selectKitchenState,
  (state) => state.loading
);

export const selectKitchenError = createSelector(
  selectKitchenState,
  (state) => state.error
);

export const selectSelectedOrder = createSelector(
  selectKitchenState,
  (state) => state.selectedOrder
);

export const selectUpdatingOrderId = createSelector(
  selectKitchenState,
  (state) => state.updatingOrderId
);

export const selectLastRefresh = createSelector(
  selectKitchenState,
  (state) => state.lastRefresh
);

export const selectAutoRefreshEnabled = createSelector(
  selectKitchenState,
  (state) => state.autoRefreshEnabled
);

export const selectSelectedStatus = createSelector(
  selectKitchenState,
  (state) => state.selectedStatus
);

// Computed selectors
export const selectFilteredOrders = createSelector(
  selectKitchenOrders,
  selectSelectedStatus,
  (orders, selectedStatus) => {
    // Filter out rejected and cancelled orders (keep delivered orders as they may be visible in delivery dashboard)
    const activeOrders = orders.filter(order => 
      order.status !== OrderStatus.$8 && // Rejected
      order.status !== OrderStatus.$9    // Cancelled
    );
    
    if (!selectedStatus) {
      return activeOrders;
    }
    return activeOrders.filter(order => order.status === selectedStatus);
  }
);

export const selectOrdersByStatus = createSelector(
  selectKitchenOrders,
  (orders) => {
    const grouped = {
      [OrderStatus.$1]: orders.filter(o => o.status === OrderStatus.$1),
      [OrderStatus.$2]: orders.filter(o => o.status === OrderStatus.$2),
      [OrderStatus.$3]: orders.filter(o => o.status === OrderStatus.$3),
      [OrderStatus.$4]: orders.filter(o => o.status === OrderStatus.$4),
      [OrderStatus.$5]: orders.filter(o => o.status === OrderStatus.$5)
    };
    return grouped;
  }
);

export const selectActiveOrdersCount = createSelector(
  selectKitchenOrders,
  (orders) => orders.filter(o => 
    o.status !== OrderStatus.$7 && 
    o.status !== OrderStatus.$8 &&
    o.status !== OrderStatus.$9
  ).length
);

export const selectPendingOrdersCount = createSelector(
  selectKitchenOrders,
  (orders) => orders.filter(o => o.status === OrderStatus.$1).length
);

export const selectOrderById = (orderId: string) => createSelector(
  selectKitchenOrders,
  (orders) => orders.find(order => order.id === orderId) || null
);

export const selectIsOrderUpdating = (orderId: string) => createSelector(
  selectUpdatingOrderId,
  (updatingOrderId) => updatingOrderId === orderId
);

// Restaurant selectors
export const selectKitchenRestaurants = createSelector(
  selectKitchenState,
  (state) => state.restaurants
);

export const selectSelectedRestaurantId = createSelector(
  selectKitchenState,
  (state) => state.selectedRestaurantId
);

export const selectSelectedRestaurant = createSelector(
  selectKitchenRestaurants,
  selectSelectedRestaurantId,
  (restaurants, selectedId) => 
    selectedId ? restaurants.find(r => r.id === selectedId) || null : null
);

export const selectRestaurantsLoading = createSelector(
  selectKitchenState,
  (state) => state.restaurantsLoading
);

export const selectActiveRestaurants = createSelector(
  selectKitchenRestaurants,
  (restaurants) => restaurants.filter(r => r.isActive)
);

export const selectCurrentDashboardType = createSelector(
  selectKitchenState,
  (state) => state.currentDashboardType || 'kitchen'
);
