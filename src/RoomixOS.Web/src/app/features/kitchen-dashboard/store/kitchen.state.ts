import { KitchenOrderResponse, OrderStatus } from '../../../api-client/models';
import { Restaurant } from '../../../core/models/restaurant.models';

export const KITCHEN_FEATURE_KEY = 'kitchen';

export interface KitchenState {
  orders: KitchenOrderResponse[];
  selectedOrder: KitchenOrderResponse | null;
  restaurants: Restaurant[];
  selectedRestaurantId: string | null;
  restaurantsLoading: boolean;
  loading: boolean;
  updatingOrderId: string | null;
  error: string | null;
  lastRefresh: Date | null;
  autoRefreshEnabled: boolean;
  selectedStatus: OrderStatus | null;
  currentDashboardType: 'kitchen' | 'delivery' | null; // Track current dashboard type
}

export const initialKitchenState: KitchenState = {
  orders: [],
  selectedOrder: null,
  restaurants: [],
  selectedRestaurantId: null,
  restaurantsLoading: false,
  loading: false,
  updatingOrderId: null,
  error: null,
  lastRefresh: null,
  autoRefreshEnabled: true,
  selectedStatus: null,
  currentDashboardType: null
};
