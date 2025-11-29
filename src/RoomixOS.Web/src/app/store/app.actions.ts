import { createAction, props } from '@ngrx/store';
import { UserPreferencesResponse, UpdateUserPreferencesRequest, SetDefaultHotelIdRequest, HotelResponse } from '../api-client/models';

// App Initialization
export const initializeApp = createAction(
  '[App] Initialize App'
);

export const initializeAppSuccess = createAction(
  '[App] Initialize App Success'
);

export const initializeAppFailure = createAction(
  '[App] Initialize App Failure',
  props<{ error: any }>()
);

// User Preferences Actions
export const loadUserPreferences = createAction(
  '[App] Load User Preferences'
);

export const loadUserPreferencesSuccess = createAction(
  '[App] Load User Preferences Success',
  props<{ preferences: UserPreferencesResponse }>()
);

export const loadUserPreferencesFailure = createAction(
  '[App] Load User Preferences Failure',
  props<{ error: any }>()
);

export const updateUserPreferences = createAction(
  '[App] Update User Preferences',
  props<{ request: UpdateUserPreferencesRequest }>()
);

export const updateUserPreferencesSuccess = createAction(
  '[App] Update User Preferences Success',
  props<{ preferences: UserPreferencesResponse }>()
);

export const updateUserPreferencesFailure = createAction(
  '[App] Update User Preferences Failure',
  props<{ error: any }>()
);

export const setDefaultHotel = createAction(
  '[App] Set Default Hotel',
  props<{ request: SetDefaultHotelIdRequest }>()
);

export const setDefaultHotelSuccess = createAction(
  '[App] Set Default Hotel Success',
  props<{ preferences: UserPreferencesResponse }>()
);

export const setDefaultHotelFailure = createAction(
  '[App] Set Default Hotel Failure',
  props<{ error: any }>()
);

// Hotel List Actions
export const loadHotels = createAction(
  '[App] Load Hotels'
);

export const loadHotelsSuccess = createAction(
  '[App] Load Hotels Success',
  props<{ hotels: HotelResponse[] }>()
);

export const loadHotelsFailure = createAction(
  '[App] Load Hotels Failure',
  props<{ error: any }>()
);

// Clear App State (on logout)
export const clearAppState = createAction(
  '[App] Clear App State'
);