import { createReducer, on } from '@ngrx/store';
import { MenusActions } from './menus.actions';
import { MENUS_FEATURE_KEY, MenusState } from './menus.models';
import { MenuResponse } from '../../../../api-client/models/menu-response';

export const initialState: MenusState = {
  menusById: {},
  ids: [],
  loading: false,
  saving: false,
  error: null,
  lastLoadedHotelId: null,
  lastLoadedRestaurantId: null
};

export const menusReducer = createReducer(
  initialState,
  on(MenusActions.loadMenus, (state) => ({ ...state, loading: true, error: null })),
  on(MenusActions.loadMenusSuccess, (state, { hotelId, restaurantId, menus }) => {
    const menusById: Record<string, MenuResponse> = {};
    for (const m of menus) {
      if (m.id) {
        menusById[m.id] = m;
      }
    }
    const ids = menus.map(m => m.id!).filter(Boolean) as string[];
    return { ...state, loading: false, menusById, ids, lastLoadedHotelId: hotelId, lastLoadedRestaurantId: restaurantId };
  }),
  on(MenusActions.loadMenusFailure, (state, { error }) => ({ ...state, loading: false, error })),

  on(MenusActions.createMenu, (state) => ({ ...state, saving: true })),
  on(MenusActions.createMenuSuccess, (state, { menu }) => {
    if (!menu.id || state.ids.includes(menu.id)) return state;
    return {
      ...state,
      saving: false,
      menusById: { ...state.menusById, [menu.id]: menu },
      ids: [...state.ids, menu.id]
    };
  }),
  on(MenusActions.createMenuFailure, (state, { error }) => ({ ...state, saving: false, error })),
  on(MenusActions.updateMenu, (state) => ({ ...state, saving: true })),
  on(MenusActions.updateMenuSuccess, (state, { menu }) => ({
    ...state,
    saving: false,
    menusById: menu.id ? { ...state.menusById, [menu.id]: menu } : state.menusById
  })),
  on(MenusActions.updateMenuFailure, (state, { error }) => ({ ...state, saving: false, error })),

  // Bulk Upload
  on(MenusActions.bulkUpload, (state) => ({ ...state, saving: true, error: null })),
  on(MenusActions.bulkUploadSuccess, (state) => ({ ...state, saving: false })),
  on(MenusActions.bulkUploadFailure, (state, { error }) => ({ ...state, saving: false, error }))
);

export const MENUS_FEATURE = MENUS_FEATURE_KEY;


