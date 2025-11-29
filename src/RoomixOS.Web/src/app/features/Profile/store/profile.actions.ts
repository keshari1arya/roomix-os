import { createAction, props } from '@ngrx/store';
import { ProfileDetailsRequest, ProfileDetailsResponse } from 'src/app/api-client/models';

export const loadProfile = createAction(
    '[Profile] Load Profile'
);

export const loadProfileSuccess = createAction(
    '[Profile] Load Profile Success',
    props<{profile: ProfileDetailsResponse}>()
);

export const loadProfileFailure = createAction(
    '[Profile] Load Profile Failure',
    props<{error: string}>()
);

export const updateProfile = createAction(
    '[Profile] Update Profile',
    props<{profile: ProfileDetailsRequest}>()
);

export const updateProfileSuccess = createAction(
    '[Profile] Update Profile Success',
    props<{profile: ProfileDetailsResponse}>()
);

export const updateProfileFailure = createAction(
    '[Profile] Update Profile Failure',
    props<{error: string}>()
);