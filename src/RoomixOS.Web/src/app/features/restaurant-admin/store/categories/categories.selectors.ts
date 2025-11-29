import { createFeatureSelector, createSelector } from '@ngrx/store';
import { CATEGORIES_FEATURE_KEY, CategoriesState } from './categories.models';

export const selectCategoriesState = createFeatureSelector<CategoriesState>(CATEGORIES_FEATURE_KEY);

export const selectCategoriesForMenu = (menuId: string) => createSelector(
  selectCategoriesState,
  (state) => state.byMenuId[menuId] || { categoriesById: {}, ids: [], loading: false, error: null }
);

export const selectCategoriesListForMenu = (menuId: string) => createSelector(
  selectCategoriesForMenu(menuId),
  (s) => s.ids.map(id => s.categoriesById[id])
);

export const selectCategoriesLoadingForMenu = (menuId: string) => createSelector(
  selectCategoriesForMenu(menuId),
  (s) => s.loading
);


