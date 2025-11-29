import { MenuItemResponse } from '../../../../api-client/models/menu-item-response';

export type MenuItem = MenuItemResponse;

export interface MenuItemsPerMenuState {
  menuItemsById: Record<string, MenuItem>;
  ids: string[];
  loading: boolean;
  saving: boolean;
  error: string | null;
}

export interface MenuItemsState {
  byMenuId: Record<string, MenuItemsPerMenuState>;
}

export const MENUITEMS_FEATURE_KEY = 'restaurantAdminMenuItems';

export const initialPerMenuItemsState: MenuItemsPerMenuState = {
  menuItemsById: {},
  ids: [],
  loading: false,
  saving: false,
  error: null
};

export const initialMenuItemsState: MenuItemsState = {
  byMenuId: {}
};


