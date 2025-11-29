import { createFeatureSelector, createSelector } from '@ngrx/store';
import { AppState } from './app.reducer';

// Feature selector
export const selectAppState = createFeatureSelector<AppState>('app');

// App Initialization Selectors
export const selectIsAppInitialized = createSelector(
  selectAppState,
  (state: AppState) => state.isInitialized
);

export const selectInitializationError = createSelector(
  selectAppState,
  (state: AppState) => state.initializationError
);

// User Preferences Selectors
export const selectUserPreferences = createSelector(
  selectAppState,
  (state: AppState) => state.userPreferences
);

export const selectUserPreferencesLoading = createSelector(
  selectAppState,
  (state: AppState) => state.userPreferencesLoading
);

export const selectUserPreferencesError = createSelector(
  selectAppState,
  (state: AppState) => state.userPreferencesError
);

export const selectDefaultHotelId = createSelector(
  selectUserPreferences,
  (preferences) => preferences?.defaultHotelId || null
);

export const selectUserLanguage = createSelector(
  selectUserPreferences,
  (preferences) => preferences?.language || 'en'
);

export const selectUserTheme = createSelector(
  selectUserPreferences,
  (preferences) => preferences?.theme || 'light'
);

export const selectUserTimezone = createSelector(
  selectUserPreferences,
  (preferences) => 'UTC' // TODO: Add timezone to user preferences if needed
);

// Hotels Selectors
export const selectHotels = createSelector(
  selectAppState,
  (state: AppState) => state.hotels
);

export const selectHotelsLoading = createSelector(
  selectAppState,
  (state: AppState) => state.hotelsLoading
);

export const selectHotelsError = createSelector(
  selectAppState,
  (state: AppState) => state.hotelsError
);

// Current Hotel Context Selectors
export const selectCurrentHotel = createSelector(
  selectAppState,
  (state: AppState) => state.currentHotel
);

export const selectCurrentHotelId = createSelector(
  selectCurrentHotel,
  (hotel) => hotel?.id || null
);

export const selectCurrentHotelName = createSelector(
  selectCurrentHotel,
  (hotel) => hotel?.name || ''
);

// Derived Selectors
export const selectDefaultHotel = createSelector(
  selectHotels,
  selectDefaultHotelId,
  (hotels, defaultHotelId) => 
    defaultHotelId ? hotels.find(hotel => hotel.id === defaultHotelId) || null : null
);

export const selectHotelById = (hotelId: string) => createSelector(
  selectHotels,
  (hotels) => hotels.find(hotel => hotel.id === hotelId) || null
);

export const selectHotelOptions = createSelector(
  selectHotels,
  (hotels) => hotels.map(hotel => ({
    value: hotel.id,
    label: hotel.name,
    hotel: hotel
  }))
);

// Combined Status Selectors
export const selectAppLoadingState = createSelector(
  selectUserPreferencesLoading,
  selectHotelsLoading,
  (userPreferencesLoading, hotelsLoading) => ({
    isLoading: userPreferencesLoading || hotelsLoading,
    userPreferencesLoading,
    hotelsLoading
  })
);

export const selectAppErrorState = createSelector(
  selectInitializationError,
  selectUserPreferencesError,
  selectHotelsError,
  (initError, preferencesError, hotelsError) => ({
    hasError: !!(initError || preferencesError || hotelsError),
    initializationError: initError,
    userPreferencesError: preferencesError,
    hotelsError: hotelsError,
    firstError: initError || preferencesError || hotelsError
  })
);

// App Readiness Selector
export const selectAppReadiness = createSelector(
  selectIsAppInitialized,
  selectUserPreferences,
  selectHotels,
  selectAppErrorState,
  (isInitialized, preferences, hotels, errorState) => ({
    isReady: isInitialized && !errorState.hasError && !!preferences && hotels.length > 0,
    isInitialized,
    hasPreferences: !!preferences,
    hasHotels: hotels.length > 0,
    hasErrors: errorState.hasError,
    errorState
  })
);

// Selector to check if tenant has hotels
export const selectHasHotels = createSelector(
  selectHotels,
  (hotels) => hotels.length > 0
);