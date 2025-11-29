import { createFeatureSelector, createSelector } from '@ngrx/store';
import { MENUS_FEATURE_KEY, MenusState } from './menus.models';

export const selectMenusState = createFeatureSelector<MenusState>(MENUS_FEATURE_KEY);

export const selectMenusLoading = createSelector(
  selectMenusState,
  (state) => state.loading
);

export const selectMenusError = createSelector(
  selectMenusState,
  (state) => state.error
);

export const selectMenuIds = createSelector(
  selectMenusState,
  (state) => state.ids
);

export const selectMenusEntities = createSelector(
  selectMenusState,
  (state) => state.menusById
);

export const selectMenusList = createSelector(
  selectMenuIds,
  selectMenusEntities,
  (ids, entities) => ids.map(id => entities[id])
);

export const selectMenuById = (menuId: string) => createSelector(
  selectMenusEntities,
  (entities) => entities[menuId]
);


