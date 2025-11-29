import { createFeatureSelector, createSelector } from '@ngrx/store';
import { MENUITEMS_FEATURE_KEY, MenuItemsState } from './menuitems.models';

export const selectMenuItemsState = createFeatureSelector<MenuItemsState>(MENUITEMS_FEATURE_KEY);

export const selectMenuItemsForMenu = (menuId: string) => createSelector(
  selectMenuItemsState,
  (state) => state.byMenuId[menuId] || { menuItemsById: {}, ids: [], loading: false, error: null }
);

export const selectMenuItemsListForMenu = (menuId: string) => createSelector(
  selectMenuItemsForMenu(menuId),
  (s) => s.ids.map(id => s.menuItemsById[id])
);

export const selectMenuItemsLoadingForMenu = (menuId: string) => createSelector(
  selectMenuItemsForMenu(menuId),
  (s) => s.loading
);


