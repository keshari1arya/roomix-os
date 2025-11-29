import { createReducer, on } from '@ngrx/store';
import * as DashboardActions from './dashboard.actions';
import { initialState } from './dashboard.state';

export const dashboardReducer = createReducer(
    initialState,

    on(DashboardActions.loadDashboardStats, (state) => ({
        ...state,
        isLoading: true,
        error: null
    })),

    on(DashboardActions.loadDashboardStatsSuccess, (state, { stats }) => ({
        ...state,
        stats,
        isLoading: false,
        error: null
    })),

    on(DashboardActions.loadDashboardStatsFailure, (state, { error }) => ({
        ...state,
        isLoading: false,
        error
    })),

    on(DashboardActions.loadRecentActivities, (state) => ({
        ...state,
        isLoading: true,
        error: null
    })),

    on(DashboardActions.loadRecentActivitiesSuccess, (state, { activities }) => ({
        ...state,
        recentActivities: activities,
        isLoading: false,
        error: null
    })),

    on(DashboardActions.loadRecentActivitiesFailure, (state, { error }) => ({
        ...state,
        isLoading: false,
        error
    })),

    on(DashboardActions.clearDashboardError, (state) => ({
        ...state,
        error: null
    }))
);
