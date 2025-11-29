import { NavItem } from './nav-item/nav-item';

export const navItems: NavItem[] = [
    {
        navCap: 'Dashboard',
    },
    {
        displayName: 'Restaurant Admin',
        iconName: 'cup',
        bgcolor: 'warning',
        route: 'admin/restaurant',
        roles: ['Restaurant Manager', 'Hotel Admin', 'Tenant Admin', 'Hotel Manager']
    },
    {
        displayName: 'Kitchen Dashboard',
        iconName: 'chef-hat',
        bgcolor: 'info',
        route: 'kitchen',
        roles: ['Kitchen Staff', 'Restaurant Manager', 'Hotel Admin', 'Tenant Admin', 'Hotel Manager']
    },
    {
        displayName: 'Delivery Dashboard',
        iconName: 'truck-delivery',
        bgcolor: 'success',
        route: 'delivery',
        roles: ['Delivery Staff', 'Restaurant Manager', 'Hotel Admin', 'Tenant Admin', 'Hotel Manager']
    },
    {
        displayName: 'Housekeeping',
        iconName: 'brush',
        bgcolor: 'info',
        route: 'housekeeping',
        roles: ['Housekeeping Staff', 'Housekeeping Manager', 'Hotel Admin', 'Tenant Admin']
    },
    {
        displayName: 'Transport Admin',
        iconName: 'car',
        bgcolor: 'success',
        route: 'transport-admin',
        roles: ['Driver', 'Transport Manager', 'Hotel Admin', 'Tenant Admin']
    },
    {
        displayName: 'Maintenance Admin',
        iconName: 'tools',
        bgcolor: 'warning',
        route: 'maintenance-admin',
        roles: ['Maintenance Staff', 'Maintenance Manager', 'Hotel Admin', 'Tenant Admin']
    },
    {
        displayName: 'Laundry Admin',
        iconName: 'wash',
        bgcolor: 'info',
        route: 'laundry-admin',
        roles: ['Laundry Staff', 'Laundry Manager', 'Hotel Admin', 'Tenant Admin']
    },
    {
        displayName: 'Spa',
        iconName: 'heart',
        bgcolor: 'primary',
        route: 'spa',
        roles: ['Spa Manager', 'Spa Staff', 'Hotel Admin', 'Tenant Admin', 'Hotel Manager'],
        children: [
            { displayName: 'Treatments', iconName: 'point', bgcolor: 'transparent', route: 'spa/catalog' },
            { displayName: 'Dashboard', iconName: 'point', bgcolor: 'transparent', route: 'spa/staff/dashboard', roles: ['Therapist', 'Spa Manager', 'Hotel Admin', 'Tenant Admin'] },
            { displayName: 'My Schedule', iconName: 'point', bgcolor: 'transparent', route: 'spa/staff/schedule', roles: ['Therapist', 'Spa Manager', 'Hotel Admin', 'Tenant Admin'] },
            { displayName: 'Therapists', iconName: 'point', bgcolor: 'transparent', route: 'spa/admin/therapists', roles: ['Spa Manager', 'Hotel Admin', 'Tenant Admin'] },
            { displayName: 'Settings', iconName: 'point', bgcolor: 'transparent', route: 'spa/admin/settings', roles: ['Spa Manager', 'Hotel Admin', 'Tenant Admin'] }
        ]
    },
    {
        navCap: 'Management',
    },
    {
        displayName: 'Hotel Group',
        iconName: 'building-store',
        bgcolor: 'primary',
        route: 'tenant-management',
        roles: ['System Administrator', 'Tenant Admin', 'Hotel Admin', 'Hotel Manager', 'Front Desk Manager', 'Restaurant Manager', 'Spa Manager'],
        children: [
            {
                displayName: 'Details',
                iconName: 'point',
                bgcolor: 'transparent',
                route: 'tenant-management',
            },
            {
                displayName: 'Hotels',
                iconName: 'point',
                bgcolor: 'transparent',
                route: 'hotel',
            },
            {
                displayName: 'Rooms',
                iconName: 'point',
                bgcolor: 'transparent',
                route: 'hotel/rooms',
            }
        ],
    },
    {
        displayName: 'Restro',
        iconName: 'chef-hat',
        bgcolor: 'info',
        route: 'restaurant',
        roles: ['Restaurant Manager', 'Kitchen Staff', 'Hotel Admin', 'Tenant Admin', 'Hotel Manager'],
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
        bgcolor: 'success',
        route: 'hotel/guest-checkin',
        roles: ['Hotel Admin', 'Tenant Admin', 'Hotel Manager', 'Front Desk Manager', 'Front Desk Agent']
    },
    {
        displayName: 'Guest Administration',
        iconName: 'users-group',
        bgcolor: 'primary',
        route: 'hotel/guests',
        roles: ['Hotel Admin', 'Tenant Admin', 'Hotel Manager', 'Front Desk Manager']
    },
    {
        navCap: 'Security',
    },
    {
        displayName: 'User Management',
        iconName: 'users',
        bgcolor: 'secondary',
        route: 'users',
        roles: ['System Administrator', 'Hotel Admin', 'Tenant Admin', 'Hotel Manager', 'Front Desk Manager', 'Restaurant Manager', 'Spa Manager'],
        children: [
            {
                displayName: 'Users',
                iconName: 'point',
                bgcolor: 'transparent',
                route: 'users',
            },
        ],
    },
    {
        displayName: 'Roles & Permissions',
        iconName: 'shield-check',
        bgcolor: 'warning',
        route: 'roles',
        roles: ['System Administrator', 'Hotel Admin', 'Tenant Admin']
    },
    {
        displayName: 'Permissions',
        iconName: 'key',
        bgcolor: 'info',
        route: 'permissions',
        roles: ['System Administrator']
    },
];