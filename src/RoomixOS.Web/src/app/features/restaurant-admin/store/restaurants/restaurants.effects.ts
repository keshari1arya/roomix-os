import { Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { of } from 'rxjs';
import { map, catchError, switchMap } from 'rxjs/operators';

import { RestaurantsActions } from './restaurants.actions';
import { RestaurantsService } from '../../../../api-client/services/restaurants.service';
import { GuestRestaurantService } from '../../../../api-client/services/guest-restaurant.service';
import { map as rxjsMap } from 'rxjs/operators';

@Injectable()
export class RestaurantsEffects {

  constructor(
    private actions$: Actions,
    private restaurantsService: RestaurantsService,
    private guestRestaurantService: GuestRestaurantService
  ) {}

  // Admin Restaurant Management Effects
  loadRestaurants$ = createEffect(() =>
    this.actions$.pipe(
      ofType(RestaurantsActions.loadRestaurants),
      switchMap(({ hotelId }) =>
        this.restaurantsService.apiHotelsHotelIdRestaurantsGet({ hotelId }).pipe(
          map(restaurants => RestaurantsActions.loadRestaurantsSuccess({ restaurants })),
          catchError(error => of(RestaurantsActions.loadRestaurantsFailure({ 
            error: error.message || 'Failed to load restaurants' 
          })))
        )
      )
    )
  );

  createRestaurant$ = createEffect(() =>
    this.actions$.pipe(
      ofType(RestaurantsActions.createRestaurant),
      switchMap(({ hotelId, restaurant }) =>
        this.restaurantsService.apiHotelsHotelIdRestaurantsPost({ hotelId, body: restaurant }).pipe(
          map(createdRestaurant => RestaurantsActions.createRestaurantSuccess({ restaurant: createdRestaurant })),
          catchError(error => of(RestaurantsActions.createRestaurantFailure({ 
            error: error.message || 'Failed to create restaurant' 
          })))
        )
      )
    )
  );

  updateRestaurant$ = createEffect(() =>
    this.actions$.pipe(
      ofType(RestaurantsActions.updateRestaurant),
      switchMap(({ hotelId, restaurantId, restaurant }) =>
        this.restaurantsService.apiHotelsHotelIdRestaurantsRestaurantIdPut({ hotelId, restaurantId, body: restaurant }).pipe(
          map(updatedRestaurant => RestaurantsActions.updateRestaurantSuccess({ restaurant: updatedRestaurant })),
          catchError(error => of(RestaurantsActions.updateRestaurantFailure({ 
            error: error.message || 'Failed to update restaurant' 
          })))
        )
      )
    )
  );

  deleteRestaurant$ = createEffect(() =>
    this.actions$.pipe(
      ofType(RestaurantsActions.deleteRestaurant),
      switchMap(({ hotelId, restaurantId }) =>
        this.restaurantsService.apiHotelsHotelIdRestaurantsRestaurantIdDelete({ hotelId, restaurantId }).pipe(
          rxjsMap(() => RestaurantsActions.deleteRestaurantSuccess({ restaurantId })),
          catchError(error => of(RestaurantsActions.deleteRestaurantFailure({ 
            error: error.message || 'Failed to delete restaurant' 
          })))
        )
      )
    )
  );

  toggleRestaurantStatus$ = createEffect(() =>
    this.actions$.pipe(
      ofType(RestaurantsActions.toggleRestaurantStatus),
      switchMap(({ hotelId, restaurantId, isActive }) =>
        this.restaurantsService.apiHotelsHotelIdRestaurantsRestaurantIdStatusPatch({ hotelId, restaurantId, isActive }).pipe(
          switchMap(() => 
            this.restaurantsService.apiHotelsHotelIdRestaurantsRestaurantIdGet({ hotelId, restaurantId }).pipe(
              map(restaurant => RestaurantsActions.toggleRestaurantStatusSuccess({ restaurant })),
              catchError(error => of(RestaurantsActions.toggleRestaurantStatusFailure({ 
                error: error.message || 'Failed to get updated restaurant status' 
              })))
            )
          ),
          catchError(error => of(RestaurantsActions.toggleRestaurantStatusFailure({ 
            error: error.message || 'Failed to toggle restaurant status' 
          })))
        )
      )
    )
  );

  // Guest Restaurant Discovery Effects
  loadGuestRestaurants$ = createEffect(() =>
    this.actions$.pipe(
      ofType(RestaurantsActions.loadGuestRestaurants),
      switchMap(({ hotelId }) =>
        this.guestRestaurantService.apiGuestRestaurantsGet().pipe(
          map(restaurants => RestaurantsActions.loadGuestRestaurantsSuccess({ restaurants })),
          catchError(error => of(RestaurantsActions.loadGuestRestaurantsFailure({ 
            error: error.message || 'Failed to load guest restaurants' 
          })))
        )
      )
    )
  );

  loadGuestRestaurantDetails$ = createEffect(() =>
    this.actions$.pipe(
      ofType(RestaurantsActions.loadGuestRestaurantDetails),
      switchMap(({ hotelId, restaurantId }) =>
        this.guestRestaurantService.apiGuestRestaurantsRestaurantIdGet({ restaurantId }).pipe(
          map(restaurant => RestaurantsActions.loadGuestRestaurantDetailsSuccess({ restaurant })),
          catchError(error => of(RestaurantsActions.loadGuestRestaurantDetailsFailure({ 
            error: error.message || 'Failed to load guest restaurant details' 
          })))
        )
      )
    )
  );
}