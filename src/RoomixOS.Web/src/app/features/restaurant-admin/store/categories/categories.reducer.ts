import { createReducer, on } from '@ngrx/store';
import { CategoriesActions } from './categories.actions';
import { CATEGORIES_FEATURE_KEY, CategoriesState, initialCategoriesState, initialPerMenuState } from './categories.models';

export const categoriesReducer = createReducer(
  initialCategoriesState,
  on(CategoriesActions.loadCategories, (state, { menuId }) => ({
    ...state,
    byMenuId: {
      ...state.byMenuId,
      [menuId]: { ...(state.byMenuId[menuId] || initialPerMenuState), loading: true, error: null }
    }
  })),
  on(CategoriesActions.loadCategoriesSuccess, (state, { menuId, categories }) => {
    const categoriesById = categories.reduce((acc, c) => { if (c.id) { (acc as any)[c.id] = c; } return acc; }, {} as Record<string, any>);
    const ids = categories.map(c => c.id!).filter(Boolean) as string[];
    return {
      ...state,
      byMenuId: {
        ...state.byMenuId,
        [menuId]: { categoriesById, ids, loading: false, saving: false, error: null }
      }
    };
  }),
  on(CategoriesActions.loadCategoriesFailure, (state, { menuId, error }) => ({
    ...state,
    byMenuId: {
      ...state.byMenuId,
      [menuId]: { ...(state.byMenuId[menuId] || initialPerMenuState), loading: false, error }
    }
  })),
  on(CategoriesActions.createCategorySuccess, (state, { menuId, category }) => {
    const s = state.byMenuId[menuId] || initialPerMenuState;
    if (!category.id || s.ids.includes(category.id)) return state;
    return {
      ...state,
      byMenuId: {
        ...state.byMenuId,
        [menuId]: {
          ...s,
          saving: false,
          categoriesById: { ...s.categoriesById, [category.id]: category },
          ids: [...s.ids, category.id]
        }
      }
    };
  }),
  on(CategoriesActions.createCategory, (state, { menuId }) => ({
    ...state,
    byMenuId: {
      ...state.byMenuId,
      [menuId]: { ...(state.byMenuId[menuId] || initialPerMenuState), saving: true }
    }
  })),
  on(CategoriesActions.createCategoryFailure, (state, { menuId, error }) => ({
    ...state,
    byMenuId: {
      ...state.byMenuId,
      [menuId]: { ...(state.byMenuId[menuId] || initialPerMenuState), saving: false, error }
    }
  })),
  on(CategoriesActions.updateCategory, (state, { menuId }) => ({
    ...state,
    byMenuId: {
      ...state.byMenuId,
      [menuId]: { ...(state.byMenuId[menuId] || initialPerMenuState), saving: true }
    }
  })),
  on(CategoriesActions.updateCategorySuccess, (state, { menuId, category }) => {
    const s = state.byMenuId[menuId] || initialPerMenuState;
    return {
      ...state,
      byMenuId: {
        ...state.byMenuId,
        [menuId]: {
          ...s,
          saving: false,
          categoriesById: category.id ? { ...s.categoriesById, [category.id]: category } : s.categoriesById
        }
      }
    };
  }),
  on(CategoriesActions.updateCategoryFailure, (state, { menuId, error }) => ({
    ...state,
    byMenuId: {
      ...state.byMenuId,
      [menuId]: { ...(state.byMenuId[menuId] || initialPerMenuState), saving: false, error }
    }
  })),
  on(CategoriesActions.deleteCategorySuccess, (state, { menuId, categoryId }) => {
    const s = state.byMenuId[menuId] || initialPerMenuState;
    const { [categoryId]: removed, ...rest } = s.categoriesById;
    return {
      ...state,
      byMenuId: {
        ...state.byMenuId,
        [menuId]: {
          ...s,
          categoriesById: rest,
          ids: s.ids.filter(id => id !== categoryId)
        }
      }
    };
  })
);

export const CATEGORIES_FEATURE = CATEGORIES_FEATURE_KEY;


