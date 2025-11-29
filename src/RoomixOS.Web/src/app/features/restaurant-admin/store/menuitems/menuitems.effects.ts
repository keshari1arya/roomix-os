import { inject, Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { MenusService } from '../../../../api-client/services/menus.service';
import { MenuItemsActions } from './menuitems.actions';
import { catchError, map, mergeMap, of } from 'rxjs';
import { NotificationService } from '../../../../core/services/notification.service';

@Injectable()
export class MenuItemsEffects {
  constructor(
    private actions$: Actions,
    private menusApi: MenusService,
    private notificationService: NotificationService
  ) { }

  load$ = createEffect(() => this.actions$.pipe(
    ofType(MenuItemsActions.loadMenuItems),
    mergeMap(({ hotelId, restaurantId, menuId }) =>
      this.menusApi.apiHotelsHotelIdRestaurantsRestaurantIdMenusMenuIdItemsGet({ hotelId, restaurantId, menuId }).pipe(
        map(items => MenuItemsActions.loadMenuItemsSuccess({ menuId, items })),
        catchError(err => of(MenuItemsActions.loadMenuItemsFailure({ menuId, error: err?.message || 'Load items failed' })))
      )
    )
  ));

  create$ = createEffect(() => this.actions$.pipe(
    ofType(MenuItemsActions.createMenuItem),
    mergeMap(({ hotelId, restaurantId, menuId, payload }) =>
      this.menusApi.apiHotelsHotelIdRestaurantsRestaurantIdMenusMenuIdItemsPost({ hotelId, restaurantId, menuId, body: payload }).pipe(
        (source$) => source$.pipe(
          map(item => {
            this.notificationService.success('RESTAURANT.ADMIN.MENUITEMS.MESSAGES.CREATED');
            return MenuItemsActions.createMenuItemSuccess({ menuId, item });
          }),
          catchError(err => {
            this.notificationService.error('RESTAURANT.ADMIN.MENUITEMS.MESSAGES.CREATE_FAILED');
            return of(MenuItemsActions.createMenuItemFailure({ menuId, error: err?.message || 'Create item failed' }));
          })
        )
      )
    )
  ));

  update$ = createEffect(() => this.actions$.pipe(
    ofType(MenuItemsActions.updateMenuItem),
    mergeMap(({ hotelId, restaurantId, menuId, itemId, payload }) =>
      this.menusApi.apiHotelsHotelIdRestaurantsRestaurantIdMenusMenuIdItemsItemIdPut({ hotelId, restaurantId, menuId, itemId, body: payload }).pipe(
        (source$) => source$.pipe(
          map(item => {
            this.notificationService.success('RESTAURANT.ADMIN.MENUITEMS.MESSAGES.UPDATED');
            return MenuItemsActions.updateMenuItemSuccess({ menuId, item });
          }),
          catchError(err => {
            this.notificationService.error('RESTAURANT.ADMIN.MENUITEMS.MESSAGES.UPDATE_FAILED');
            return of(MenuItemsActions.updateMenuItemFailure({ menuId, error: err?.message || 'Update item failed' }));
          })
        )
      )
    )
  ));

  delete$ = createEffect(() => this.actions$.pipe(
    ofType(MenuItemsActions.deleteMenuItem),
    mergeMap(({ hotelId, restaurantId, menuId, itemId }) =>
      this.menusApi.apiHotelsHotelIdRestaurantsRestaurantIdMenusMenuIdItemsItemIdDelete({ hotelId, restaurantId, menuId, itemId }).pipe(
        (source$) => source$.pipe(
          map(() => {
            this.notificationService.success('RESTAURANT.ADMIN.MENUITEMS.MESSAGES.DELETED');
            return MenuItemsActions.deleteMenuItemSuccess({ menuId, itemId });
          }),
          catchError(err => {
            this.notificationService.error('RESTAURANT.ADMIN.MENUITEMS.MESSAGES.DELETE_FAILED');
            return of(MenuItemsActions.deleteMenuItemFailure({ menuId, error: err?.message || 'Delete item failed' }));
          })
        )
      )
    )
  ));

  toggleAvailability$ = createEffect(() => this.actions$.pipe(
    ofType(MenuItemsActions.toggleMenuItemAvailability),
    mergeMap(({ hotelId, restaurantId, menuId, itemId, isAvailable }) =>
      this.menusApi.apiHotelsHotelIdRestaurantsRestaurantIdMenusMenuIdItemsItemIdAvailabilityPatch({ hotelId, restaurantId, menuId, itemId, isAvailable }).pipe(
        (source$) => source$.pipe(
          map(item => {
            this.notificationService.success('RESTAURANT.ADMIN.MENUITEMS.MESSAGES.AVAILABILITY_UPDATED');
            return MenuItemsActions.toggleMenuItemAvailabilitySuccess({ menuId, item });
          }),
          catchError(err => {
            this.notificationService.error('RESTAURANT.ADMIN.MENUITEMS.MESSAGES.AVAILABILITY_UPDATE_FAILED');
            return of(MenuItemsActions.toggleMenuItemAvailabilityFailure({ menuId, error: err?.message || 'Toggle availability failed' }));
          })
        )
      )
    )
  ));
}



