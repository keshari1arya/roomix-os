import { Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { MenusService } from '../../../../api-client/services/menus.service';
import { MenusActions } from './menus.actions';
import { catchError, filter, map, mergeMap, of } from 'rxjs';
import { Store } from '@ngrx/store';
import { selectCurrentHotel } from '../../../../store/app.selectors';
import { HotelResponse } from '../../../../api-client/models/hotel-response';
import { MenuResponse } from '../../../../api-client/models/menu-response';
import { NotificationService } from '../../../../core/services/notification.service';
import { TranslateService } from '@ngx-translate/core';
import { MenuBulkUploadService } from 'src/app/api-client';

@Injectable()
export class MenusEffects {
  constructor(
    private actions$: Actions,
    private store: Store,
    private menusService: MenusService,
    private menuBulkUploadService: MenuBulkUploadService,
    private notificationService: NotificationService,
    private translate: TranslateService
  ) { }

  loadMenus$ = createEffect(() => this.actions$.pipe(
    ofType(MenusActions.loadMenus),
    mergeMap(({ hotelId, restaurantId }) =>
      this.menusService.apiHotelsHotelIdRestaurantsRestaurantIdMenusGet({ hotelId, restaurantId }).pipe(
        map((menus: MenuResponse[]) => MenusActions.loadMenusSuccess({ hotelId, restaurantId, menus })),
        catchError(err => of(MenusActions.loadMenusFailure({ error: err?.message || 'Load menus failed' })))
      )
    )
  ));

  createMenu$ = createEffect(() => this.actions$.pipe(
    ofType(MenusActions.createMenu),
    mergeMap(({ hotelId, restaurantId, payload }) =>
      this.menusService.apiHotelsHotelIdRestaurantsRestaurantIdMenusPost({ hotelId, restaurantId, body: payload }).pipe(
        (source$) => source$.pipe(
          map(menu => {
            this.notificationService.success('RESTAURANT.ADMIN.MENUS.MESSAGES.CREATED');
            return MenusActions.createMenuSuccess({ menu });
          }),
          catchError(err => {
            this.notificationService.error('RESTAURANT.ADMIN.MENUS.MESSAGES.CREATE_FAILED');
            return of(MenusActions.createMenuFailure({ error: err?.message || 'Create menu failed' }));
          })
        )
      )
    )
  ));

  updateMenu$ = createEffect(() => this.actions$.pipe(
    ofType(MenusActions.updateMenu),
    mergeMap(({ hotelId, restaurantId, menuId, payload }) =>
      this.menusService.apiHotelsHotelIdRestaurantsRestaurantIdMenusMenuIdPut({ hotelId, restaurantId, menuId, body: payload }).pipe(
        (source$) => source$.pipe(
          map(menu => {
            this.notificationService.success('RESTAURANT.ADMIN.MENUS.MESSAGES.UPDATED');
            return MenusActions.updateMenuSuccess({ menu });
          }),
          catchError(err => {
            this.notificationService.error('RESTAURANT.ADMIN.MENUS.MESSAGES.UPDATE_FAILED');
            return of(MenusActions.updateMenuFailure({ error: err?.message || 'Update menu failed' }));
          })
        )
      )
    )
  ));

  toggleActive$ = createEffect(() => this.actions$.pipe(
    ofType(MenusActions.toggleMenuActive),
    mergeMap(({ hotelId, restaurantId, menuId }) =>
      this.menusService.apiHotelsHotelIdRestaurantsRestaurantIdMenusMenuIdStatusPatch({ hotelId, restaurantId, menuId }).pipe(
        mergeMap(() => this.menusService.apiHotelsHotelIdRestaurantsRestaurantIdMenusMenuIdGet({ hotelId, restaurantId, menuId }).pipe(
          map(menu => {
            this.notificationService.success('RESTAURANT.ADMIN.MENUS.MESSAGES.STATUS_UPDATED');
            return MenusActions.toggleMenuActiveSuccess({ menu });
          })
        )),
        catchError(err => {
          this.notificationService.error('RESTAURANT.ADMIN.MENUS.MESSAGES.STATUS_UPDATE_FAILED');
          return of(MenusActions.toggleMenuActiveFailure({ error: err?.message || 'Toggle active failed' }));
        })
      )
    )
  ));

  // Bulk Upload Effects
  downloadTemplate$ = createEffect(() => this.actions$.pipe(
    ofType(MenusActions.downloadTemplate),
    mergeMap(({ hotelId, restaurantId }) =>
      this.menuBulkUploadService.apiHotelsHotelIdRestaurantsRestaurantIdMenusBulkUploadTemplateGet({ hotelId, restaurantId }).pipe(
        map((blob: Blob) => {
          // Create a download link and trigger download
          const url = window.URL.createObjectURL(blob);
          const link = document.createElement('a');
          link.href = url;
          link.download = `MenuBulkUpload_Template_${new Date().toISOString().split('T')[0]}.xlsx`;
          link.click();
          window.URL.revokeObjectURL(url);

          this.notificationService.success(this.translate.instant('RESTAURANT.ADMIN.MENUS.BULK_UPLOAD.NOTIFICATIONS.TEMPLATE_SUCCESS'));
          return MenusActions.downloadTemplateSuccess();
        }),
        catchError(err => {
          this.notificationService.error(this.translate.instant('RESTAURANT.ADMIN.MENUS.BULK_UPLOAD.NOTIFICATIONS.TEMPLATE_FAILURE'));
          return of(MenusActions.downloadTemplateFailure({ error: err?.message || 'Download template failed' }));
        })
      )
    )
  ));

  bulkUpload$ = createEffect(() => this.actions$.pipe(
    ofType(MenusActions.bulkUpload),
    mergeMap(({ hotelId, restaurantId, file, mode, validateOnly }) => {
      // Create FormData for multipart upload
      const formData = new FormData();
      formData.append('File', file);
      formData.append('Mode', mode.toString());
      formData.append('ValidateOnly', validateOnly.toString());

      return this.menuBulkUploadService.apiHotelsHotelIdRestaurantsRestaurantIdMenusBulkUploadPost({
        hotelId,
        restaurantId,
        body: { File: file, Mode: mode, ValidateOnly: validateOnly }
      }).pipe(
        map(response => {
          const successMessage = response.message ||
            this.translate.instant('RESTAURANT.ADMIN.MENUS.BULK_UPLOAD.NOTIFICATIONS.SUCCESS');
          const warningMessage = response.message ||
            this.translate.instant('RESTAURANT.ADMIN.MENUS.BULK_UPLOAD.NOTIFICATIONS.WARNING');

          if (response.success) {
            this.notificationService.success(successMessage);
          } else {
            this.notificationService.warning(warningMessage);
          }
          return MenusActions.bulkUploadSuccess({ response });
        }),
        catchError(err => {
          const errorMessage = err?.error?.message || err?.message ||
            this.translate.instant('RESTAURANT.ADMIN.MENUS.BULK_UPLOAD.NOTIFICATIONS.FAILURE');
          this.notificationService.error(errorMessage);
          return of(MenusActions.bulkUploadFailure({ error: err?.message || 'Bulk upload failed' }));
        })
      );
    })
  ));

  // Reload menus after successful bulk upload (if not validate-only)
  reloadAfterBulkUpload$ = createEffect(() => this.actions$.pipe(
    ofType(MenusActions.bulkUploadSuccess),
    filter(({ response }) => !response.success || (response.statistics?.menusCreated ?? 0) > 0 || (response.statistics?.menusUpdated ?? 0) > 0),
    mergeMap(() =>
      this.store.select(selectCurrentHotel).pipe(
        filter((h: HotelResponse | null): h is HotelResponse => !!h && !!h.id),
        map((h: HotelResponse) => {
          // Note: We need the restaurantId here, but it's not in the state
          // This will be handled by the component dispatching loadMenus explicitly
          return { type: 'noop' }; // Return a no-op action
        })
      )
    )
  ), { dispatch: false });

  // Load menus when current hotel changes
  // loadOnHotelChange$ = createEffect(() =>
  //   this.store.select(selectCurrentHotel).pipe(
  //     filter((h: HotelResponse | null): h is HotelResponse => !!h && !!h.id),
  //     distinctUntilChanged((a, b) => a!.id === b!.id),
  //     map((h: HotelResponse) => MenusActions.loadMenus({ hotelId: h.id }))
  //   )
  // );
}
