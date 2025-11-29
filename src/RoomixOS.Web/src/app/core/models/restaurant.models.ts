// Restaurant Management Models - Re-export from API Client and add local interfaces

import { CuisineType, RestaurantType } from '../../api-client/models';

// Re-export types from generated API client
export type {
  RestaurantResponse as Restaurant,
  GuestRestaurantResponse as GuestRestaurant,
  CreateRestaurantRequest,
  UpdateRestaurantRequest
} from '../../api-client/models';

// Re-export enums as values (not types)
export { CuisineType, RestaurantType } from '../../api-client/models';

// Additional request types not in API client (if needed)
export interface RestaurantStatusToggleRequest {
  isActive: boolean;
}

// Helper functions for working with enums
export function getCuisineTypeDisplayName(type: CuisineType): string {
  const displayNames: Record<CuisineType, string> = {
    1: 'International',
    2: 'Chinese', 
    3: 'Continental',
    4: 'Indian',
    5: 'Italian',
    6: 'Japanese',
    7: 'Mexican',
    8: 'Mediterranean',
    9: 'Thai',
    10: 'French',
    11: 'American'
  };
  
  return displayNames[type] || `Cuisine ${type}`;
}

export function getRestaurantTypeDisplayName(type: RestaurantType): string {
  const displayNames: Record<RestaurantType, string> = {
    1: 'Main Dining',
    2: 'Specialty',
    3: 'Room Service',
    4: 'Bar & Lounge',
    5: 'Café',
    6: 'Buffet'
  };
  
  return displayNames[type] || `Type ${type}`;
}

export function getCuisineTypeIcon(type: CuisineType): string {
  const icons: Record<CuisineType, string> = {
    1: 'public',           // International
    2: 'ramen_dining',     // Chinese
    3: 'restaurant',       // Continental
    4: 'local_dining',     // Indian
    5: 'local_pizza',      // Italian
    6: 'set_meal',         // Japanese
    7: 'restaurant_menu',  // Mexican
    8: 'sailing',          // Mediterranean
    9: 'rice_bowl',        // Thai
    10: 'bakery_dining',   // French
    11: 'fastfood'         // American
  };
  
  return icons[type] || 'restaurant';
}

export function getRestaurantTypeIcon(type: RestaurantType): string {
  const icons: Record<RestaurantType, string> = {
    1: 'restaurant',       // Main Dining
    2: 'star',            // Specialty
    3: 'room_service',    // Room Service
    4: 'local_bar',       // Bar & Lounge
    5: 'local_cafe',      // Café
    6: 'brunch_dining'    // Buffet
  };
  
  return icons[type] || 'restaurant';
}

export function getRestaurantStatusColor(isActive: boolean, isOpenNow: boolean): string {
  if (!isActive) return 'warn';
  if (isOpenNow) return 'primary';
  return 'accent';
}

export function getRestaurantStatusText(isActive: boolean, isOpenNow: boolean): string {
  if (!isActive) return 'Inactive';
  if (isOpenNow) return 'Open';
  return 'Closed';
}

// Helper function to format operating hours
export function formatOperatingHours(openingTime?: string | null, closingTime?: string | null): string {
  if (!openingTime || !closingTime) return '24 Hours';
  return `${openingTime} - ${closingTime}`;
}

// Helper function to get all cuisine types for filters
export function getAllCuisineTypes(): Array<{ value: CuisineType; label: string; icon: string }> {
  return [
    { value: 1, label: getCuisineTypeDisplayName(1), icon: getCuisineTypeIcon(1) },
    { value: 2, label: getCuisineTypeDisplayName(2), icon: getCuisineTypeIcon(2) },
    { value: 3, label: getCuisineTypeDisplayName(3), icon: getCuisineTypeIcon(3) },
    { value: 4, label: getCuisineTypeDisplayName(4), icon: getCuisineTypeIcon(4) },
    { value: 5, label: getCuisineTypeDisplayName(5), icon: getCuisineTypeIcon(5) },
    { value: 6, label: getCuisineTypeDisplayName(6), icon: getCuisineTypeIcon(6) },
    { value: 7, label: getCuisineTypeDisplayName(7), icon: getCuisineTypeIcon(7) },
    { value: 8, label: getCuisineTypeDisplayName(8), icon: getCuisineTypeIcon(8) },
    { value: 9, label: getCuisineTypeDisplayName(9), icon: getCuisineTypeIcon(9) },
    { value: 10, label: getCuisineTypeDisplayName(10), icon: getCuisineTypeIcon(10) },
    { value: 11, label: getCuisineTypeDisplayName(11), icon: getCuisineTypeIcon(11) }
  ];
}

// Helper function to get all restaurant types
export function getAllRestaurantTypes(): Array<{ value: RestaurantType; label: string; icon: string }> {
  return [
    { value: 1, label: getRestaurantTypeDisplayName(1), icon: getRestaurantTypeIcon(1) },
    { value: 2, label: getRestaurantTypeDisplayName(2), icon: getRestaurantTypeIcon(2) },
    { value: 3, label: getRestaurantTypeDisplayName(3), icon: getRestaurantTypeIcon(3) },
    { value: 4, label: getRestaurantTypeDisplayName(4), icon: getRestaurantTypeIcon(4) },
    { value: 5, label: getRestaurantTypeDisplayName(5), icon: getRestaurantTypeIcon(5) },
    { value: 6, label: getRestaurantTypeDisplayName(6), icon: getRestaurantTypeIcon(6) }
  ];
}