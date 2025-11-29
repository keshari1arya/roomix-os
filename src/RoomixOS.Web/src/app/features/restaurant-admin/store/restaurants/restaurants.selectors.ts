import { createFeatureSelector, createSelector } from '@ngrx/store';
import { RestaurantsState, RESTAURANTS_FEATURE_KEY } from './restaurants.models';

// Feature selector
export const selectRestaurantsState = createFeatureSelector<RestaurantsState>(RESTAURANTS_FEATURE_KEY);

// Admin Restaurant Selectors
export const selectAllRestaurants = createSelector(
  selectRestaurantsState,
  (state) => state.restaurants
);

export const selectRestaurantsById = createSelector(
  selectRestaurantsState,
  (state) => state.restaurantsById
);

export const selectSelectedRestaurant = createSelector(
  selectRestaurantsState,
  (state) => state.selectedRestaurant
);

export const selectRestaurantsLoading = createSelector(
  selectRestaurantsState,
  (state) => state.adminLoading
);

export const selectRestaurantsError = createSelector(
  selectRestaurantsState,
  (state) => state.adminError
);

export const selectActiveRestaurants = createSelector(
  selectAllRestaurants,
  (restaurants) => restaurants.filter(restaurant => restaurant.isActive)
);

export const selectInactiveRestaurants = createSelector(
  selectAllRestaurants,
  (restaurants) => restaurants.filter(restaurant => !restaurant.isActive)
);

// Guest Restaurant Selectors
export const selectGuestRestaurants = createSelector(
  selectRestaurantsState,
  (state) => state.guestRestaurants
);

export const selectGuestRestaurantsById = createSelector(
  selectRestaurantsState,
  (state) => state.guestRestaurantsById
);

export const selectSelectedGuestRestaurant = createSelector(
  selectRestaurantsState,
  (state) => state.selectedGuestRestaurant
);

export const selectGuestRestaurantsLoading = createSelector(
  selectRestaurantsState,
  (state) => state.guestLoading
);

export const selectGuestRestaurantsError = createSelector(
  selectRestaurantsState,
  (state) => state.guestError
);

export const selectOpenGuestRestaurants = createSelector(
  selectGuestRestaurants,
  (restaurants) => restaurants.filter(restaurant => restaurant.isOpenNow)
);

// UI State Selectors
export const selectRestaurantFilter = createSelector(
  selectRestaurantsState,
  (state) => state.restaurantFilter
);

export const selectShowInactiveRestaurants = createSelector(
  selectRestaurantsState,
  (state) => state.showInactiveRestaurants
);

export const selectLastLoadedHotelId = createSelector(
  selectRestaurantsState,
  (state) => state.lastLoadedHotelId
);

// Filtered Restaurant Selectors
export const selectFilteredRestaurants = createSelector(
  selectAllRestaurants,
  selectRestaurantFilter,
  selectShowInactiveRestaurants,
  (restaurants, filter, showInactive) => {
    let filtered = restaurants;

    // Filter by search term
    if (filter.trim()) {
      const searchTerm = filter.toLowerCase().trim();
      filtered = filtered.filter(restaurant =>
        restaurant.name?.toLowerCase().includes(searchTerm) ||
        restaurant.code?.toLowerCase().includes(searchTerm) ||
        restaurant.location?.toLowerCase().includes(searchTerm) ||
        restaurant.description?.toLowerCase().includes(searchTerm)
      );
    }

    // Filter by active status
    if (!showInactive) {
      filtered = filtered.filter(restaurant => restaurant.isActive);
    }

    return filtered;
  }
);

export const selectFilteredGuestRestaurants = createSelector(
  selectGuestRestaurants,
  selectRestaurantFilter,
  (restaurants, filter) => {
    if (!filter.trim()) {
      return restaurants;
    }

    const searchTerm = filter.toLowerCase().trim();
    return restaurants.filter(restaurant =>
      restaurant.name?.toLowerCase().includes(searchTerm) ||
      restaurant.code?.toLowerCase().includes(searchTerm) ||
      restaurant.location?.toLowerCase().includes(searchTerm) ||
      restaurant.description?.toLowerCase().includes(searchTerm) ||
      restaurant.cuisineLabel?.toLowerCase().includes(searchTerm) ||
      restaurant.typeLabel?.toLowerCase().includes(searchTerm)
    );
  }
);

// Statistics Selectors
export const selectRestaurantStats = createSelector(
  selectAllRestaurants,
  (restaurants) => ({
    total: restaurants.length,
    active: restaurants.filter(r => r.isActive).length,
    inactive: restaurants.filter(r => !r.isActive).length,
    open: restaurants.filter(r => r.isOpenNow).length,
    closed: restaurants.filter(r => !r.isOpenNow).length
  })
);

export const selectGuestRestaurantStats = createSelector(
  selectGuestRestaurants,
  (restaurants) => ({
    total: restaurants.length,
    open: restaurants.filter(r => r.isOpenNow).length,
    closed: restaurants.filter(r => !r.isOpenNow).length,
    withMenus: restaurants.filter(r => r.menuCount && r.menuCount > 0).length
  })
);

// Restaurant by ID Selectors
export const selectRestaurantById = (restaurantId: string) =>
  createSelector(
    selectRestaurantsById,
    (restaurantsById) => restaurantsById[restaurantId] || null
  );

export const selectGuestRestaurantById = (restaurantId: string) =>
  createSelector(
    selectGuestRestaurantsById,
    (restaurantsById) => restaurantsById[restaurantId] || null
  );

// Loading State Selectors
export const selectAnyLoading = createSelector(
  selectRestaurantsLoading,
  selectGuestRestaurantsLoading,
  (adminLoading, guestLoading) => adminLoading || guestLoading
);

export const selectAnyError = createSelector(
  selectRestaurantsError,
  selectGuestRestaurantsError,
  (adminError, guestError) => adminError || guestError
);

// Feature availability selectors (for components to check if data is loaded)
export const selectRestaurantsLoaded = createSelector(
  selectAllRestaurants,
  selectRestaurantsLoading,
  (restaurants, loading) => restaurants.length > 0 && !loading
);

export const selectGuestRestaurantsLoaded = createSelector(
  selectGuestRestaurants,
  selectGuestRestaurantsLoading,
  (restaurants, loading) => restaurants.length > 0 && !loading
);