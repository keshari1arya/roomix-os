import { createReducer, on } from '@ngrx/store';
import { RestaurantsActions } from './restaurants.actions';
import { initialRestaurantsState, RestaurantsState } from './restaurants.models';

export const restaurantsReducer = createReducer(
  initialRestaurantsState,

  // Admin Restaurant Management
  on(RestaurantsActions.loadRestaurants, (state, { hotelId }) => ({
    ...state,
    adminLoading: true,
    adminError: null,
    lastLoadedHotelId: hotelId
  })),

  on(RestaurantsActions.loadRestaurantsSuccess, (state, { restaurants }) => {
    const restaurantsById = restaurants.reduce((acc, restaurant) => {
      if (restaurant.id) {
        acc[restaurant.id] = restaurant;
      }
      return acc;
    }, {} as Record<string, typeof restaurants[0]>);

    return {
      ...state,
      restaurants,
      restaurantsById,
      adminLoading: false,
      adminError: null
    };
  }),

  on(RestaurantsActions.loadRestaurantsFailure, (state, { error }) => ({
    ...state,
    adminLoading: false,
    adminError: error
  })),

  on(RestaurantsActions.selectRestaurant, (state, { restaurant }) => ({
    ...state,
    selectedRestaurant: restaurant
  })),

  on(RestaurantsActions.clearSelectedRestaurant, (state) => ({
    ...state,
    selectedRestaurant: null
  })),

  // Create Restaurant
  on(RestaurantsActions.createRestaurant, (state) => ({
    ...state,
    adminLoading: true,
    adminError: null
  })),

  on(RestaurantsActions.createRestaurantSuccess, (state, { restaurant }) => {
    const updatedRestaurants = [...state.restaurants, restaurant];
    const updatedRestaurantsById = {
      ...state.restaurantsById,
      ...(restaurant.id && { [restaurant.id]: restaurant })
    };

    return {
      ...state,
      restaurants: updatedRestaurants,
      restaurantsById: updatedRestaurantsById,
      adminLoading: false,
      adminError: null
    };
  }),

  on(RestaurantsActions.createRestaurantFailure, (state, { error }) => ({
    ...state,
    adminLoading: false,
    adminError: error
  })),

  // Update Restaurant
  on(RestaurantsActions.updateRestaurant, (state) => ({
    ...state,
    adminLoading: true,
    adminError: null
  })),

  on(RestaurantsActions.updateRestaurantSuccess, (state, { restaurant }) => {
    const updatedRestaurants = state.restaurants.map(r => 
      r.id === restaurant.id ? restaurant : r
    );
    const updatedRestaurantsById = {
      ...state.restaurantsById,
      ...(restaurant.id && { [restaurant.id]: restaurant })
    };

    return {
      ...state,
      restaurants: updatedRestaurants,
      restaurantsById: updatedRestaurantsById,
      selectedRestaurant: state.selectedRestaurant?.id === restaurant.id ? restaurant : state.selectedRestaurant,
      adminLoading: false,
      adminError: null
    };
  }),

  on(RestaurantsActions.updateRestaurantFailure, (state, { error }) => ({
    ...state,
    adminLoading: false,
    adminError: error
  })),

  // Delete Restaurant
  on(RestaurantsActions.deleteRestaurant, (state) => ({
    ...state,
    adminLoading: true,
    adminError: null
  })),

  on(RestaurantsActions.deleteRestaurantSuccess, (state, { restaurantId }) => {
    const updatedRestaurants = state.restaurants.filter(r => r.id !== restaurantId);
    const { [restaurantId]: deleted, ...updatedRestaurantsById } = state.restaurantsById;

    return {
      ...state,
      restaurants: updatedRestaurants,
      restaurantsById: updatedRestaurantsById,
      selectedRestaurant: state.selectedRestaurant?.id === restaurantId ? null : state.selectedRestaurant,
      adminLoading: false,
      adminError: null
    };
  }),

  on(RestaurantsActions.deleteRestaurantFailure, (state, { error }) => ({
    ...state,
    adminLoading: false,
    adminError: error
  })),

  // Toggle Restaurant Status
  on(RestaurantsActions.toggleRestaurantStatus, (state) => ({
    ...state,
    adminLoading: true,
    adminError: null
  })),

  on(RestaurantsActions.toggleRestaurantStatusSuccess, (state, { restaurant }) => {
    const updatedRestaurants = state.restaurants.map(r => 
      r.id === restaurant.id ? restaurant : r
    );
    const updatedRestaurantsById = {
      ...state.restaurantsById,
      ...(restaurant.id && { [restaurant.id]: restaurant })
    };

    return {
      ...state,
      restaurants: updatedRestaurants,
      restaurantsById: updatedRestaurantsById,
      selectedRestaurant: state.selectedRestaurant?.id === restaurant.id ? restaurant : state.selectedRestaurant,
      adminLoading: false,
      adminError: null
    };
  }),

  on(RestaurantsActions.toggleRestaurantStatusFailure, (state, { error }) => ({
    ...state,
    adminLoading: false,
    adminError: error
  })),

  // Guest Restaurant Discovery
  on(RestaurantsActions.loadGuestRestaurants, (state, { hotelId }) => ({
    ...state,
    guestLoading: true,
    guestError: null,
    lastLoadedHotelId: hotelId
  })),

  on(RestaurantsActions.loadGuestRestaurantsSuccess, (state, { restaurants }) => {
    const guestRestaurantsById = restaurants.reduce((acc, restaurant) => {
      if (restaurant.restaurantId) {
        acc[restaurant.restaurantId] = restaurant;
      }
      return acc;
    }, {} as Record<string, typeof restaurants[0]>);

    return {
      ...state,
      guestRestaurants: restaurants,
      guestRestaurantsById,
      guestLoading: false,
      guestError: null
    };
  }),

  on(RestaurantsActions.loadGuestRestaurantsFailure, (state, { error }) => ({
    ...state,
    guestLoading: false,
    guestError: error
  })),

  on(RestaurantsActions.selectGuestRestaurant, (state, { restaurant }) => ({
    ...state,
    selectedGuestRestaurant: restaurant
  })),

  on(RestaurantsActions.clearGuestRestaurantSelection, (state) => ({
    ...state,
    selectedGuestRestaurant: null
  })),

  // Load Guest Restaurant Details
  on(RestaurantsActions.loadGuestRestaurantDetails, (state) => ({
    ...state,
    guestLoading: true,
    guestError: null
  })),

  on(RestaurantsActions.loadGuestRestaurantDetailsSuccess, (state, { restaurant }) => {
    const updatedGuestRestaurantsById = {
      ...state.guestRestaurantsById,
      ...(restaurant.restaurantId && { [restaurant.restaurantId]: restaurant })
    };

    return {
      ...state,
      guestRestaurantsById: updatedGuestRestaurantsById,
      selectedGuestRestaurant: restaurant,
      guestLoading: false,
      guestError: null
    };
  }),

  on(RestaurantsActions.loadGuestRestaurantDetailsFailure, (state, { error }) => ({
    ...state,
    guestLoading: false,
    guestError: error
  })),

  // UI State Management
  on(RestaurantsActions.setRestaurantFilter, (state, { filter }) => ({
    ...state,
    restaurantFilter: filter
  })),

  on(RestaurantsActions.setShowInactiveRestaurants, (state, { show }) => ({
    ...state,
    showInactiveRestaurants: show
  })),

  on(RestaurantsActions.clearAllErrors, (state) => ({
    ...state,
    adminError: null,
    guestError: null
  })),

  on(RestaurantsActions.resetState, () => initialRestaurantsState)
);