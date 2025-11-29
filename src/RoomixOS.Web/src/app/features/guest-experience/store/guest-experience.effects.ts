import { Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { Store } from '@ngrx/store';
import { catchError, map, switchMap, withLatestFrom, tap } from 'rxjs/operators';
import { of } from 'rxjs';
import { MatSnackBar } from '@angular/material/snack-bar';
import { extractApiErrorMessage } from 'src/app/core/utils/error-handler.util';

import { AppState } from 'src/app/store/app.state';
import * as GuestExperienceActions from './guest-experience.actions';
import * as GuestExperienceSelectors from './guest-experience.selectors';
import { GuestRestaurantService } from 'src/app/api-client/services/guest-restaurant.service';
import { ServiceRequestResponse, PinValidationResponse, GuestCartResponse, AddCartItemRequest, UpdateCartItemRequest, UpdateSpecialInstructionsRequest, SetMenuRequest, GuestCartItemResponse, HotelAndRoomResponse, HousekeepingRequestResponse, HousekeepingRequestDetailsResponse, GuestPinResponse, MaintenanceRequestResponse, MaintenanceRequestDetailsResponse, CancelMaintenanceRequestRequest, SubmitMaintenanceFeedbackRequest } from 'src/app/api-client/models';
import { TokenService } from 'src/app/core/services/token.service';
import { Router } from '@angular/router';
import { NotificationService } from 'src/app/core/services/notification.service';
import { GuestCartService, GuestExperienceService, GuestOrdersService, MenusService, OrdersService, HousekeepingService, MaintenanceService } from 'src/app/api-client/services';

@Injectable()
export class GuestExperienceEffects {

  constructor(
    private actions$: Actions,
    private store: Store<AppState>,
    private guestExperienceService: GuestExperienceService,
    private menusService: MenusService,
    private ordersService: OrdersService,
    private guestCartService: GuestCartService,
    private guestOrdersService: GuestOrdersService,
    private guestRestaurantService: GuestRestaurantService,
    private guestHousekeepingService: HousekeepingService,
    private guestMaintenanceService: MaintenanceService,
    private tokenService: TokenService,
    private snackBar: MatSnackBar,
    private router: Router,
    private notificationService: NotificationService
  ) { }

  // Clear Session Effect
  clearSession$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.clearSession),
      map(() => {
        this.tokenService.clearGuestSessionData();
        // NOTE: Do NOT clear hotel and room data from localStorage
        // This allows the PIN entry page to show the same hotel/room
        // when session expires or user logs out
        // Only clear when a new QR code is scanned (handled in getHotelAndRoom$)
        return { type: '[Guest Experience] Clear Session Complete' };
      })
    ),
    { dispatch: false }
  );

  // PIN Validation Effects
  validatePIN$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.validatePIN),
      switchMap(({ qrCodeData, pinCode }) =>
        this.guestExperienceService.apiGuestExperienceValidatePinPost$Json({
          body: {
            qrCodeData,
            pinCode
          }
        }).pipe(
          map((response: PinValidationResponse) => {
            // Use the properly typed response properties
            const isValid = response.isValid;
            const session = response.session;
            const accessToken = response.accessToken;
            const tokenExpiresAt = response.tokenExpiresAt;
            const hotelId = response.hotelId;
            const roomId = response.roomId;
            const tenantId = response.tenantId;
            const guestId = response.guestId;

            if (response && isValid) {
              // Store session data in local storage using unified TokenService
              this.tokenService.storeGuestSessionData({
                accessToken: accessToken!,
                refreshToken: '', // Guest doesn't have refresh token
                userId: guestId!, // Use guestId as userId for guest users
                email: '', // Guest doesn't have email
                expiresAt: tokenExpiresAt!,
                roomId: roomId!,
                guestId: guestId!,
                hotelId: hotelId!,
                tenantId: tenantId!
              });

              // Store QR code data in localStorage for PIN change functionality
              localStorage.setItem('guest_qr_code_data', qrCodeData);

              return GuestExperienceActions.validatePINSuccess({ 
                session: session!,
                requiresPinReset: response.requiresPinReset ?? false
              });
            } else {
              return GuestExperienceActions.validatePINFailure({
                error: 'Invalid PIN code. Please try again.'
              });
            }
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.validatePINFailure({
              error: errorMessage
            }));
          })
        )
      )
    )
  );

  validatePINSuccess$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.validatePINSuccess),
      withLatestFrom(this.store.select(GuestExperienceSelectors.selectLastPinValidation)),
      map(([{ session }, validationResponse]) => {
        // Check if PIN reset is required
        if (validationResponse?.requiresPinReset) {
          this.notificationService.info('Please reset your PIN to continue');
          this.router.navigate(['/guest/reset-pin']);
        } else {
          this.notificationService.success('PIN validated successfully');
          this.router.navigate(['/guest/dashboard']);
        }
      })
    ),
    { dispatch: false }
  );

  // Hotel and Room Information Effects
  getHotelAndRoom$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.getHotelAndRoom),
      switchMap(({ qrCodeData }) => {
        // Check if this is a new QR code (different from stored one)
        const storedQrCodeData = localStorage.getItem('guest_qr_code_data');
        const isNewQrCode = storedQrCodeData !== qrCodeData;

        // If it's a new QR code, clear old hotel/room data
        if (isNewQrCode) {
          localStorage.removeItem('guest_hotel_name');
          localStorage.removeItem('guest_room_number');
        }

        // Using the generated API client service method
        return this.guestExperienceService.apiGuestExperienceHotelAndRoomPost$Json({
          body: { qrCodeData }
        }).pipe(
          map((hotelAndRoom: HotelAndRoomResponse) => {
            // Store hotel name and room number in local storage for persistence
            if (hotelAndRoom.hotelName) {
              localStorage.setItem('guest_hotel_name', hotelAndRoom.hotelName);
            }
            if (hotelAndRoom.roomNumber) {
              localStorage.setItem('guest_room_number', hotelAndRoom.roomNumber);
            }

            // Store the QR code data for future comparisons
            localStorage.setItem('guest_qr_code_data', qrCodeData);

            if (isNewQrCode) {
              this.notificationService.success('Hotel and room information loaded successfully');
            }
            return GuestExperienceActions.getHotelAndRoomSuccess({ hotelAndRoom });
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            this.notificationService.error(`Failed to load hotel and room information: ${errorMessage}`);
            return of(GuestExperienceActions.getHotelAndRoomFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );


  // Change PIN Effects
  changePIN$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.changePIN),
      switchMap(({ currentPin, newPin }) => {
        // First validate current PIN, then change PIN using JWT-based endpoint
        // Get QR code data from localStorage (stored during PIN validation)
        const qrCodeData = localStorage.getItem('guest_qr_code_data');
        
        if (!qrCodeData) {
          this.notificationService.error('QR code data not found. Please log in again.');
          return of(GuestExperienceActions.changePINFailure({
            error: 'QR code data not found. Please log in again.'
          }));
        }

        // Step 1: Validate current PIN
        return this.guestExperienceService.apiGuestExperienceValidatePinPost$Json({
          body: {
            qrCodeData: qrCodeData,
            pinCode: currentPin
          }
        }).pipe(
          switchMap((validationResponse: PinValidationResponse) => {
            if (!validationResponse.isValid) {
              // Current PIN is incorrect
              this.notificationService.error('Current PIN is incorrect. Please try again.');
              return of(GuestExperienceActions.changePINFailure({
                error: 'Current PIN is incorrect'
              }));
            }

            // Step 2: Current PIN is valid, now change to new PIN using JWT-based endpoint
            return this.guestExperienceService.apiGuestExperienceSessionChangePinPut$Json({
              body: { newPin: newPin }
            }).pipe(
              map((response) => {
                if (!response.session) {
                  throw new Error('Session not found in response');
                }
                this.notificationService.success('PIN changed successfully');
                return GuestExperienceActions.changePINSuccess({ session: response.session });
              }),
              catchError((error) => {
                const errorMessage = extractApiErrorMessage(error);
                this.notificationService.error(errorMessage || 'Failed to change PIN');
                return of(GuestExperienceActions.changePINFailure({
                  error: errorMessage
                }));
              })
            );
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            // Check if error is due to invalid current PIN
            if (errorMessage.toLowerCase().includes('invalid') || errorMessage.toLowerCase().includes('pin')) {
              this.notificationService.error('Current PIN is incorrect. Please try again.');
            } else {
              this.notificationService.error(`Failed to validate current PIN: ${errorMessage}`);
            }
            return of(GuestExperienceActions.changePINFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  // Change PIN Success Effect - Redirect to dashboard
  changePINSuccess$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.changePINSuccess),
      tap(() => {
        // Redirect to dashboard on successful PIN change
        this.router.navigate(['/guest/dashboard']);
      })
    ),
    { dispatch: false }
  );

  // Session Management Effects
  validateSession$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.validateSession),
      switchMap(() =>
        this.guestExperienceService.apiGuestExperienceSessionGet$Json({}).pipe(
          map((session) => GuestExperienceActions.validateSessionSuccess({ session })),
          catchError((error) => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.validateSessionFailure({
              error: errorMessage
            }));
          })
        )
      )
    )
  );

  extendSession$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.extendSession),
      switchMap(({ additionalMinutes = 30 }) => {
        return this.guestExperienceService.apiGuestExperienceSessionExtendPost$Json({
          additionalMinutes: additionalMinutes
        }).pipe(
          map((session) => GuestExperienceActions.extendSessionSuccess({ session })),
          catchError((error) => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.extendSessionFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  terminateSession$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.terminateSession),
      switchMap(({ reason }) => {
        // Clear the JWT token and guest session data
        this.tokenService.clearGuestSessionData();
        return of(GuestExperienceActions.terminateSessionSuccess());
      })
    )
  );

  // Service Request Effects
  loadServiceRequests$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.loadServiceRequests),
      switchMap(({ guestId, status }) => {
        // Get current guest information from token service
        const currentGuestId = this.tokenService.getGuestId();
        const hotelId = this.tokenService.getHotelId();

        if (!currentGuestId || !hotelId) {
          return of(GuestExperienceActions.loadServiceRequestsFailure({
            error: 'Guest session not found. Please log in again.'
          }));
        }

        // Use the current guest ID or the provided one
        const targetGuestId = guestId || currentGuestId;

        // For now, let's create mock data until we have a proper JWT endpoint
        // TODO: Implement proper JWT-protected service requests endpoint in backend
        const mockServiceRequests: ServiceRequestResponse[] = [];

        return of(mockServiceRequests).pipe(
          map((serviceRequests) => GuestExperienceActions.loadServiceRequestsSuccess({ serviceRequests })),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.loadServiceRequestsFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  createServiceRequest$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.createServiceRequest),
      switchMap((action) => {
        const request = {
          serviceRequestType: action.serviceRequestType,
          title: action.title,
          description: action.description,
          priority: action.priority,
          isUrgent: action.isUrgent,
          isConfidential: action.isConfidential,
          expectedCompletionAt: action.expectedCompletionAt,
          estimatedDurationMinutes: action.estimatedDurationMinutes,
          requiresFollowUp: action.requiresFollowUp,
          followUpDate: action.followUpDate
        };

        return this.guestExperienceService.apiGuestExperienceServiceRequestsPost$Json({ body: request }).pipe(
          map((serviceRequest: ServiceRequestResponse) => GuestExperienceActions.createServiceRequestSuccess({ serviceRequest })),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.createServiceRequestFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  updateServiceRequest$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.updateServiceRequest),
      switchMap(({ serviceRequestId, ...updateData }) =>
        // Note: There's no update service request endpoint in the generated API
        // This would need to be implemented in the backend
        of(GuestExperienceActions.updateServiceRequestFailure({
          error: 'Update service request not implemented'
        }))
      )
    )
  );

  submitServiceRequestFeedback$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.submitServiceRequestFeedback),
      switchMap(({ serviceRequestId, satisfactionRating, guestFeedback }) =>
        this.guestExperienceService.apiGuestExperienceServiceRequestsServiceRequestIdFeedbackPost({
          serviceRequestId,
          body: {
            satisfactionRating,
            guestFeedback
          }
        }).pipe(
          map(() => {
            // Feedback submission returns void, so we'll just return success
            return GuestExperienceActions.submitServiceRequestFeedbackSuccess({
              serviceRequest: {} as ServiceRequestResponse // Placeholder since we don't get updated data
            });
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.submitServiceRequestFeedbackFailure({
              error: errorMessage
            }));
          })
        )
      )
    )
  );

  // Restaurant Effects - Using guest restaurant API service
  loadRestaurants$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.loadRestaurants),
      switchMap(({ hotelId }) =>
        this.guestRestaurantService.apiGuestRestaurantsGet({ hotelId }).pipe(
          map((restaurants) => GuestExperienceActions.loadRestaurantsSuccess({ restaurants })),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.loadRestaurantsFailure({
              error: errorMessage
            }));
          })
        )
      )
    )
  );

  // Restaurant Menu Effects - Using menu admin API service for now (guest role has permissions)
  loadMenus$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.loadMenus),
      switchMap(({ hotelId, restaurantId }) =>
        this.menusService.apiHotelsHotelIdRestaurantsRestaurantIdMenusGet({
          hotelId: hotelId,
          restaurantId: restaurantId
        }).pipe(
          map((menus) => GuestExperienceActions.loadMenusSuccess({ menus })),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.loadMenusFailure({
              error: errorMessage
            }));
          })
        )
      )
    )
  );

  loadCategories$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.loadCategories),
      switchMap(({ hotelId, restaurantId, menuId }) =>
        this.menusService.apiHotelsHotelIdRestaurantsRestaurantIdMenusMenuIdCategoriesGet({
          hotelId: hotelId,
          restaurantId: restaurantId,
          menuId: menuId
        }).pipe(
          map((categories) => GuestExperienceActions.loadCategoriesSuccess({ categories })),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.loadCategoriesFailure({
              error: errorMessage
            }));
          })
        )
      )
    )
  );

  loadMenuItems$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.loadMenuItems),
      switchMap(({ hotelId, restaurantId, menuId }) =>
        this.menusService.apiHotelsHotelIdRestaurantsRestaurantIdMenusMenuIdItemsGet({
          hotelId: hotelId,
          restaurantId: restaurantId,
          menuId: menuId
        }).pipe(
          map((menuItems) => GuestExperienceActions.loadMenuItemsSuccess({ menuItems })),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.loadMenuItemsFailure({
              error: errorMessage
            }));
          })
        )
      )
    )
  );

  // Room Service Effects (Legacy)
  loadRoomServiceMenu$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.loadRoomServiceMenu),
      switchMap(() =>
        // Note: There's no room service menu endpoint in the generated API
        // This would need to be implemented in the backend
        of(GuestExperienceActions.loadRoomServiceMenuFailure({
          error: 'Room service menu not implemented'
        }))
      )
    )
  );

  placeOrder$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.placeOrder),
      switchMap(({ request }) => {
        return this.guestCartService.apiGuestExperienceCartPlaceOrderPost({
          body: request
        }).pipe(
          map((orderResponse) => {
            // Clear cart on successful order
            this.store.dispatch(GuestExperienceActions.clearCart());
            return GuestExperienceActions.placeOrderSuccess({ order: orderResponse });
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.placeOrderFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  // Cart Persistence Effects
  loadCart$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.loadCart),
      switchMap(() =>
        this.guestCartService.apiGuestExperienceCartGet().pipe(
          map((cartResponse: GuestCartResponse) => {
            // Convert API response to local cart format
            const cartItems = cartResponse.items?.map(item => ({
              id: item.id || '',
              menuItemId: item.menuItemId || '',
              name: item.name || '',
              price: item.price || 0,
              quantity: item.quantity || 0,
              specialInstructions: item.specialInstructions || null,
              totalPrice: item.totalPrice || 0
            } as GuestCartItemResponse)) || [];

            return GuestExperienceActions.loadCartSuccess({
              cart: cartItems,
              specialInstructions: cartResponse.specialInstructions || null,
              menuId: cartResponse.menuId || null
            });
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.loadCartFailure({
              error: errorMessage
            }));
          })
        )
      )
    )
  );

  addToCart$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.addToCart),
      switchMap(({ item, quantity, specialInstructions }) => {
        const request: AddCartItemRequest = {
          menuItemId: item.id,
          quantity: quantity,
          specialInstructions: specialInstructions || null
        };

        return this.guestCartService.apiGuestExperienceCartItemsPost({
          body: request
        }).pipe(
          map((cartResponse: GuestCartResponse) => {
            // Convert API response to local cart format
            const cartItems: GuestCartItemResponse[] = cartResponse.items?.map(item => ({
              id: item.id || '',
              menuItemId: item.menuItemId || '',
              name: item.name || '',
              price: item.price || 0,
              quantity: item.quantity || 0,
              specialInstructions: item.specialInstructions || null,
              totalPrice: item.totalPrice || 0
            })) || [];

            // Show success message
            this.snackBar.open(`${item.name} added to your cart`, 'OK', {
              duration: 3000,
              horizontalPosition: 'right',
              verticalPosition: 'top'
            });

            return GuestExperienceActions.addToCartSuccess({
              cart: cartItems,
              specialInstructions: cartResponse.specialInstructions || null
            });
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.addToCartFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  updateCartItem$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.updateCartItem),
      switchMap(({ itemId, quantity, specialInstructions }) => {
        const request: UpdateCartItemRequest = {
          quantity: quantity,
          specialInstructions: specialInstructions || null
        };

        return this.guestCartService.apiGuestExperienceCartItemsItemIdPut({
          itemId: itemId,
          body: request
        }).pipe(
          map((cartResponse: GuestCartResponse) => {
            // Convert API response to local cart format
            const cartItems = cartResponse.items?.map(item => ({
              id: item.id || '',
              menuItemId: item.menuItemId || '',
              name: item.name || '',
              price: item.price || 0,
              quantity: item.quantity || 0,
              specialInstructions: item.specialInstructions || null,
              totalPrice: item.totalPrice || 0
            })) || [];

            // Show success message
            this.snackBar.open('Cart updated successfully', 'OK', {
              duration: 3000,
              horizontalPosition: 'right',
              verticalPosition: 'top'
            });

            return GuestExperienceActions.updateCartItemSuccess({
              cart: cartItems,
              specialInstructions: cartResponse.specialInstructions || null
            });
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.updateCartItemFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  increaseCartItemQuantity$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.increaseCartItemQuantity),
      switchMap(({ itemId }) => {
        return this.guestCartService.apiGuestExperienceCartItemsMenuItemIdIncreasePost({
          menuItemId: itemId
        }).pipe(
          map((cartResponse: GuestCartResponse) => {
            return GuestExperienceActions.increaseCartItemQuantitySuccess({
              cart: cartResponse.items || []
            });
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.increaseCartItemQuantityFailure({
              error: errorMessage
            }));
          })
        )
      })
    )
  );

  increaseCartItemQuantitySuccess$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.increaseCartItemQuantitySuccess),
      map(({ cart }) => {
        this.snackBar.open('Cart item quantity increased successfully', 'OK', {
          duration: 3000,
          horizontalPosition: 'right',
          verticalPosition: 'top'
        });
        return GuestExperienceActions.increaseCartItemQuantitySuccess({ cart });
      })
    ),
    { dispatch: false }
  );

  increaseCartItemQuantityFailure$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.increaseCartItemQuantityFailure),
      map(({ error }) => {
        this.snackBar.open('Failed to increase cart item quantity', 'OK', {
          duration: 3000,
          horizontalPosition: 'right',
          verticalPosition: 'top'
        });
        return GuestExperienceActions.increaseCartItemQuantityFailure({ error });
      })
    ),
    { dispatch: false }
  );

  decreaseCartItemQuantity$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.decreaseCartItemQuantity),
      switchMap(({ itemId }) => {
        return this.guestCartService.apiGuestExperienceCartItemsItemIdDecreasePost({
          itemId: itemId
        }).pipe(
          map((cartResponse: GuestCartResponse) => {
            return GuestExperienceActions.decreaseCartItemQuantitySuccess({
              cart: cartResponse.items || []
            });
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.decreaseCartItemQuantityFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  decreaseCartItemQuantitySuccess$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.decreaseCartItemQuantitySuccess),
      map(({ cart }) => {
        this.snackBar.open('Cart item quantity decreased successfully', 'OK', {
          duration: 3000,
          horizontalPosition: 'right',
          verticalPosition: 'top'
        });
        return GuestExperienceActions.decreaseCartItemQuantitySuccess({ cart });
      })
    ),
    { dispatch: false }
  );

  decreaseCartItemQuantityFailure$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.decreaseCartItemQuantityFailure),
      map(({ error }) => {
        this.snackBar.open('Failed to decrease cart item quantity', 'OK', {
          duration: 3000,
          horizontalPosition: 'right',
          verticalPosition: 'top'
        });
        return GuestExperienceActions.decreaseCartItemQuantityFailure({ error });
      })
    ),
    { dispatch: false }
  );

  decreaseCartItemQuantityByMenuItem$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.decreaseCartItemQuantityByMenuItem),
      withLatestFrom(this.store.select(GuestExperienceSelectors.selectCart)),
      switchMap(([{ menuItemId }, cart]) => {
        const cartItem = cart.find(item => item.menuItemId === menuItemId);
        if (!cartItem) {
          return of(GuestExperienceActions.updateCartItemFailure({
            error: 'Cart item not found'
          }));
        }

        // Dispatch the regular decrease action with the found cart item ID
        return of(GuestExperienceActions.decreaseCartItemQuantity({
          itemId: cartItem.id || ''
        }));
      })
    )
  );

  removeFromCart$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.removeFromCart),
      switchMap(({ itemId }) =>
        this.guestCartService.apiGuestExperienceCartItemsItemIdDelete({
          itemId: itemId
        }).pipe(
          map((cartResponse: GuestCartResponse) => {
            // Convert API response to local cart format
            const cartItems = cartResponse.items?.map(item => ({
              id: item.id || '',
              menuItemId: item.menuItemId || '',
              name: item.name || '',
              price: item.price || 0,
              quantity: item.quantity || 0,
              specialInstructions: item.specialInstructions || null,
              totalPrice: item.totalPrice || 0
            })) || [];

            // Show success message
            this.snackBar.open('Item removed from cart', 'OK', {
              duration: 3000,
              horizontalPosition: 'right',
              verticalPosition: 'top'
            });

            return GuestExperienceActions.removeFromCartSuccess({
              cart: cartItems,
              specialInstructions: cartResponse.specialInstructions || null
            });
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.removeFromCartFailure({
              error: errorMessage
            }));
          })
        )
      )
    )
  );

  clearCart$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.clearCart),
      switchMap(() =>
        this.guestCartService.apiGuestExperienceCartDelete().pipe(
          map((cartResponse: GuestCartResponse) => {
            // Convert API response to local cart format
            const cartItems = cartResponse.items?.map(item => ({
              id: item.id || '',
              menuItemId: item.menuItemId || '',
              name: item.name || '',
              price: item.price || 0,
              quantity: item.quantity || 0,
              specialInstructions: item.specialInstructions || null,
              totalPrice: item.totalPrice || 0
            })) || [];

            // Show success message
            this.snackBar.open('Cart cleared successfully', 'OK', {
              duration: 3000,
              horizontalPosition: 'right',
              verticalPosition: 'top'
            });

            return GuestExperienceActions.clearCartSuccess({
              cart: cartItems,
              specialInstructions: cartResponse.specialInstructions || null
            });
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.clearCartFailure({
              error: errorMessage
            }));
          })
        )
      )
    )
  );


  updateSpecialInstructions$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.updateSpecialInstructions),
      switchMap(({ specialInstructions }) => {
        const request: UpdateSpecialInstructionsRequest = {
          specialInstructions: specialInstructions
        };

        return this.guestCartService.apiGuestExperienceCartSpecialInstructionsPut({
          body: request
        }).pipe(
          map((cartResponse: GuestCartResponse) => {
            return GuestExperienceActions.updateSpecialInstructionsSuccess({
              specialInstructions: cartResponse.specialInstructions || null
            });
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.updateSpecialInstructionsFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  setCartMenu$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.setCartMenu),
      switchMap(({ menuId }) => {
        const request: SetMenuRequest = {
          menuId: menuId
        };

        return this.guestCartService.apiGuestExperienceCartMenuPut({
          body: request
        }).pipe(
          map((cartResponse: GuestCartResponse) => {
            return GuestExperienceActions.setCartMenuSuccess({
              menuId: cartResponse.menuId || null
            });
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.setCartMenuFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  // Order History Effects
  loadOrderHistory$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.loadOrderHistory),
      switchMap(() => {
        // Note: Backend now uses JWT authentication instead of sessionToken
        // The AuthInterceptor will automatically add the JWT token to the request
        return this.guestOrdersService.apiGuestExperienceOrdersGet({}).pipe(
          map((orders) => GuestExperienceActions.loadOrderHistorySuccess({ orders })),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.loadOrderHistoryFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  loadOrderDetails$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.loadOrderDetails),
      switchMap(({ orderId }) => {
        // Note: Backend now uses JWT authentication instead of sessionToken
        // The AuthInterceptor will automatically add the JWT token to the request
        return this.guestOrdersService.apiGuestExperienceOrdersOrderIdGet({ orderId }).pipe(
          map((order) => GuestExperienceActions.loadOrderDetailsSuccess({ order })),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.loadOrderDetailsFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  // Housekeeping Effects
  loadMyHousekeepingRequests$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.loadMyHousekeepingRequests),
      switchMap(() => {
        const hotelId = this.tokenService.getHotelId();

        if (!hotelId) {
          return of(GuestExperienceActions.loadMyHousekeepingRequestsFailure({
            error: 'Guest session not found. Please log in again.'
          }));
        }

        // Backend uses JWT authentication and extracts session from auth context
        // No need to pass session token as it's handled by the auth interceptor
        return this.guestHousekeepingService.apiHotelsHotelIdHousekeepingRequestsGet({
          hotelId: hotelId
        }).pipe(
          map((requests: HousekeepingRequestResponse[]) =>
            GuestExperienceActions.loadMyHousekeepingRequestsSuccess({ requests })
          ),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.loadMyHousekeepingRequestsFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  createHousekeepingRequest$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.createHousekeepingRequest),
      switchMap(({ request }) => {
        const hotelId = this.tokenService.getHotelId();

        if (!hotelId) {
          return of(GuestExperienceActions.createHousekeepingRequestFailure({
            error: 'Guest session not found. Please log in again.'
          }));
        }

        return this.guestHousekeepingService.apiHotelsHotelIdHousekeepingRequestsPost({
          hotelId: hotelId,
          body: request
        }).pipe(
          map((response) => {
            // Convert HousekeepingRequestDetailsResponse to HousekeepingRequestResponse
            const requestResponse: HousekeepingRequestResponse = {
              id: response.id,
              hotelId: response.hotelId,
              roomId: response.roomId,
              requestedBy: response.requestedByUserId,
              requestType: response.requestType,
              priority: response.priority,
              status: response.status,
              requestedUtc: response.requestedUtc,
              scheduledForUtc: response.scheduledForUtc,
              completedAtUtc: response.completedAtUtc,
              assignedToUserId: response.assignedToUserId,
              notes: response.notes,
              isRecurring: false,
              recurrencePattern: null,
              estimatedDurationMinutes: undefined,
              actualDurationMinutes: undefined,
              createdAt: response.requestedUtc,
              createdBy: response.requestedByUserId
            };
            this.notificationService.success('Housekeeping request created successfully');
            return GuestExperienceActions.createHousekeepingRequestSuccess({ request: requestResponse });
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.createHousekeepingRequestFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  cancelHousekeepingRequest$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.cancelHousekeepingRequest),
      switchMap(({ requestId, reason }) => {
        const hotelId = this.tokenService.getHotelId();

        if (!hotelId) {
          return of(GuestExperienceActions.cancelHousekeepingRequestFailure({
            error: 'Guest session not found. Please log in again.'
          }));
        }

        return this.guestHousekeepingService.apiHotelsHotelIdHousekeepingRequestsRequestIdCancelPost({
          hotelId: hotelId,
          requestId: requestId,
          body: { reason: reason }
        }).pipe(
          map(() => {
            this.notificationService.success('Request canceled successfully');
            return GuestExperienceActions.cancelHousekeepingRequestSuccess({ requestId });
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.cancelHousekeepingRequestFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  submitHousekeepingFeedback$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.submitHousekeepingFeedback),
      switchMap(({ requestId, rating, comments }) => {
        const hotelId = this.tokenService.getHotelId();

        if (!hotelId) {
          return of(GuestExperienceActions.submitHousekeepingFeedbackFailure({
            error: 'Guest session not found. Please log in again.'
          }));
        }

        return this.guestHousekeepingService.apiHotelsHotelIdHousekeepingRequestsRequestIdFeedbackPost({
          hotelId: hotelId,
          requestId: requestId,
          body: {
            rating: rating,
            comments: comments
          }
        }).pipe(
          map(() => {
            this.notificationService.success('Feedback submitted successfully');
            return GuestExperienceActions.submitHousekeepingFeedbackSuccess({ requestId });
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.submitHousekeepingFeedbackFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  // Maintenance Effects
  loadMyMaintenanceRequests$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.loadMyMaintenanceRequests),
      switchMap(() => {
        const hotelId = this.tokenService.getHotelId();

        if (!hotelId) {
          return of(GuestExperienceActions.loadMyMaintenanceRequestsFailure({
            error: 'Guest session not found. Please log in again.'
          }));
        }

        return this.guestMaintenanceService.apiHotelsHotelIdMaintenanceRequestsGet({
          hotelId: hotelId
        }).pipe(
          map((requests: MaintenanceRequestResponse[]) =>
            GuestExperienceActions.loadMyMaintenanceRequestsSuccess({ requests })
          ),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.loadMyMaintenanceRequestsFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  createMaintenanceRequest$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.createMaintenanceRequest),
      switchMap(({ request }) => {
        const hotelId = this.tokenService.getHotelId();

        if (!hotelId) {
          return of(GuestExperienceActions.createMaintenanceRequestFailure({
            error: 'Guest session not found. Please log in again.'
          }));
        }

        return this.guestMaintenanceService.apiHotelsHotelIdMaintenanceRequestsPost({
          hotelId: hotelId,
          body: request
        }).pipe(
          map((response: MaintenanceRequestDetailsResponse) => {
            // Convert MaintenanceRequestDetailsResponse to MaintenanceRequestResponse
            const requestResponse: MaintenanceRequestResponse = {
              id: response.id,
              hotelId: response.hotelId,
              roomId: response.roomId,
              roomNumber: response.roomNumber,
              title: response.title,
              description: response.description,
              requestType: response.requestType,
              priority: response.priority,
              urgency: response.urgency,
              status: response.status,
              requestedBy: response.requestedBy,
              requestedAt: response.requestedAt,
              assignedToUserId: response.assignedToUserId,
              assignedToUserName: response.assignedToUserName,
              notes: response.notes,
              locationDescription: response.locationDescription,
              scheduledForUtc: response.scheduledForUtc,
              estimatedDurationMinutes: response.estimatedDurationMinutes,
              actualDurationMinutes: response.actualDurationMinutes,
              completedAt: response.completedAt,
              createdAt: response.createdAt,
              createdBy: response.createdBy,
              photoAssetIds: response.photoAssetIds
            };

            this.notificationService.success('Maintenance request created successfully');
            return GuestExperienceActions.createMaintenanceRequestSuccess({ request: requestResponse });
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.createMaintenanceRequestFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  cancelMaintenanceRequest$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.cancelMaintenanceRequest),
      switchMap(({ requestId, reason }) => {
        const hotelId = this.tokenService.getHotelId();

        if (!hotelId) {
          return of(GuestExperienceActions.cancelMaintenanceRequestFailure({
            error: 'Guest session not found. Please log in again.'
          }));
        }

        const cancelRequest: CancelMaintenanceRequestRequest = {
          reason: reason || 'Cancelled by guest'
        };

        return this.guestMaintenanceService.apiHotelsHotelIdMaintenanceRequestsRequestIdCancelPost({
          hotelId: hotelId,
          requestId: requestId,
          body: cancelRequest
        }).pipe(
          map(() => {
            this.notificationService.success('Maintenance request cancelled successfully');
            return GuestExperienceActions.cancelMaintenanceRequestSuccess({ requestId });
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.cancelMaintenanceRequestFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  submitMaintenanceFeedback$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.submitMaintenanceFeedback),
      switchMap(({ requestId, rating, comments }) => {
        const hotelId = this.tokenService.getHotelId();

        if (!hotelId) {
          return of(GuestExperienceActions.submitMaintenanceFeedbackFailure({
            error: 'Guest session not found. Please log in again.'
          }));
        }

        const feedbackRequest: SubmitMaintenanceFeedbackRequest = {
          rating: rating,
          comments: comments || null
        };

        return this.guestMaintenanceService.apiHotelsHotelIdMaintenanceRequestsRequestIdFeedbackPost({
          hotelId: hotelId,
          requestId: requestId,
          body: feedbackRequest
        }).pipe(
          map(() => {
            this.notificationService.success('Feedback submitted successfully');
            return GuestExperienceActions.submitMaintenanceFeedbackSuccess({ requestId });
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            return of(GuestExperienceActions.submitMaintenanceFeedbackFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  // Reset PIN by Guest Effect
  resetPinByGuest$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.resetPinByGuest),
      switchMap(({ newPin }) =>
        this.guestExperienceService.apiGuestExperienceSessionResetPinPost$Json({
          body: { newPin: newPin }
        }).pipe(
          map((response) => {
            if (!response.session) {
              throw new Error('Session not found in response');
            }
            return GuestExperienceActions.resetPinByGuestSuccess({ session: response.session });
          }),
          catchError((error) => {
            const errorMessage = extractApiErrorMessage(error);
            this.notificationService.error(errorMessage || 'Failed to reset PIN');
            return of(GuestExperienceActions.resetPinByGuestFailure({
              error: errorMessage
            }));
          })
        )
      )
    )
  );

  resetPinByGuestSuccess$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.resetPinByGuestSuccess),
      tap(() => {
        this.notificationService.success('PIN reset successfully');
        this.router.navigate(['/guest/dashboard']);
      })
    ),
    { dispatch: false }
  );

  // Error notification is already shown in catchError block of resetPinByGuest$ effect
  // No need for a separate failure effect

  // Redirect to PIN entry when session expires
  requestTokenRefreshWithPin$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.requestTokenRefreshWithPin),
      map(() => {
        // Navigate to PIN entry page
        // Hotel/room info is preserved in localStorage, so PIN entry will show it
        this.router.navigate(['/guest/verify-pin']);
        return { type: '[Guest Experience] Redirected to PIN Entry' };
      })
    ),
    { dispatch: false }
  );

  // Token Refresh with PIN Effect
  refreshTokenWithPin$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.refreshTokenWithPin),
      switchMap(({ pinCode }) => {
        // Get QR code data from localStorage (stored during initial PIN validation)
        const qrCodeData = localStorage.getItem('guest_qr_code_data');
        
        if (!qrCodeData) {
          this.notificationService.error('QR code data not found. Please scan QR code again.');
          return of(GuestExperienceActions.refreshTokenWithPinFailure({
            error: 'QR code data not found. Please scan QR code again.'
          }));
        }

        // Use the existing PIN validation endpoint to refresh the token
        return this.guestExperienceService.apiGuestExperienceValidatePinPost$Json({
          body: {
            qrCodeData: qrCodeData,
            pinCode: pinCode
          }
        }).pipe(
          map((response: PinValidationResponse) => {
            const isValid = response.isValid;
            const session = response.session;
            const accessToken = response.accessToken;
            const tokenExpiresAt = response.tokenExpiresAt;
            const hotelId = response.hotelId;
            const roomId = response.roomId;
            const tenantId = response.tenantId;
            const guestId = response.guestId;

            if (response && isValid && session && accessToken) {
              // Store the new session data
              this.tokenService.storeGuestSessionData({
                accessToken: accessToken,
                refreshToken: '', // Guest doesn't have refresh token
                userId: guestId!,
                email: '',
                expiresAt: tokenExpiresAt!,
                roomId: roomId!,
                guestId: guestId!,
                hotelId: hotelId!,
                tenantId: tenantId!
              });

              this.notificationService.success('Session refreshed successfully');
              return GuestExperienceActions.refreshTokenWithPinSuccess({ session: session });
            } else {
              return GuestExperienceActions.refreshTokenWithPinFailure({
                error: 'Invalid PIN code. Please try again.'
              });
            }
          }),
          catchError(error => {
            const errorMessage = extractApiErrorMessage(error);
            this.notificationService.error(errorMessage || 'Failed to refresh session');
            return of(GuestExperienceActions.refreshTokenWithPinFailure({
              error: errorMessage
            }));
          })
        );
      })
    )
  );

  // Navigate to dashboard after successful token refresh with PIN
  refreshTokenWithPinSuccess$ = createEffect(() =>
    this.actions$.pipe(
      ofType(GuestExperienceActions.refreshTokenWithPinSuccess),
      map(() => {
        // Navigate to dashboard after successful PIN validation
        this.router.navigate(['/guest/dashboard']);
        return { type: '[Guest Experience] Navigated to Dashboard After Token Refresh' };
      })
    ),
    { dispatch: false }
  );
}
