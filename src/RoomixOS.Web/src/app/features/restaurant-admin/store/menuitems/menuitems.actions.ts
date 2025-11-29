import { createActionGroup, props } from '@ngrx/store';
import { MenuItemResponse } from '../../../../api-client/models/menu-item-response';
import { CreateMenuItemRequest } from '../../../../api-client/models/create-menu-item-request';
import { UpdateMenuItemRequest } from '../../../../api-client/models/update-menu-item-request';

export const MenuItemsActions = createActionGroup({
  source: 'RestaurantAdmin/MenuItems',
  events: {
    'Load MenuItems': props<{ hotelId: string; restaurantId: string; menuId: string }>(),
    'Load MenuItems Success': props<{ menuId: string; items: MenuItemResponse[] }>(),
    'Load MenuItems Failure': props<{ menuId: string; error: string }>(),

    'Create MenuItem': props<{ hotelId: string; restaurantId: string; menuId: string; payload: CreateMenuItemRequest }>(),
    'Create MenuItem Success': props<{ menuId: string; item: MenuItemResponse }>(),
    'Create MenuItem Failure': props<{ menuId: string; error: string }>(),

    'Update MenuItem': props<{ hotelId: string; restaurantId: string; menuId: string; itemId: string; payload: UpdateMenuItemRequest }>(),
    'Update MenuItem Success': props<{ menuId: string; item: MenuItemResponse }>(),
    'Update MenuItem Failure': props<{ menuId: string; error: string }>(),
    'Delete MenuItem': props<{ hotelId: string; restaurantId: string; menuId: string; itemId: string }>(),
    'Delete MenuItem Success': props<{ menuId: string; itemId: string }>(),
    'Delete MenuItem Failure': props<{ menuId: string; error: string }>(),
    'Toggle MenuItem Availability': props<{ hotelId: string; restaurantId: string; menuId: string; itemId: string; isAvailable: boolean }>(),
    'Toggle MenuItem Availability Success': props<{ menuId: string; item: MenuItemResponse }>(),
    'Toggle MenuItem Availability Failure': props<{ menuId: string; error: string }>(),
  }
});


