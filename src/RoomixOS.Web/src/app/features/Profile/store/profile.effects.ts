import { Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { catchError, map, switchMap } from 'rxjs/operators';
import { of } from 'rxjs';
import { ProfileService } from 'src/app/api-client/services/profile.service';
import * as ProfileActions from './profile.actions';

@Injectable()
export class ProfileEffects {
    loadProfile$ = createEffect(() =>
        this.actions$.pipe(
            ofType(ProfileActions.loadProfile),
            switchMap(() =>
                this.profileService.apiProfileGet().pipe(
                    map((profile) => ProfileActions.loadProfileSuccess({ profile })),
                    catchError((error) => of(ProfileActions.loadProfileFailure({ error: error.message || 'Failed to load profile' })))
                )
            )
        )
    );

    updateProfile$ = createEffect(() =>
        this.actions$.pipe(
            ofType(ProfileActions.updateProfile),
            switchMap(({ profile }) =>
                this.profileService.apiProfilePut({ body: profile }).pipe(
                    map((profile) => ProfileActions.updateProfileSuccess({ profile })),
                    catchError((error) => of(ProfileActions.updateProfileFailure({ error: error.message || 'Failed to update profile' })))
                )
            )
        )
    );

    constructor(
        private actions$: Actions,
        private profileService: ProfileService
    ) {}
}