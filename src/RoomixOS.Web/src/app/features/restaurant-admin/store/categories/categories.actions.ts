import { createActionGroup, props } from '@ngrx/store';
import { Category } from './categories.models';

export const CategoriesActions = createActionGroup({
  source: 'RestaurantAdmin/Categories',
  events: {
    'Load Categories': props<{ hotelId: string; restaurantId: string; menuId: string }>(),
    'Load Categories Success': props<{ menuId: string; categories: Category[] }>(),
    'Load Categories Failure': props<{ menuId: string; error: string }>(),

    'Create Category': props<{ hotelId: string; restaurantId: string; menuId: string; payload: any }>(),
    'Create Category Success': props<{ menuId: string; category: Category }>(),
    'Create Category Failure': props<{ menuId: string; error: string }>(),

    'Update Category': props<{ hotelId: string; restaurantId: string; menuId: string; categoryId: string; payload: any }>(),
    'Update Category Success': props<{ menuId: string; category: Category }>(),
    'Update Category Failure': props<{ menuId: string; error: string }>(),

    'Delete Category': props<{ hotelId: string; restaurantId: string; menuId: string; categoryId: string }>(),
    'Delete Category Success': props<{ menuId: string; categoryId: string }>(),
    'Delete Category Failure': props<{ menuId: string; error: string }>(),
  }
});


