import { createReducer, on } from '@ngrx/store';
import { UserPreferencesResponse, HotelResponse } from '../api-client/models';
import * as AppActions from './app.actions';

export interface AppState {
  // Initialization
  isInitialized: boolean;
  initializationError: string | null;

  // User Preferences
  userPreferences: UserPreferencesResponse | null;
  userPreferencesLoading: boolean;
  userPreferencesError: string | null;

  // Hotels
  hotels: HotelResponse[];
  hotelsLoading: boolean;
  hotelsError: string | null;

  // Current Hotel Context
  currentHotel: HotelResponse | null;
}

export const initialAppState: AppState = {
  isInitialized: false,
  initializationError: null,

  userPreferences: null,
  userPreferencesLoading: false,
  userPreferencesError: null,

  hotels: [],
  hotelsLoading: false,
  hotelsError: null,

  currentHotel: null,
};

export const appReducer = createReducer(
  initialAppState,

  // App Initialization
  on(AppActions.initializeApp, (state) => ({
    ...state,
    isInitialized: false,
    initializationError: null,
  })),

  on(AppActions.initializeAppSuccess, (state) => ({
    ...state,
    isInitialized: true,
    initializationError: null,
  })),

  on(AppActions.initializeAppFailure, (state, { error }) => ({
    ...state,
    isInitialized: false,
    initializationError: error?.message || 'App initialization failed',
  })),

  // User Preferences
  on(AppActions.loadUserPreferences, (state) => ({
    ...state,
    userPreferencesLoading: true,
    userPreferencesError: null,
  })),

  on(AppActions.loadUserPreferencesSuccess, (state, { preferences }) => ({
    ...state,
    userPreferences: preferences,
    userPreferencesLoading: false,
    userPreferencesError: null,
  })),

  on(AppActions.loadUserPreferencesFailure, (state, { error }) => ({
    ...state,
    userPreferencesLoading: false,
    userPreferencesError: error?.message || 'Failed to load user preferences',
  })),

  on(AppActions.updateUserPreferences, (state) => ({
    ...state,
    userPreferencesLoading: true,
    userPreferencesError: null,
  })),

  on(AppActions.updateUserPreferencesSuccess, (state, { preferences }) => ({
    ...state,
    userPreferences: preferences,
    userPreferencesLoading: false,
    userPreferencesError: null,
  })),

  on(AppActions.updateUserPreferencesFailure, (state, { error }) => ({
    ...state,
    userPreferencesLoading: false,
    userPreferencesError: error?.message || 'Failed to update user preferences',
  })),

  on(AppActions.setDefaultHotel, (state) => ({
    ...state,
    userPreferencesLoading: true,
    userPreferencesError: null,
  })),

  on(AppActions.setDefaultHotelSuccess, (state, { preferences }) => ({
    ...state,
    userPreferences: preferences,
    userPreferencesLoading: false,
    userPreferencesError: null,
    // Also update current hotel if it matches the default hotel
    currentHotel: state.hotels.find(h => h.id === preferences.defaultHotelId) || state.currentHotel,
  })),

  on(AppActions.setDefaultHotelFailure, (state, { error }) => ({
    ...state,
    userPreferencesLoading: false,
    userPreferencesError: error?.message || 'Failed to set default hotel',
  })),

  // Hotels
  on(AppActions.loadHotels, (state) => ({
    ...state,
    hotelsLoading: true,
    hotelsError: null,
  })),

  on(AppActions.loadHotelsSuccess, (state, { hotels }) => ({
    ...state,
    hotels,
    hotelsLoading: false,
    hotelsError: null,
    // Set current hotel to default if preferences are available and current hotel is not set
    currentHotel: !state.currentHotel && state.userPreferences?.defaultHotelId
      ? hotels.find(h => h.id === state.userPreferences!.defaultHotelId) || null
      : state.currentHotel,
  })),

  on(AppActions.loadHotelsFailure, (state, { error }) => ({
    ...state,
    hotelsLoading: false,
    hotelsError: error?.message || 'Failed to load hotels',
  })),

  // Hotel Context
  on(AppActions.setDefaultHotel, (state, { request }) => ({
    ...state,
    currentHotel: state.hotels.find(h => h.id === request.defaultHotelId) || null,
  })),

  // Clear App State
  on(AppActions.clearAppState, () => ({
    ...initialAppState,
  })),
);