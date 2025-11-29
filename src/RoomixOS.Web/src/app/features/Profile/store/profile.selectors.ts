import { createSelector } from '@ngrx/store';
import { AppState } from '../../../store/app.state';
import { ProfileState } from './profile.state';

export const selectProfileState = (state: AppState) => state.profile;

export const selectProfile = createSelector(
    selectProfileState,
    (profileState: ProfileState) => profileState.profile
);

export const selectProfileLoading = createSelector(
    selectProfileState,
    (profileState: ProfileState) => profileState.isLoading
);

export const selectProfileError = createSelector(
    selectProfileState,
    (profileState: ProfileState) => profileState.error
);