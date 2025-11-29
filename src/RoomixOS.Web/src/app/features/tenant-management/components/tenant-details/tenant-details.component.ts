import { AsyncPipe, CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Router, RouterModule } from '@angular/router';
import { Store } from '@ngrx/store';
import { TranslateModule } from '@ngx-translate/core';
import { combineLatest, map, Observable } from 'rxjs';
import { MaterialModule } from '../../../../material.module';
import { AppState } from '../../../../store/app.state';
import * as TenantActions from '../../store/tenant.actions';
import * as TenantSelectors from '../../store/tenant.selectors';
import * as HotelSelectors from '../../../hotel/store/hotel.selectors';
import * as HotelActions from '../../../hotel/store/hotel.actions';
import { TablerIconsModule } from 'angular-tabler-icons';

@Component({
    selector: 'app-tenant-details',
    standalone: true,
    imports: [
        CommonModule,
        AsyncPipe,
        RouterModule,
        TranslateModule,
        MatTooltipModule,
        MaterialModule,
        TablerIconsModule
    ],
    templateUrl: './tenant-details.component.html',
})
export class TenantDetailsComponent implements OnInit {
    tenant$ = this.store.select(TenantSelectors.selectTenant);
    isLoading$ = this.store.select(TenantSelectors.selectIsLoading);
    error$ = this.store.select(TenantSelectors.selectError);
    hasTenant$ = this.store.select(TenantSelectors.selectHasTenant);
    
    // Hotel and room statistics
    hotels$ = this.store.select(HotelSelectors.selectHotels);
    rooms$ = this.store.select(HotelSelectors.selectRooms);
    
    // Computed statistics
    totalHotels$: Observable<number> = this.hotels$.pipe(
        map(hotels => hotels?.length || 0)
    );
    
    totalRooms$: Observable<number> = this.rooms$.pipe(
        map(rooms => rooms?.length || 0)
    );
    
    activeHotels$: Observable<number> = this.hotels$.pipe(
        map(hotels => hotels?.filter(h => h.isActive)?.length || 0)
    );
    
    availableRooms$: Observable<number> = this.rooms$.pipe(
        map(rooms => rooms?.filter(r => r.status === 0 && r.isActive)?.length || 0)
    );
    
    occupiedRooms$: Observable<number> = this.rooms$.pipe(
        map(rooms => rooms?.filter(r => r.status === 1)?.length || 0)
    );
    
    // Services count - count enabled features (simplified for now)
    servicesCount$: Observable<number> = combineLatest([
        this.hotels$,
        this.tenant$
    ]).pipe(
        map(([hotels, tenant]) => {
            // For now, we'll count based on available modules
            // In a real scenario, you'd check subscription features
            const serviceModules = ['Restaurant', 'Spa', 'Housekeeping', 'Maintenance', 'Transport', 'Laundry', 'Minibar'];
            return serviceModules.length; // Simplified - return fixed count
        })
    );

    constructor(
        private store: Store<AppState>,
        private router: Router
    ) { }

    ngOnInit(): void {
        // Load current user's tenant
        this.store.dispatch(TenantActions.loadMyTenant());
        // Load hotels for statistics (max pageSize is 100)
        this.store.dispatch(HotelActions.loadHotels({ page: 1, pageSize: 100 }));
    }

    onEdit(): void {
        this.router.navigate(['/tenant-management/edit']);
    }

    onManageUsers(): void {
        this.router.navigate(['/tenant-management/users']);
    }

    onSettings(): void {
        this.router.navigate(['/tenant-management/settings']);
    }

    onAnalytics(): void {
        this.router.navigate(['/tenant-management/analytics']);
    }

    onBackToDashboard(): void {
        this.router.navigate(['/dashboard']);
    }
}
