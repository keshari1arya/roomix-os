export interface DashboardStats {
    totalGuests: number;
    totalRooms: number;
    occupiedRooms: number;
    availableRooms: number;
    maintenanceRooms: number;
    cleaningRooms: number;
    totalRevenue: number;
    pendingTasks: number;
    completedTasks: number;
}

export interface ActivityItem {
    id: string;
    title: string;
    description: string;
    timestamp: Date;
    type: 'checkin' | 'checkout' | 'maintenance' | 'housekeeping' | 'guest_request';
}

export interface DashboardState {
    stats: DashboardStats | null;
    recentActivities: ActivityItem[];
    isLoading: boolean;
    error: string | null;
}

export const initialState: DashboardState = {
    stats: null,
    recentActivities: [],
    isLoading: false,
    error: null
};
