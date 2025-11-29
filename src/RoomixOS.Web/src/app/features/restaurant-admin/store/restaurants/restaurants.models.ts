import { 
  RestaurantResponse as Restaurant, 
  GuestRestaurantResponse as GuestRestaurant 
} from '../../../../api-client/models';

export interface RestaurantsState {
  // Admin State
  restaurants: Restaurant[];
  restaurantsById: Record<string, Restaurant>;
  selectedRestaurant: Restaurant | null;
  adminLoading: boolean;
  adminError: string | null;
  
  // Guest State  
  guestRestaurants: GuestRestaurant[];
  guestRestaurantsById: Record<string, GuestRestaurant>;
  selectedGuestRestaurant: GuestRestaurant | null;
  guestLoading: boolean;
  guestError: string | null;
  
  // UI State
  restaurantFilter: string;
  showInactiveRestaurants: boolean;
  
  // Context
  lastLoadedHotelId: string | null;
}

export const RESTAURANTS_FEATURE_KEY = 'restaurants';

export const initialRestaurantsState: RestaurantsState = {
  // Admin State
  restaurants: [],
  restaurantsById: {},
  selectedRestaurant: null,
  adminLoading: false,
  adminError: null,
  
  // Guest State
  guestRestaurants: [],
  guestRestaurantsById: {},
  selectedGuestRestaurant: null,
  guestLoading: false,
  guestError: null,
  
  // UI State
  restaurantFilter: '',
  showInactiveRestaurants: false,
  
  // Context
  lastLoadedHotelId: null
};