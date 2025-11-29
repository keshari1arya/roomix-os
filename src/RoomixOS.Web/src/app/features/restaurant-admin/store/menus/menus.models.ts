import { MenuResponse } from '../../../../api-client/models/menu-response';

export interface MenusState {
  menusById: Record<string, MenuResponse>;
  ids: string[];
  loading: boolean;
  saving: boolean;
  error: string | null;
  lastLoadedHotelId: string | null;
  lastLoadedRestaurantId: string | null;
}

export const MENUS_FEATURE_KEY = 'restaurantAdminMenus';


