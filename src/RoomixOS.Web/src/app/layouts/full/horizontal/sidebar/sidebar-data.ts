import { NavItem } from '../../vertical/sidebar/nav-item/nav-item';

export const navItems: NavItem[] = [
    {
        navCap: 'Dashboard',
    },
    {
        displayName: 'Restaurant Admin',
        iconName: 'cup',
        route: 'admin/restaurant',
        bgcolor: 'warning',
        roles: ['Restaurant Manager', 'Hotel Admin', 'Tenant Admin']
    },
    {
        displayName: 'Kitchen Dashboard',
        iconName: 'chef-hat',
        route: 'kitchen',
        bgcolor: 'info',
        roles: ['Kitchen Staff', 'Restaurant Manager', 'Hotel Admin', 'Tenant Admin']
    },
    {
        displayName: 'Delivery Dashboard',
        iconName: 'truck-delivery',
        route: 'delivery',
        bgcolor: 'success',
        roles: ['Delivery Staff', 'Restaurant Manager', 'Hotel Admin', 'Tenant Admin']
    },
    {
        displayName: 'Housekeeping',
        iconName: 'brush',
        route: 'housekeeping',
        bgcolor: 'info',
    },
    {
        displayName: 'Spa',
        iconName: 'heart',
        route: 'spa',
        bgcolor: 'primary',
        roles: ['Spa Manager', 'Spa Staff', 'Hotel Admin', 'Tenant Admin'],
        children: [
            { displayName: 'Treatments', iconName: 'point', route: 'spa/catalog' },
            { displayName: 'Dashboard', iconName: 'point', route: 'spa/staff/dashboard', roles: ['Therapist', 'Spa Manager', 'Hotel Admin', 'Tenant Admin'] },
            { displayName: 'My Schedule', iconName: 'point', route: 'spa/staff/schedule', roles: ['Therapist', 'Spa Manager', 'Hotel Admin', 'Tenant Admin'] },
            { displayName: 'Therapists', iconName: 'point', route: 'spa/admin/therapists', roles: ['Spa Manager', 'Hotel Admin', 'Tenant Admin'] },
            { displayName: 'Settings', iconName: 'point', route: 'spa/admin/settings', roles: ['Spa Manager', 'Hotel Admin', 'Tenant Admin'] }
        ]
    },
    {
        navCap: 'Management',
    },
    {
        displayName: 'Hotel Group',
        iconName: 'building-store',
        route: 'tenant-management',
        bgcolor: 'primary',
        ddType: '',
        roles: ['Tenant Admin', 'Hotel Admin'],
        children: [
            {
                displayName: 'Details',
                iconName: 'point',
                route: 'tenant-management',
            },
            {
                displayName: 'Hotels',
                iconName: 'point',
                route: 'hotel',
            },
            {
                displayName: 'Rooms',
                iconName: 'point',
                route: 'hotel/rooms',
            },
        ],
    },
    {
        displayName: 'Restro',
        iconName: 'chef-hat',
        bgcolor: 'info',
        route: 'restaurant',
        roles: ['Restaurant Manager', 'Kitchen Staff', 'Hotel Admin', 'Tenant Admin'],
        children: [
            {
                displayName: 'Administration',
                iconName: 'point',
                bgcolor: 'transparent',
                route: 'restaurant',
            },
            {
                displayName: 'Kitchen Dashboard',
                iconName: 'point',
                bgcolor: 'transparent',
                route: 'restaurant/kitchen',
            }
        ]
    },
    {
        displayName: 'Guest Check-in',
        iconName: 'user-plus',
        route: 'hotel/guest-checkin',
        bgcolor: 'success',
        roles: ['FrontDesk Manager', 'FrontDesk Staff', 'Hotel Admin', 'Tenant Admin']
    },
    {
        displayName: 'Guest Administration',
        iconName: 'users-group',
        route: 'hotel/guests',
        bgcolor: 'primary',
        roles: ['FrontDesk Manager', 'Hotel Admin', 'Tenant Admin']
    },
    {
        navCap: 'Security',
    },
    {
        displayName: 'User Management',
        iconName: 'users',
        route: 'users',
        bgcolor: 'secondary',
        ddType: '',
        roles: ['Hotel Admin', 'Tenant Admin'],
        children: [
            {
                displayName: 'All Users',
                iconName: 'point',
                route: 'users',
            },
            {
                displayName: 'Create User',
                iconName: 'point',
                route: 'users/create',
            },
        ],
    },
    {
        displayName: 'Roles & Permissions',
        iconName: 'shield-check',
        route: 'roles',
        bgcolor: 'warning',
        roles: ['Hotel Admin', 'Tenant Admin']
    },
    {
        displayName: 'Permissions',
        iconName: 'key',
        route: 'permissions',
        bgcolor: 'info',
        roles: ['System Administrator']
    },
];