import { createActionGroup, props, emptyProps } from '@ngrx/store';
import { 
  RestaurantResponse as Restaurant, 
  GuestRestaurantResponse as GuestRestaurant,
  CreateRestaurantRequest, 
  UpdateRestaurantRequest 
} from '../../../../api-client/models';

export const RestaurantsActions = createActionGroup({
  source: 'Restaurants',
  events: {
    // Admin Restaurant Management
    'Load Restaurants': props<{ hotelId: string }>(),
    'Load Restaurants Success': props<{ restaurants: Restaurant[] }>(),
    'Load Restaurants Failure': props<{ error: string }>(),
    
    'Select Restaurant': props<{ restaurant: Restaurant }>(),
    'Clear Selected Restaurant': emptyProps(),
    
    'Create Restaurant': props<{ hotelId: string; restaurant: CreateRestaurantRequest }>(),
    'Create Restaurant Success': props<{ restaurant: Restaurant }>(),
    'Create Restaurant Failure': props<{ error: string }>(),
    
    'Update Restaurant': props<{ hotelId: string; restaurantId: string; restaurant: UpdateRestaurantRequest }>(),
    'Update Restaurant Success': props<{ restaurant: Restaurant }>(),
    'Update Restaurant Failure': props<{ error: string }>(),
    
    'Delete Restaurant': props<{ hotelId: string; restaurantId: string }>(),
    'Delete Restaurant Success': props<{ restaurantId: string }>(),
    'Delete Restaurant Failure': props<{ error: string }>(),
    
    'Toggle Restaurant Status': props<{ hotelId: string; restaurantId: string; isActive: boolean }>(),
    'Toggle Restaurant Status Success': props<{ restaurant: Restaurant }>(),
    'Toggle Restaurant Status Failure': props<{ error: string }>(),
    
    // Guest Restaurant Discovery
    'Load Guest Restaurants': props<{ hotelId: string }>(),
    'Load Guest Restaurants Success': props<{ restaurants: GuestRestaurant[] }>(),
    'Load Guest Restaurants Failure': props<{ error: string }>(),
    
    'Select Guest Restaurant': props<{ restaurant: GuestRestaurant }>(),
    'Clear Guest Restaurant Selection': emptyProps(),
    
    'Load Guest Restaurant Details': props<{ hotelId: string; restaurantId: string }>(),
    'Load Guest Restaurant Details Success': props<{ restaurant: GuestRestaurant }>(),
    'Load Guest Restaurant Details Failure': props<{ error: string }>(),
    
    // UI State Management
    'Set Restaurant Filter': props<{ filter: string }>(),
    'Set Show Inactive Restaurants': props<{ show: boolean }>(),
    'Clear All Errors': emptyProps(),
    'Reset State': emptyProps()
  }
});