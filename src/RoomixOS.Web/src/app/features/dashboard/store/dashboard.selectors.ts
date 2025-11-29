import { createSelector } from '@ngrx/store';
import { AppState } from '../../../store/app.state';
import { DashboardState } from './dashboard.state';

export const selectDashboardStats = createSelector(
    (state: AppState) => state.dashboard,
    (dashboardState: DashboardState) => dashboardState.stats
);

export const selectRecentActivities = createSelector(
    (state: AppState) => state.dashboard,
    (dashboardState: DashboardState) => dashboardState.recentActivities
);

export const selectDashboardLoading = createSelector(
    (state: AppState) => state.dashboard,
    (dashboardState: DashboardState) => dashboardState.isLoading
);

export const selectDashboardError = createSelector(
    (state: AppState) => state.dashboard,
    (dashboardState: DashboardState) => dashboardState.error
);
