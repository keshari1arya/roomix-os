import { createReducer, on } from '@ngrx/store';
import { MenuItemsActions } from './menuitems.actions';
import { MENUITEMS_FEATURE_KEY, MenuItemsState, initialMenuItemsState, initialPerMenuItemsState } from './menuitems.models';

export const menuitemsReducer = createReducer(
  initialMenuItemsState,
  on(MenuItemsActions.loadMenuItems, (state, { menuId }) => ({
    ...state,
    byMenuId: {
      ...state.byMenuId,
      [menuId]: { ...(state.byMenuId[menuId] || initialPerMenuItemsState), loading: true, error: null }
    }
  })),
  on(MenuItemsActions.loadMenuItemsSuccess, (state, { menuId, items }) => {
    const menuItemsById: Record<string, NonNullable<typeof items[number]>> = {};
    for (const i of items) {
      if (i.id) {
        menuItemsById[i.id] = i as NonNullable<typeof items[number]>;
      }
    }
    const ids = items.map(i => i.id!).filter(Boolean) as string[];
    return {
      ...state,
      byMenuId: {
        ...state.byMenuId,
        [menuId]: { menuItemsById, ids, loading: false, saving: false, error: null }
      }
    };
  }),
  on(MenuItemsActions.toggleMenuItemAvailabilitySuccess, (state, { menuId, item }) => {
    const s = state.byMenuId[menuId] || initialPerMenuItemsState;
    return {
      ...state,
      byMenuId: {
        ...state.byMenuId,
        [menuId]: {
          ...s,
          menuItemsById: item.id ? { ...s.menuItemsById, [item.id]: item } : s.menuItemsById
        }
      }
    };
  }),
  on(MenuItemsActions.loadMenuItemsFailure, (state, { menuId, error }) => ({
    ...state,
    byMenuId: {
      ...state.byMenuId,
      [menuId]: { ...(state.byMenuId[menuId] || initialPerMenuItemsState), loading: false, error }
    }
  })),
  // saving start for create
  on(MenuItemsActions.createMenuItem, (state, { menuId }) => ({
    ...state,
    byMenuId: {
      ...state.byMenuId,
      [menuId]: { ...(state.byMenuId[menuId] || initialPerMenuItemsState), saving: true }
    }
  })),
  on(MenuItemsActions.createMenuItemSuccess, (state, { menuId, item }) => {
    const s = state.byMenuId[menuId] || initialPerMenuItemsState;
    if (!item.id || s.ids.includes(item.id)) return state;
    return {
      ...state,
      byMenuId: {
        ...state.byMenuId,
        [menuId]: {
          ...s,
          saving: false,
          menuItemsById: { ...s.menuItemsById, [item.id]: item },
          ids: [...s.ids, item.id]
        }
      }
    };
  }),
  on(MenuItemsActions.createMenuItemFailure, (state, { menuId, error }) => ({
    ...state,
    byMenuId: {
      ...state.byMenuId,
      [menuId]: { ...(state.byMenuId[menuId] || initialPerMenuItemsState), saving: false, error }
    }
  })),
  // saving start for update
  on(MenuItemsActions.updateMenuItem, (state, { menuId }) => ({
    ...state,
    byMenuId: {
      ...state.byMenuId,
      [menuId]: { ...(state.byMenuId[menuId] || initialPerMenuItemsState), saving: true }
    }
  })),
  on(MenuItemsActions.updateMenuItemSuccess, (state, { menuId, item }) => {
    const s = state.byMenuId[menuId] || initialPerMenuItemsState;
    return {
      ...state,
      byMenuId: {
        ...state.byMenuId,
        [menuId]: {
          ...s,
          saving: false,
          menuItemsById: item.id ? { ...s.menuItemsById, [item.id]: item } : s.menuItemsById
        }
      }
    };
  }),
  on(MenuItemsActions.updateMenuItemFailure, (state, { menuId, error }) => ({
    ...state,
    byMenuId: {
      ...state.byMenuId,
      [menuId]: { ...(state.byMenuId[menuId] || initialPerMenuItemsState), saving: false, error }
    }
  })),
  on(MenuItemsActions.deleteMenuItemSuccess, (state, { menuId, itemId }) => {
    const s = state.byMenuId[menuId] || initialPerMenuItemsState;
    const { [itemId]: removed, ...rest } = s.menuItemsById as Record<string, any>;
    return {
      ...state,
      byMenuId: {
        ...state.byMenuId,
        [menuId]: {
          ...s,
          menuItemsById: rest,
          ids: s.ids.filter(id => id !== itemId)
        }
      }
    };
  })
);

export const MENUITEMS_FEATURE = MENUITEMS_FEATURE_KEY;



