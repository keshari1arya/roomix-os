import { inject, Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { MenusService } from '../../../../api-client/services/menus.service';
import { CategoriesActions } from './categories.actions';
import { catchError, map, mergeMap, of } from 'rxjs';
import { NotificationService } from '../../../../core/services/notification.service';

@Injectable()
export class CategoriesEffects {
  constructor(
    private actions$: Actions,
    private menusApi: MenusService,
    private notificationService: NotificationService
  ) { }

  load$ = createEffect(() => this.actions$.pipe(
    ofType(CategoriesActions.loadCategories),
    mergeMap(({ hotelId, restaurantId, menuId }) =>
      this.menusApi.apiHotelsHotelIdRestaurantsRestaurantIdMenusMenuIdCategoriesGet({ hotelId, restaurantId, menuId }).pipe(
        map(categories => CategoriesActions.loadCategoriesSuccess({ menuId, categories })),
        catchError(err => of(CategoriesActions.loadCategoriesFailure({ menuId, error: err?.message || 'Load categories failed' })))
      )
    )
  ));

  create$ = createEffect(() => this.actions$.pipe(
    ofType(CategoriesActions.createCategory),
    mergeMap(({ hotelId, restaurantId, menuId, payload }) =>
      this.menusApi.apiHotelsHotelIdRestaurantsRestaurantIdMenusMenuIdCategoriesPost({ hotelId, restaurantId, menuId, body: payload }).pipe(
        (source$) => source$.pipe(
          map(category => {
            this.notificationService.success('RESTAURANT.ADMIN.CATEGORIES.MESSAGES.CREATED');
            return CategoriesActions.createCategorySuccess({ menuId, category });
          }),
          catchError(err => {
            this.notificationService.error('RESTAURANT.ADMIN.CATEGORIES.MESSAGES.CREATE_FAILED');
            return of(CategoriesActions.createCategoryFailure({ menuId, error: err?.message || 'Create category failed' }));
          })
        )
      )
    )
  ));

  update$ = createEffect(() => this.actions$.pipe(
    ofType(CategoriesActions.updateCategory),
    mergeMap(({ hotelId, restaurantId, menuId, categoryId, payload }) =>
      this.menusApi.apiHotelsHotelIdRestaurantsRestaurantIdMenusMenuIdCategoriesCategoryIdPut({ hotelId, restaurantId, menuId, categoryId, body: payload }).pipe(
        (source$) => source$.pipe(
          map(category => {
            this.notificationService.success('RESTAURANT.ADMIN.CATEGORIES.MESSAGES.UPDATED');
            return CategoriesActions.updateCategorySuccess({ menuId, category });
          }),
          catchError(err => {
            this.notificationService.error('RESTAURANT.ADMIN.CATEGORIES.MESSAGES.UPDATE_FAILED');
            return of(CategoriesActions.updateCategoryFailure({ menuId, error: err?.message || 'Update category failed' }));
          })
        )
      )
    )
  ));

  delete$ = createEffect(() => this.actions$.pipe(
    ofType(CategoriesActions.deleteCategory),
    mergeMap(({ hotelId, restaurantId, menuId, categoryId }) =>
      this.menusApi.apiHotelsHotelIdRestaurantsRestaurantIdMenusMenuIdCategoriesCategoryIdDelete({ hotelId, restaurantId, menuId, categoryId }).pipe(
        (source$) => source$.pipe(
          map(() => {
            this.notificationService.success('RESTAURANT.ADMIN.CATEGORIES.MESSAGES.DELETED');
            return CategoriesActions.deleteCategorySuccess({ menuId, categoryId });
          }),
          catchError(err => {
            this.notificationService.error('RESTAURANT.ADMIN.CATEGORIES.MESSAGES.DELETE_FAILED');
            return of(CategoriesActions.deleteCategoryFailure({ menuId, error: err?.message || 'Delete category failed' }));
          })
        )
      )
    )
  ));
}


