import { ProfileDetailsResponse } from 'src/app/api-client/models';

export interface ProfileState {
    profile: ProfileDetailsResponse | null;
    isLoading: boolean;
    error: string | null;
}

export const initialState: ProfileState = {
    profile: null,
    isLoading: false,
    error: null
};