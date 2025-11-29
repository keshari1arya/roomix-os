import { createActionGroup, emptyProps, props } from '@ngrx/store';
import { MenuResponse } from '../../../../api-client/models/menu-response';
import { CreateMenuRequest } from '../../../../api-client/models/create-menu-request';
import { UpdateMenuRequest } from '../../../../api-client/models/update-menu-request';
import { BulkMenuUploadResponse } from '../../../../api-client/models/bulk-menu-upload-response';
import { BulkUploadMode } from '../../../../api-client/models/bulk-upload-mode';

export const MenusActions = createActionGroup({
  source: 'RestaurantAdmin/Menus',
  events: {
    // Updated with restaurant context
    'Load Menus': props<{ hotelId: string; restaurantId: string }>(),
    'Load Menus Success': props<{ hotelId: string; restaurantId: string; menus: MenuResponse[] }>(),
    'Load Menus Failure': props<{ error: string }>(),

    'Create Menu': props<{ hotelId: string; restaurantId: string; payload: CreateMenuRequest }>(),
    'Create Menu Success': props<{ menu: MenuResponse }>(),
    'Create Menu Failure': props<{ error: string }>(),

    'Update Menu': props<{ hotelId: string; restaurantId: string; menuId: string; payload: UpdateMenuRequest }>(),
    'Update Menu Success': props<{ menu: MenuResponse }>(),
    'Update Menu Failure': props<{ error: string }>(),

    'Toggle Menu Active': props<{ hotelId: string; restaurantId: string; menuId: string }>(),
    'Toggle Menu Active Success': props<{ menu: MenuResponse }>(),
    'Toggle Menu Active Failure': props<{ error: string }>(),

    // Bulk Upload
    'Download Template': props<{ hotelId: string; restaurantId: string }>(),
    'Download Template Success': emptyProps(),
    'Download Template Failure': props<{ error: string }>(),

    'Bulk Upload': props<{ hotelId: string; restaurantId: string; file: File; mode: BulkUploadMode; validateOnly: boolean }>(),
    'Bulk Upload Success': props<{ response: BulkMenuUploadResponse }>(),
    'Bulk Upload Failure': props<{ error: string }>(),
  }
});


