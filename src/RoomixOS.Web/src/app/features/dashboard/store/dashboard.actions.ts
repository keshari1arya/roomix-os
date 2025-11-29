import { createAction, props } from '@ngrx/store';
import { ActivityItem, DashboardStats } from './dashboard.state';

export const loadDashboardStats = createAction('[Dashboard] Load Stats');

export const loadDashboardStatsSuccess = createAction(
    '[Dashboard] Load Stats Success',
    props<{ stats: DashboardStats }>()
);

export const loadDashboardStatsFailure = createAction(
    '[Dashboard] Load Stats Failure',
    props<{ error: string }>()
);

export const loadRecentActivities = createAction('[Dashboard] Load Recent Activities');

export const loadRecentActivitiesSuccess = createAction(
    '[Dashboard] Load Recent Activities Success',
    props<{ activities: ActivityItem[] }>()
);

export const loadRecentActivitiesFailure = createAction(
    '[Dashboard] Load Recent Activities Failure',
    props<{ error: string }>()
);

export const clearDashboardError = createAction('[Dashboard] Clear Error');
