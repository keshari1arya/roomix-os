import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { Store } from '@ngrx/store';
import { of } from 'rxjs';
import { catchError, map, mergeMap, switchMap, tap } from 'rxjs/operators';
import { AuthService } from '../../../core/services/auth.service';
import { NotificationService } from '../../../core/services/notification.service';
import * as AuthActions from './auth.actions';
import * as SubscriptionActions from '../../subscription/store/subscription.action';
import * as AppActions from '../../../store/app.actions';

@Injectable()
export class AuthEffects {
    constructor(
        private actions$: Actions,
        private store: Store,
        private router: Router,
        private authService: AuthService,
        private notificationService: NotificationService
    ) { }

    // Login effect
    login$ = createEffect(() =>
        this.actions$.pipe(
            ofType(AuthActions.login),
            mergeMap(({ email, password, tenantId }) =>
                this.authService.login(email, password, tenantId).pipe(
                    map(response => AuthActions.loginSuccess({
                        accessToken: response.accessToken!,
                        refreshToken: response.refreshToken!,
                        userId: response.user.id!,
                        email: response.user.email!,
                        expiresAt: response.expiresAt!
                    })),
                    catchError((error) => {
                        console.log(error);
                        const errorMessage = error.errorMessage || error.message || 'AUTH.LOGIN_ERROR';
                        return of(AuthActions.loginFailure({ error: errorMessage }));
                    })
                )
            )
        )
    );

    // Login success effect - Initialize app before navigation
    loginSuccess$ = createEffect(() =>
        this.actions$.pipe(
            ofType(AuthActions.loginSuccess),
            tap(() => {
                // Get the actual user role from auth service
                const currentUser = this.authService.currentUser;
                const userRole = currentUser?.roles?.[0] || 'User';
                this.store.dispatch(SubscriptionActions.getUserType({ userRole }));
                
                // Initialize app (load hotels & preferences) before navigating
                this.store.dispatch(AppActions.initializeApp());
            })
        ),
        { dispatch: false }
    );

    // Guest login effect
    guestLogin$ = createEffect(() =>
        this.actions$.pipe(
            ofType(AuthActions.guestLogin),
            mergeMap(({ email, tenantId }) =>
                this.authService.guestLogin(email, tenantId).pipe(
                    map(response => AuthActions.guestLoginSuccess({
                        accessToken: response.accessToken!,
                        refreshToken: response.refreshToken!,
                        userId: response.user.id!,
                        email: response.user.email!,
                        expiresAt: response.expiresAt!
                    })),
                    catchError((error) => {
                        const errorMessage = error.errorMessage || error.message || 'AUTH.GUEST_LOGIN_ERROR';
                        return of(AuthActions.guestLoginFailure({ error: errorMessage }));
                    })
                )
            )
        )
    );

    // Guest login success effect - Initialize app before navigation
    guestLoginSuccess$ = createEffect(() =>
        this.actions$.pipe(
            ofType(AuthActions.guestLoginSuccess),
            tap(() => {
                // Get the actual user role from auth service
                const currentUser = this.authService.currentUser;
                const userRole = currentUser?.roles?.[0] || 'User';
                this.store.dispatch(SubscriptionActions.getUserType({ userRole }));
                
                // Initialize app (load hotels & preferences) before navigating
                this.store.dispatch(AppActions.initializeApp());
            })
        ),
        { dispatch: false }
    );

    // Forgot password effect
    forgotPassword$ = createEffect(() =>
        this.actions$.pipe(
            ofType(AuthActions.forgotPassword),
            mergeMap(({ email, tenantId }) =>
                // TODO: Implement forgot password API call
                of(null).pipe(
                    map(() => AuthActions.forgotPasswordSuccess()),
                    catchError((error) => {
                        const errorMessage = error.errorMessage || error.message || 'AUTH.FORGOT_PASSWORD_ERROR';
                        return of(AuthActions.forgotPasswordFailure({ error: errorMessage }));
                    })
                )
            )
        )
    );

    // Register effect
    register$ = createEffect(() =>
        this.actions$.pipe(
            ofType(AuthActions.register),
            mergeMap(({ email, firstName, lastName, password }) =>
                this.authService.register(email, firstName, lastName, password).pipe(
                    map(() => AuthActions.registerSuccess({
                        message: 'AUTH.REGISTER.SUCCESS_MESSAGE'
                    })),
                    catchError((error) => {
                        const errorMessage = error.errorMessage || error.message || 'AUTH.REGISTER.ERROR';
                        return of(AuthActions.registerFailure({ error: errorMessage }));
                    })
                )
            )
        )
    );

