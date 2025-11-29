import { createReducer, on } from '@ngrx/store';
import * as ProfileActions from './profile.actions';
import { initialState } from './profile.state';

export const profileReducer = createReducer(
    initialState,
    on(ProfileActions.loadProfile, (state) => ({
        ...state,
        isLoading: true,
        error: null
    })),
    on(ProfileActions.loadProfileSuccess, (state, { profile }) => ({
        ...state,
        profile,
        isLoading: false,
        error: null
    })),
    on(ProfileActions.loadProfileFailure, (state, { error }) => ({
        ...state,
        isLoading: false,
        error
    })),

    // Update Profile
    on(ProfileActions.updateProfile, (state) => ({
        ...state,
        isLoading: true,
        error: null
    })),
    on(ProfileActions.updateProfileSuccess, (state, { profile }) => ({
        ...state,
        profile,
        isLoading: false,
        error: null
    })),
    on(ProfileActions.updateProfileFailure, (state, { error }) => ({
        ...state,
        isLoading: false,
        error
    }))
);