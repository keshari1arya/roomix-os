/**
 * Utility functions for menu-related operations
 */

/**
 * Menu type enum values (matching backend MenuType enum)
 */
export enum MenuType {
    Breakfast = 0,
    Lunch = 1,
    Dinner = 2,
    AllDay = 3,
    RoomService = 4
}

/**
 * Menu type key names for i18n translation
 */
export const MENU_TYPE_KEYS = {
    [MenuType.Breakfast]: 'BREAKFAST',
    [MenuType.Lunch]: 'LUNCH',
    [MenuType.Dinner]: 'DINNER',
    [MenuType.AllDay]: 'ALL_DAY',
    [MenuType.RoomService]: 'ROOM_SERVICE'
} as const;

/**
 * Get i18n translation key for menu type
 * @param menuType - The numeric menu type value
 * @returns i18n translation key for the menu type
 */
export function getMenuTypeI18nKey(menuType: number): string {
    const key = MENU_TYPE_KEYS[menuType as MenuType];
    return key ? `RESTAURANT.MENU.TYPE.${key}` : 'RESTAURANT.MENU.TYPE.MENU';
}

/**
 * Get human-readable label for menu type
 * @param menuType - The numeric menu type value
 * @returns Human-readable label for the menu type
 */
export function getMenuTypeLabel(menuType: number): string {
    switch (menuType) {
        case MenuType.Breakfast:
            return 'Breakfast';
        case MenuType.Lunch:
            return 'Lunch';
        case MenuType.Dinner:
            return 'Dinner';
        case MenuType.AllDay:
            return 'All Day';
        case MenuType.RoomService:
            return 'Room Service';
        default:
            return 'Menu';
    }
}

/**
 * Get menu type icon based on the type
 * @param menuType - The numeric menu type value
 * @returns Material icon name for the menu type
 */
export function getMenuTypeIcon(menuType: number): string {
    switch (menuType) {
        case MenuType.Breakfast:
            return 'free_breakfast';
        case MenuType.Lunch:
            return 'lunch_dining';
        case MenuType.Dinner:
            return 'dinner_dining';
        case MenuType.AllDay:
            return 'schedule';
        case MenuType.RoomService:
            return 'room_service';
        default:
            return 'restaurant_menu';
    }
}

/**
 * Get menu type color theme based on the type
 * @param menuType - The numeric menu type value
 * @returns CSS color class or hex color for the menu type
 */
export function getMenuTypeColor(menuType: number): string {
    switch (menuType) {
        case MenuType.Breakfast:
            return '#FFB74D'; // Orange
        case MenuType.Lunch:
            return '#4CAF50'; // Green
        case MenuType.Dinner:
            return '#9C27B0'; // Purple
        case MenuType.AllDay:
            return '#2196F3'; // Blue
        case MenuType.RoomService:
            return '#F44336'; // Red
        default:
            return '#757575'; // Grey
    }
}

/**
 * Get menu type CSS class for styling
 * @param menuType - The numeric menu type value
 * @returns CSS class name for the menu type
 */
export function getMenuTypeCssClass(menuType: number): string {
    switch (menuType) {
        case MenuType.Breakfast:
            return 'menu-type-breakfast';
        case MenuType.Lunch:
            return 'menu-type-lunch';
        case MenuType.Dinner:
            return 'menu-type-dinner';
        case MenuType.AllDay:
            return 'menu-type-all-day';
        case MenuType.RoomService:
            return 'menu-type-room-service';
        default:
            return 'menu-type-default';
    }
}

/**
 * Get menu type background CSS class (for headers, cards, etc.)
 * @param menuType - The numeric menu type value
 * @returns Background CSS class name for the menu type
 */
export function getMenuTypeBgClass(menuType: number): string {
    switch (menuType) {
        case MenuType.Breakfast:
            return 'bg-primary';
        case MenuType.Lunch:
            return 'bg-error';
        case MenuType.Dinner:
            return 'bg-warning';
        case MenuType.AllDay:
            return 'bg-success';
        case MenuType.RoomService:
            return 'bg-secondary';
        default:
            return 'bg-primary';
    }
}

/**
 * Check if a menu type is available at a specific time
 * @param menuType - The numeric menu type value
 * @param currentHour - Current hour (0-23)
 * @returns True if the menu type should be available at this time
 */
export function isMenuTypeAvailableAtTime(menuType: number, currentHour: number): boolean {
    switch (menuType) {
        case MenuType.Breakfast:
            return currentHour >= 6 && currentHour < 11; // 6 AM - 11 AM
        case MenuType.Lunch:
            return currentHour >= 11 && currentHour < 15; // 11 AM - 3 PM
        case MenuType.Dinner:
            return currentHour >= 17 && currentHour < 22; // 5 PM - 10 PM
        case MenuType.AllDay:
            return true; // Always available
        case MenuType.RoomService:
            return true; // Always available
        default:
            return false;
    }
}

/**
 * Get all available menu types for a specific time
 * @param currentHour - Current hour (0-23)
 * @returns Array of menu types that are available at this time
 */
export function getAvailableMenuTypesAtTime(currentHour: number): MenuType[] {
    const allTypes = [
        MenuType.Breakfast,
        MenuType.Lunch,
        MenuType.Dinner,
        MenuType.AllDay,
        MenuType.RoomService
    ];

    return allTypes.filter(type => isMenuTypeAvailableAtTime(type, currentHour));
}
