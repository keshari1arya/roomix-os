import { Component, OnInit, OnDestroy } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Observable, Subject } from 'rxjs';
import { takeUntil, switchMap } from 'rxjs/operators';

import { Store } from '@ngrx/store';
import { AuthService } from './core/services/auth.service';
import { NotificationService } from './core/services/notification.service';
import * as AppActions from './store/app.actions';
import * as AppSelectors from './store/app.selectors';

@Component({
    selector: 'app-root',
    imports: [RouterOutlet],
    templateUrl: './app.component.html'
})
export class AppComponent implements OnInit, OnDestroy {
    title = 'RoomixOS - Hotel Management Platform';
    
    private readonly destroy$ = new Subject<void>();
    
    constructor(
        private store: Store,
        private authService: AuthService,
        private notificationService: NotificationService
    ) {}
    
    ngOnInit(): void {
        this.initializeApp();
        this.setupGlobalErrorHandling();
    }
    
    ngOnDestroy(): void {
        this.destroy$.next();
        this.destroy$.complete();
    }
    
    private initializeApp(): void {
        // Check authentication status
        this.authService.checkAuthStatus()
            .pipe(takeUntil(this.destroy$))
            .subscribe({
                next: (isAuthenticated) => {
                    if (isAuthenticated) {
                        // Initialize app store which will load preferences and hotels
                        this.store.dispatch(AppActions.initializeApp());

                        this.setupAppStateMonitoring();
                    }
                },
                error: (error) => {
                    this.handleInitializationError(error);
                }
            });
    }
    
    private setupAppStateMonitoring(): void {
        // Monitor app readiness
        this.store.select(AppSelectors.selectAppReadiness)
            .pipe(takeUntil(this.destroy$))
            .subscribe(readiness => {
                // App readiness monitoring - errors handled by global error handler
            });

        // Monitor current hotel changes
        this.store.select(AppSelectors.selectCurrentHotel)
            .pipe(takeUntil(this.destroy$))
            .subscribe(hotel => {
                // Current hotel monitoring
            });
    }
    
    private setupGlobalErrorHandling(): void {
        // Monitor app errors
        this.store.select(AppSelectors.selectAppErrorState)
            .pipe(takeUntil(this.destroy$))
            .subscribe(errorState => {
                if (errorState.hasError && errorState.firstError) {
                    console.error('App Error:', errorState.firstError);
                    // Only show critical errors to user
                    if (errorState.firstError.includes('401') || errorState.firstError.includes('403')) {
                        this.notificationService.error('Session expired. Please log in again.');
                        this.authService.logout();
                    }
                }
            });
            
        // Set up global theme and language preferences
        this.setupUserInterfacePreferences();
    }
    
    private setupUserInterfacePreferences(): void {
        // Apply theme preference
        this.store.select(AppSelectors.selectUserTheme)
            .pipe(takeUntil(this.destroy$))
            .subscribe(theme => {
                if (theme) {
                    this.applyTheme(theme);
                }
            });
            
        // Apply language preference
        this.store.select(AppSelectors.selectUserLanguage)
            .pipe(takeUntil(this.destroy$))
            .subscribe(language => {
                if (language) {
                    this.applyLanguage(language);
                }
            });
    }
    
    private applyTheme(theme: string): void {
        // Remove existing theme classes
        document.body.classList.remove('light-theme', 'dark-theme');

        // Apply new theme
        document.body.classList.add(`${theme}-theme`);

        // Store in root CSS variables if needed
        document.documentElement.dataset['theme'] = theme;
    }

    private applyLanguage(language: string): void {
        // Set document language
        document.documentElement.lang = language;

        // You can integrate with ngx-translate here
        // this.translateService.use(language);
    }

    private handleInitializationError(error: any): void {
        // Show user-friendly error message
        this.notificationService.error(
            'Failed to initialize the application. Please refresh the page or contact support.'
        );

        // Could implement retry logic here
        // setTimeout(() => this.initializeApp(), 5000);
    }
}
