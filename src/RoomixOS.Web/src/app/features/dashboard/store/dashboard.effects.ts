import { Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { of } from 'rxjs';
import { catchError, map, mergeMap } from 'rxjs/operators';
import * as DashboardActions from './dashboard.actions';
import { ActivityItem, DashboardStats } from './dashboard.state';

@Injectable()
export class DashboardEffects {
    // Note: We'll inject the generated API service here once it's generated
    // For now, this is a placeholder structure with mock data

    loadDashboardStats$ = createEffect(() =>
        this.actions$.pipe(
            ofType(DashboardActions.loadDashboardStats),
            mergeMap(() => {
                // TODO: Replace with generated API service call
                // return this.dashboardApiService.getStats().pipe(

                // Mock data for now - matching DashboardStats interface
                const mockStats: DashboardStats = {
                    totalGuests: 150,
                    totalRooms: 500,
                    occupiedRooms: 380,
                    availableRooms: 100,
                    maintenanceRooms: 15,
                    cleaningRooms: 5,
                    totalRevenue: 125000,
                    pendingTasks: 25,
                    completedTasks: 150
                };

                return of(mockStats).pipe(
                    map((stats) => DashboardActions.loadDashboardStatsSuccess({ stats })),
                    catchError((error) => of(DashboardActions.loadDashboardStatsFailure({ error: error.message || 'Failed to load dashboard stats' })))
                );
            })
        )
    );

    loadRecentActivities$ = createEffect(() =>
        this.actions$.pipe(
            ofType(DashboardActions.loadRecentActivities),
            mergeMap(() => {
                // TODO: Replace with generated API service call
                // return this.dashboardApiService.getRecentActivities().pipe(

                // Mock data for now
                const mockActivities: ActivityItem[] = [
                    {
                        id: '1',
                        title: 'DASHBOARD.ACTIVITY_CHECKIN',
                        description: 'DASHBOARD.ACTIVITY_CHECKIN_DESC',
                        timestamp: new Date(),
                        type: 'checkin'
                    },
                    {
                        id: '2',
                        title: 'DASHBOARD.ACTIVITY_CHECKOUT',
                        description: 'DASHBOARD.ACTIVITY_CHECKOUT_DESC',
                        timestamp: new Date(Date.now() - 3600000),
                        type: 'checkout'
                    },
                    {
                        id: '3',
                        title: 'DASHBOARD.ACTIVITY_MAINTENANCE',
                        description: 'DASHBOARD.ACTIVITY_MAINTENANCE_DESC',
                        timestamp: new Date(Date.now() - 7200000),
                        type: 'maintenance'
                    }
                ];

                return of(mockActivities).pipe(
                    map((activities) => DashboardActions.loadRecentActivitiesSuccess({ activities })),
                    catchError((error) => of(DashboardActions.loadRecentActivitiesFailure({ error: error.message || 'Failed to load recent activities' })))
                );
            })
        )
    );

    constructor(
        private actions$: Actions
    ) { }
}
