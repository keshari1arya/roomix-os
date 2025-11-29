import { MenuCategoryResponse } from '../../../../api-client/models/menu-category-response';

export type Category = MenuCategoryResponse;

export interface CategoriesPerMenuState {
  categoriesById: Record<string, Category>;
  ids: string[];
  loading: boolean;
  saving: boolean;
  error: string | null;
}

export interface CategoriesState {
  byMenuId: Record<string, CategoriesPerMenuState>;
}

export const CATEGORIES_FEATURE_KEY = 'restaurantAdminCategories';

export const initialPerMenuState: CategoriesPerMenuState = {
  categoriesById: {},
  ids: [],
  loading: false,
  saving: false,
  error: null
};

export const initialCategoriesState: CategoriesState = {
  byMenuId: {}
};


