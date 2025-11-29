import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { Store } from '@ngrx/store';
import { TranslateModule } from '@ngx-translate/core';
import { firstValueFrom } from 'rxjs';
import { TablerIconsModule } from 'angular-tabler-icons';
import { MaterialModule } from '../../../../material.module';
import { AppState } from '../../../../store/app.state';
import * as AuthSelectors from '../../../auth/store/auth.selectors';
import * as DashboardActions from '../../store/dashboard.actions';
import * as DashboardSelectors from '../../store/dashboard.selectors';
import { NotificationService } from '../../../../core/services/notification.service';
import { AuthService } from '../../../../core/services/auth.service';
import { SubscriptionService } from '../../../../api-client/services';
import { SubscriptionPlanComponent } from "src/app/features/subscription/component/subscription-plan/subscription-plan.component";

@Component({
    selector: 'app-dashboard',
    standalone: true,
    imports: [
    CommonModule,
    RouterModule,
    TranslateModule,
    MaterialModule,
    TablerIconsModule,
    SubscriptionPlanComponent
],
    templateUrl: './dashboard.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class DashboardComponent implements OnInit {
    // Dashboard data
    stats$ = this.store.select(DashboardSelectors.selectDashboardStats);
    recentActivities$ = this.store.select(DashboardSelectors.selectRecentActivities);
    isLoading$ = this.store.select(DashboardSelectors.selectDashboardLoading);
    error$ = this.store.select(DashboardSelectors.selectDashboardError);

    // User data
    user$ = this.store.select(AuthSelectors.selectCurrentUser);

    // Current date
    today = new Date();

    // Subscription purchase state
    isPurchasingSubscription = false;

    constructor(
        private store: Store<AppState>,
        private router: Router,
        private notificationService: NotificationService,
        private authService: AuthService,
        private subscriptionService: SubscriptionService
    ) { }

    ngOnInit(): void {
        this.loadDashboardData();
    }

    loadDashboardData(): void {
        this.store.dispatch(DashboardActions.loadDashboardStats());
        this.store.dispatch(DashboardActions.loadRecentActivities());
    }

    onQuickAction(action: string): void {
        switch (action) {
            case 'users':
                this.router.navigate(['/users']);
                break;
            case 'hotels':
                this.router.navigate(['/hotels']);
                break;
            case 'rooms':
                this.router.navigate(['/rooms']);
                break;
            case 'reports':
                this.router.navigate(['/reports']);
                break;
            default:
                console.log('Unknown action:', action);
        }
    }

    retryLoad(): void {
        this.loadDashboardData();
    }

    purchaseSubscription(): void {
        if (this.isPurchasingSubscription) {
            return;
        }

        this.isPurchasingSubscription = true;

        // Dummy subscription purchase request
        const subscriptionRequest = {
            packageTier: 1, // Professional tier (enum value)
            billingFirstName: 'John',
            billingLastName: 'Doe',
            billingEmail: 'john.doe@example.com',
            billingAddress: '123 Main Street',
            billingCity: 'New York',
            billingState: 'NY',
            billingCountry: 'USA',
            billingPostalCode: '10001',
            startWithTrial: true,
            trialDays: 14
        };

        // Use async/await pattern instead of .subscribe()
        this.purchaseSubscriptionAsync(subscriptionRequest);
    }

    private async purchaseSubscriptionAsync(subscriptionRequest: any): Promise<void> {
        try {
            const response = await firstValueFrom(this.subscriptionService.apiTenantSubscriptionPurchasePost$Json({
                body: subscriptionRequest
            }));
            
            this.isPurchasingSubscription = false;
            console.log('Subscription purchase response:', response);
            
            // Refresh token to get new role and permissions
            try {
                const tokens = await firstValueFrom(this.authService.refreshToken());
                console.log('Token refreshed successfully after subscription purchase');
            } catch (refreshError) {
                console.error('Token refresh failed after subscription purchase:', refreshError);
                this.notificationService.warning('Subscription purchased but token refresh failed. Please log out and log in again to get your new permissions.');
            }
            
            // Reload dashboard data to reflect changes
            this.loadDashboardData();
            
            // Navigate to tenant creation
            this.router.navigate(['/tenant/create']);
        } catch (error) {
            this.isPurchasingSubscription = false;
            console.error('Subscription purchase error:', error);
            this.notificationService.error('Failed to purchase subscription. Please try again.');
        }
    }

    // Helper methods for icons
    getStatIcon(type: string): string {
        const iconMap: { [key: string]: string } = {
            'users': 'ti ti-users',
            'hotels': 'ti ti-building',
            'rooms': 'ti ti-door',
            'revenue': 'ti ti-currency-dollar',
            'tasks': 'ti ti-checklist',
            'guests': 'ti ti-user-circle'
        };
        return iconMap[type] || 'ti ti-chart';
    }

    getActivityIcon(type: string): string {
        const iconMap: { [key: string]: string } = {
            'checkin': 'ti ti-login',
            'checkout': 'ti ti-logout',
            'maintenance': 'ti ti-tools',
            'housekeeping': 'ti ti-broom',
            'guest_request': 'ti ti-message-circle'
        };
        return iconMap[type] || 'ti ti-info-circle';
    }

    // Track by function for ngFor
    trackByActivity(index: number, activity: any): string {
        return activity.id || index.toString();
    }
}
