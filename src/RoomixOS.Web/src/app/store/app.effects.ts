import { Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { catchError, map, mergeMap, switchMap, tap, filter, take } from 'rxjs/operators';
import { of, forkJoin, EMPTY, merge, timer } from 'rxjs';
import { Store } from '@ngrx/store';
import { Router, NavigationEnd } from '@angular/router';

import * as AppActions from './app.actions';
import { UserPreferencesService } from '../api-client/services/user-preferences.service';
import { HotelService } from '../api-client/services/hotel.service';
import { AuthService } from '../core/services/auth.service';

@Injectable()
export class AppEffects {

  constructor(
    private actions$: Actions,
    private store: Store,
    private router: Router,
    private userPreferencesService: UserPreferencesService,
    private hotelService: HotelService,
    private authService: AuthService
  ) {}

  /**
   * Helper method to check if current user is NewUser role
   * NewUser role should not load hotels to avoid 403 permissions error
   */
  private isNewUser(): boolean {
    const currentUser = this.authService.currentUser;
    const userRole = currentUser?.roles?.[0] || 'User';
    return userRole === 'New User';
  }

  /**
   * Helper method to get current user role for logging
   */
  private getCurrentUserRole(): string {
    const currentUser = this.authService.currentUser;
    return currentUser?.roles?.[0] || 'User';
  }


  // Initialize App - Role-aware initialization to prevent 403 errors for NewUser role
  initializeApp$ = createEffect(() =>
    this.actions$.pipe(
      ofType(AppActions.initializeApp),
      switchMap(() => {
        
        // For NewUser role, only load preferences (no hotels to avoid 403)
        if (this.isNewUser()) {
          return this.userPreferencesService.apiUserPreferencesGet().pipe(
            map((preferences) => {
              // Dispatch user preferences success
              this.store.dispatch(AppActions.loadUserPreferencesSuccess({ preferences }));

              // For NewUser, don't load hotels - dispatch empty hotels array
              this.store.dispatch(AppActions.loadHotelsSuccess({ hotels: [] }));

              // Then dispatch app initialization success
              return AppActions.initializeAppSuccess();
            }),
            catchError((error) => {
              return of(AppActions.initializeAppFailure({ error }));
            })
          );
        }

        // For all other roles, load both preferences and hotels
        return forkJoin({
          preferences: this.userPreferencesService.apiUserPreferencesGet(),
          hotels: this.hotelService.apiHotelGet()
        }).pipe(
          map(({ preferences, hotels }) => {
            // Dispatch individual success actions first
            this.store.dispatch(AppActions.loadUserPreferencesSuccess({ preferences }));
            this.store.dispatch(AppActions.loadHotelsSuccess({ hotels }));

            // Then dispatch app initialization success
            return AppActions.initializeAppSuccess();
          }),
          catchError((error) => {
            return of(AppActions.initializeAppFailure({ error }));
          })
        );
      })
    )
  );

  // Load User Preferences
  loadUserPreferences$ = createEffect(() =>
    this.actions$.pipe(
      ofType(AppActions.loadUserPreferences),
      switchMap(() =>
        this.userPreferencesService.apiUserPreferencesGet().pipe(
          map((preferences) => AppActions.loadUserPreferencesSuccess({ preferences })),
          catchError((error) => {
            return of(AppActions.loadUserPreferencesFailure({ error }));
          })
        )
      )
    )
  );

  // Update User Preferences
  updateUserPreferences$ = createEffect(() =>
    this.actions$.pipe(
      ofType(AppActions.updateUserPreferences),
      switchMap(({ request }) =>
        this.userPreferencesService.apiUserPreferencesPut({ body: request }).pipe(
          map((preferences) => AppActions.updateUserPreferencesSuccess({ preferences })),
          catchError((error) => {
            return of(AppActions.updateUserPreferencesFailure({ error }));
          })
        )
      )
    )
  );

  // Set Default Hotel
  setDefaultHotel$ = createEffect(() =>
    this.actions$.pipe(
      ofType(AppActions.setDefaultHotel),
      switchMap(({ request }) =>
        this.userPreferencesService.apiUserPreferencesDefaultHotelPut({ body: request }).pipe(
          map((preferences) => AppActions.setDefaultHotelSuccess({ preferences })),
          catchError((error) => {
            return of(AppActions.setDefaultHotelFailure({ error }));
          })
        )
      )
    )
  );

  // Load Hotels
  loadHotels$ = createEffect(() =>
    this.actions$.pipe(
      ofType(AppActions.loadHotels),
      switchMap(() =>
        this.hotelService.apiHotelGet().pipe(
          map((hotels) => AppActions.loadHotelsSuccess({ hotels })),
          catchError((error) => {
            return of(AppActions.loadHotelsFailure({ error }));
          })
        )
      )
    )
  );

  // Navigation Effects
  navigateOnDefaultHotelSet$ = createEffect(() =>
    this.actions$.pipe(
      ofType(AppActions.setDefaultHotelSuccess),
      tap(() => {
        // Optionally navigate to dashboard or refresh current page
        // this.router.navigate(['/dashboard']);
      })
    ),
    { dispatch: false }
  );

  // Navigate to dashboard after app initialization is complete
  // IMPORTANT: Race between NavigationEnd event and timeout to handle both scenarios
  navigateAfterAppInitialization$ = createEffect(() =>
    this.actions$.pipe(
      ofType(AppActions.initializeAppSuccess),
      switchMap(() =>
        merge(
          // Prefer NavigationEnd event (fires during page refresh with final URL)
          this.router.events.pipe(
            filter((event): event is NavigationEnd => event instanceof NavigationEnd),
            take(1)
          ),
          // Fallback: After 50ms, emit null to use router.url (for post-login settled state)
          timer(50).pipe(map(() => null))
        ).pipe(
          take(1), // Take whichever comes first
          tap((event) => {
            // If NavigationEnd event, use its URL; otherwise use router.url
            const finalUrl = event instanceof NavigationEnd
              ? (event.urlAfterRedirects || event.url)
              : this.router.url;
            this.handlePostInitializationNavigation(finalUrl);
          })
        )
      )
    ),
    { dispatch: false }
  );

  private handlePostInitializationNavigation(url: string): void {
    if (!url) {
      return;
    }

    const urlTree = this.router.parseUrl(url);
    const returnUrl = urlTree.queryParamMap.get('returnUrl');
    if (returnUrl) {
      this.router.navigateByUrl(returnUrl);
      return;
    }

    const primarySegments = urlTree.root.children['primary']?.segments ?? [];
    const normalizedPath = '/' + primarySegments.map((segment) => segment.path).join('/');
    if (normalizedPath === '/' || normalizedPath.startsWith('/auth')) {
      this.router.navigate(['/dashboard']);
    }
  }

  // Error Handling Effects
  handleCriticalErrors$ = createEffect(() =>
    this.actions$.pipe(
      ofType(
        AppActions.initializeAppFailure,
        AppActions.loadUserPreferencesFailure,
        AppActions.loadHotelsFailure
      ),
      tap(({ error }) => {
        // Handle critical errors - handled by global error interceptor and notification service
      })
    ),
    { dispatch: false }
  );
}