    // Register success effect
    registerSuccess$ = createEffect(() =>
        this.actions$.pipe(
            ofType(AuthActions.registerSuccess),
            tap(() => {
                this.notificationService.success('AUTH.REGISTER.SUCCESS_MESSAGE');
                this.router.navigate(['/auth/login']);
            })
        ),
        { dispatch: false }
    );

    // Forgot password success effect
    forgotPasswordSuccess$ = createEffect(() =>
        this.actions$.pipe(
            ofType(AuthActions.forgotPasswordSuccess),
            tap(() => {
                this.notificationService.success('NOTIFICATIONS.PASSWORD_RESET_SENT');
            })
        ),
        { dispatch: false }
    );

    // Token refresh effect
    refreshToken$ = createEffect(() =>
        this.actions$.pipe(
            ofType(AuthActions.refreshToken),
            switchMap(() =>
                this.authService.refreshToken().pipe(
                    map(tokens => AuthActions.refreshTokenSuccess({
                        accessToken: tokens.accessToken,
                        refreshToken: tokens.refreshToken,
                        expiresAt: tokens.expiresAt
                    })),
                    catchError((error) => {
                        const errorMessage = error.errorMessage || error.message || 'AUTH.TOKEN_REFRESH_ERROR';
                        return of(AuthActions.refreshTokenFailure({ error: errorMessage }));
                    })
                )
            )
        )
    );

    // Logout effect
    logout$ = createEffect(() =>
        this.actions$.pipe(
            ofType(AuthActions.logout),
            tap(() => {
                this.authService.logout();
            }),
            map(() => AuthActions.logoutSuccess())
        )
    );

    // Logout success effect
    logoutSuccess$ = createEffect(() =>
        this.actions$.pipe(
            ofType(AuthActions.logoutSuccess),
            tap(() => {
                this.router.navigate(['/auth/login']);
            })
        ),
        { dispatch: false }
    );

    // Navigation after login effect
    navigateAfterLogin$ = createEffect(() =>
        this.actions$.pipe(
            ofType(AuthActions.navigateAfterLogin),
            tap(({ returnUrl }) => {
                const targetUrl = returnUrl || '/dashboard';
                this.router.navigate([targetUrl]);
            })
        ),
        { dispatch: false }
    );

    // Auto login effect (for session persistence)
    autoLogin$ = createEffect(() =>
        this.actions$.pipe(
            ofType(AuthActions.autoLogin),
            map(() => {
                // Check if we have valid tokens using AuthService
                const storedTokens = this.authService.getStoredTokens();

                if (storedTokens.accessToken && storedTokens.refreshToken && storedTokens.userId && storedTokens.email && storedTokens.expiresAt) {
                    const expirationDate = new Date(storedTokens.expiresAt);
                    const now = new Date();

                    if (expirationDate > now) {
                        return AuthActions.autoLoginSuccess({
                            accessToken: storedTokens.accessToken,
                            refreshToken: storedTokens.refreshToken,
                            userId: storedTokens.userId,
                            email: storedTokens.email,
                            expiresAt: storedTokens.expiresAt
                        });
                    }
                }

                return AuthActions.autoLoginFailure();
            })
        )
    );

    // Auto login success effect - Initialize app before navigation
    autoLoginSuccess$ = createEffect(() =>
        this.actions$.pipe(
            ofType(AuthActions.autoLoginSuccess),
            tap(() => {
                // Get the actual user role from auth service
                const currentUser = this.authService.currentUser;
                const userRole = currentUser?.roles?.[0] || 'User';
                this.store.dispatch(SubscriptionActions.getUserType({ userRole }));
                
                // Initialize app (load hotels & preferences) before navigating
                this.store.dispatch(AppActions.initializeApp());
            })
        ),
        { dispatch: false }
    );

     // Change password effect
  changePassword$ = createEffect(() =>
    this.actions$.pipe(
      ofType(AuthActions.changePassword),
      mergeMap(({ currentPassword, newPassword, confirmNewPassword }) =>
        this.authService
          .changePassword(currentPassword, newPassword, confirmNewPassword)
          .pipe(
            map(() =>
              AuthActions.changePasswordSuccess({
                message: "AUTH.CHANGE_PASSWORD_SUCCESS",
              })
            ),
            catchError((error) => {
              const errorMessage =
                error.errorMessage ||
                error.message ||
                "AUTH.CHANGE_PASSWORD_ERROR";
              return of(
                AuthActions.changePasswordFailure({ error: errorMessage })
              );
            })
          )
      )
    )
  );

   // Change password success effect
   changePasswordSuccess$ = createEffect(
    () =>
      this.actions$.pipe(
        ofType(AuthActions.changePasswordSuccess),
        tap(({ message }) => {
          this.notificationService.success(message);
          this.router.navigate(["/dashboard"]);
        })
      ),
    { dispatch: false }
  );
}
