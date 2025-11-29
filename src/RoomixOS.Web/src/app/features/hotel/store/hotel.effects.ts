import { Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { Store } from '@ngrx/store';
import { Router } from '@angular/router';
import { HttpClient, HttpParams } from '@angular/common/http';
import { catchError, map, mergeMap, withLatestFrom, tap, switchMap, take } from 'rxjs/operators';
import { of } from 'rxjs';
import { HotelService as ApiHotelService, RoomsService as ApiRoomsService, HotelsQrCodesService as ApiQrCodesService, HotelsGuestManagementService as ApiGuestManagementService } from '../../../api-client/services';
import { Hotel, CreateHotelRequest, UpdateHotelRequest, DeactivateHotelRequest, CreateRoomRequest, UpdateRoomRequest, DeactivateRoomRequest, UpdateRoomStatusRequest, SetMaintenanceRequest, RecordCleaningRequest, GetPinResetLogsRequest, PagedPinResetLogResponse } from '../models/hotel.models';
import * as HotelActions from './hotel.actions';
import * as HotelSelectors from './hotel.selectors';
import { NotificationService } from '../../../core/services/notification.service';
import { GuestResponse } from 'src/app/api-client/models';
import * as AppSelectors from 'src/app/store/app.selectors';
import { ApiConfiguration } from '../../../api-client/api-configuration';

@Injectable()
export class HotelEffects {

  constructor(
    private actions$: Actions,
    private apiHotelService: ApiHotelService,
    private apiRoomsService: ApiRoomsService,
    private apiQrCodesService: ApiQrCodesService,
    private apiGuestManagementService: ApiGuestManagementService,
    private store: Store,
    private router: Router,
    private notificationService: NotificationService,
    private http: HttpClient,
    private apiConfig: ApiConfiguration
  ) { }

  // Load Hotels Effect
  loadHotels$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.loadHotels),
      mergeMap(({ page, pageSize }) =>
        this.apiHotelService.apiHotelGet({ page, pageSize }).pipe(
          map(response => HotelActions.loadHotelsSuccess({ hotels: response || [] })),
          catchError(error => of(HotelActions.loadHotelsFailure({
            error: error.message || 'Failed to load hotels'
          })))
        )
      )
    )
  );

  // Load Single Hotel Effect
  loadHotel$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.loadHotel),
      mergeMap(({ hotelId }) =>
        this.apiHotelService.apiHotelHotelIdGet({ hotelId }).pipe(
          map(response => HotelActions.loadHotelSuccess({ hotel: response! })),
          catchError(error => of(HotelActions.loadHotelFailure({
            error: error.message || 'Failed to load hotel'
          })))
        )
      )
    )
  );

  // Create Hotel Effect
  createHotel$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.createHotel),
      mergeMap(({ request }) =>
        this.apiHotelService.apiHotelPost({ body: request }).pipe(
          map(response => HotelActions.createHotelSuccess({ hotel: response! })),
          catchError(error => of(HotelActions.createHotelFailure({
            error: error.message || 'Failed to create hotel'
          })))
        )
      )
    )
  );

  // Create Hotel Success Effect
  createHotelSuccess$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.createHotelSuccess),
      tap(() => {
        this.notificationService.success('HOTEL.CREATE_SUCCESS');
        this.router.navigate(['/hotel']);
      })
    ),
    { dispatch: false }
  );

  // Update Hotel Effect
  updateHotel$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.updateHotel),
      mergeMap(({ hotelId, request }) =>
        this.apiHotelService.apiHotelHotelIdPut({ hotelId, body: request }).pipe(
          map(response => HotelActions.updateHotelSuccess({ hotel: response! })),
          catchError(error => of(HotelActions.updateHotelFailure({
            error: error.message || 'Failed to update hotel'
          })))
        )
      )
    )
  );

  // Update Hotel Success Effect
  updateHotelSuccess$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.updateHotelSuccess),
      tap(() => {
        this.notificationService.success('HOTEL.UPDATE_SUCCESS');
        this.router.navigate(['/hotel']);
      })
    ),
    { dispatch: false }
  );

  // Delete Hotel Effect
  deleteHotel$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.deleteHotel),
      mergeMap(({ hotelId }) =>
        this.apiHotelService.apiHotelHotelIdDelete({ hotelId }).pipe(
          map(() => HotelActions.deleteHotelSuccess({ hotelId })),
          catchError(error => of(HotelActions.deleteHotelFailure({
            error: error.message || 'Failed to delete hotel'
          })))
        )
      )
    )
  );

  // Activate Hotel Effect
  activateHotel$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.activateHotel),
      mergeMap(({ hotelId }) =>
        this.apiHotelService.apiHotelHotelIdActivatePost({ hotelId }).pipe(
          map(response => HotelActions.activateHotelSuccess({ hotel: response! })),
          catchError(error => of(HotelActions.activateHotelFailure({
            error: error.message || 'Failed to activate hotel'
          })))
        )
      )
    )
  );

  // Activate Hotel Success Effect
  activateHotelSuccess$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.activateHotelSuccess),
      tap(() => {
        this.notificationService.success('HOTEL.ACTIVATE_SUCCESS');
        this.router.navigate(['/hotel']);
      })
    ),
    { dispatch: false }
  );

  // Deactivate Hotel Effect
  deactivateHotel$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.deactivateHotel),
      mergeMap(({ hotelId, request }) =>
        this.apiHotelService.apiHotelHotelIdDeactivatePost({
          hotelId,
          reason: request.reason
        }).pipe(
          map(response => HotelActions.deactivateHotelSuccess({ hotel: response! })),
          catchError(error => of(HotelActions.deactivateHotelFailure({
            error: error.message || 'Failed to deactivate hotel'
          })))
        )
      )
    )
  );

  // Deactivate Hotel Success Effect
  deactivateHotelSuccess$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.deactivateHotelSuccess),
      tap(() => {
        this.notificationService.success('HOTEL.DEACTIVATE_SUCCESS');
        this.router.navigate(['/hotel']);
      })
    ),
    { dispatch: false }
  );



  // Refresh hotels after create/update/delete operations
  refreshHotelsAfterCreate$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.createHotelSuccess),
      withLatestFrom(this.store.select(HotelSelectors.selectHotels)),
      mergeMap(([action, currentHotels]) => {
        // If we have hotels loaded, refresh the list
        if (currentHotels.length > 0) {
          return of(HotelActions.loadHotels({ page: 1, pageSize: 10 }));
        }
        return of({ type: 'NO_ACTION' });
      })
    )
  );

  refreshHotelsAfterUpdate$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.updateHotelSuccess),
      withLatestFrom(this.store.select(HotelSelectors.selectHotels)),
      mergeMap(([action, currentHotels]) => {
        // If we have hotels loaded, refresh the list
        if (currentHotels.length > 0) {
          return of(HotelActions.loadHotels({ page: 1, pageSize: 10 }));
        }
        return of({ type: 'NO_ACTION' });
      })
    )
  );

  refreshHotelsAfterActivate$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.activateHotelSuccess),
      withLatestFrom(this.store.select(HotelSelectors.selectHotels)),
      mergeMap(([action, currentHotels]) => {
        // If we have hotels loaded, refresh the list
        if (currentHotels.length > 0) {
          return of(HotelActions.loadHotels({ page: 1, pageSize: 10 }));
        }
        return of({ type: 'NO_ACTION' });
      })
    )
  );

  refreshHotelsAfterDeactivate$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.deactivateHotelSuccess),
      withLatestFrom(this.store.select(HotelSelectors.selectHotels)),
      mergeMap(([action, currentHotels]) => {
        // If we have hotels loaded, refresh the list
        if (currentHotels.length > 0) {
          return of(HotelActions.loadHotels({ page: 1, pageSize: 10 }));
        }
        return of({ type: 'NO_ACTION' });
      })
    )
  );

  // Room Management Effects

  // Load Rooms Effect
  loadRooms$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.loadRooms),
      mergeMap(({ hotelId }) =>
        this.apiRoomsService.apiHotelsHotelIdRoomsGet$Json({ hotelId, page: 1, pageSize: 1000 }).pipe(
          map(response => HotelActions.loadRoomsSuccess({ rooms: response || [] })),
          catchError(error => {
            this.notificationService.error('Failed to load rooms');
            return of(HotelActions.loadRoomsFailure({ error: error.message || 'Failed to load rooms' }));
          })
        )
      )
    )
  );

  // Load Single Room Effect
  loadRoom$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.loadRoom),
      mergeMap(({ hotelId, roomId }) =>
        this.apiRoomsService.apiHotelsHotelIdRoomsRoomIdGet$Json({ hotelId, roomId }).pipe(
          map(response => HotelActions.loadRoomSuccess({ room: response })),
          catchError(error => {
            this.notificationService.error('Failed to load room');
            return of(HotelActions.loadRoomFailure({ error: error.message || 'Failed to load room' }));
          })
        )
      )
    )
  );

  // Load Current Hotel Rooms Effect
  loadCurrentHotelRooms$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.loadCurrentHotelRooms),
      mergeMap(() =>
        this.store.select(AppSelectors.selectCurrentHotelId).pipe(
          mergeMap(hotelId => {
            console.log('Loading rooms for hotel:', hotelId);
            return (
              this.apiRoomsService.apiHotelsHotelIdRoomsGet$Json({ hotelId: hotelId! }).pipe(
                map(response => HotelActions.loadCurrentHotelRoomsSuccess({ rooms: response || [] })),
                catchError(error => {
                  this.notificationService.error('Failed to load current hotel rooms');
                  return of(HotelActions.loadCurrentHotelRoomsFailure({ error: error.message || 'Failed to load current hotel rooms' }));
                })
              )
            )
          }
          )
        )
      )
    )
  );

  // Create Room Effect
  createRoom$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.createRoom),
      mergeMap(({ hotelId, request }) =>
        this.apiRoomsService.apiHotelsHotelIdRoomsPost$Json({ hotelId, body: request }).pipe(
          map(response => {
            this.notificationService.success('Room created successfully');
            return HotelActions.createRoomSuccess({ room: response });
          }),
          catchError(error => {
            this.notificationService.error('Failed to create room');
            return of(HotelActions.createRoomFailure({ error: error.message || 'Failed to create room' }));
          })
        )
      )
    )
  );

  // Update Room Effect
  updateRoom$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.updateRoom),
      mergeMap(({ hotelId, roomId, request }) =>
        this.apiRoomsService.apiHotelsHotelIdRoomsRoomIdPut$Json({ hotelId, roomId, body: request }).pipe(
          map(response => {
            this.notificationService.success('Room updated successfully');
            return HotelActions.updateRoomSuccess({ room: response });
          }),
          catchError(error => {
            this.notificationService.error('Failed to update room');
            return of(HotelActions.updateRoomFailure({ error: error.message || 'Failed to update room' }));
          })
        )
      )
    )
  );

  // Delete Room Effect
  deleteRoom$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.deleteRoom),
      mergeMap(({ hotelId, roomId }) =>
        this.apiRoomsService.apiHotelsHotelIdRoomsRoomIdDelete({ hotelId, roomId }).pipe(
          map(() => {
            this.notificationService.success('Room deleted successfully');
            return HotelActions.deleteRoomSuccess({ roomId });
          }),
          catchError(error => {
            this.notificationService.error('Failed to delete room');
            return of(HotelActions.deleteRoomFailure({ error: error.message || 'Failed to delete room' }));
          })
        )
      )
    )
  );

  // Update Room Status Effect
  updateRoomStatus$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.updateRoomStatus),
      mergeMap(({ hotelId, roomId, request }) =>
        this.apiRoomsService.apiHotelsHotelIdRoomsRoomIdStatusPatch$Json({ hotelId, roomId, body: request.status }).pipe(
          map(response => {
            this.notificationService.success('Room status updated successfully');
            return HotelActions.updateRoomStatusSuccess({ room: response });
          }),
          catchError(error => {
            this.notificationService.error('Failed to update room status');
            return of(HotelActions.updateRoomStatusFailure({ error: error.message || 'Failed to update room status' }));
          })
        )
      )
    )
  );

  // Set Room Maintenance Effect
  setRoomMaintenance$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.setRoomMaintenance),
      mergeMap(({ hotelId, roomId, request }) =>
        this.apiRoomsService.apiHotelsHotelIdRoomsRoomIdMaintenancePatch$Json({ hotelId, roomId, body: request }).pipe(
          map(response => {
            this.notificationService.success('Room maintenance status updated');
            return HotelActions.setRoomMaintenanceSuccess({ room: response });
          }),
          catchError(error => {
            this.notificationService.error('Failed to update room maintenance status');
            return of(HotelActions.setRoomMaintenanceFailure({ error: error.message || 'Failed to update room maintenance status' }));
          })
        )
      )
    )
  );

  // Record Room Cleaning Effect
  recordRoomCleaning$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.recordRoomCleaning),
      mergeMap(({ hotelId, roomId, request }) =>
        this.apiRoomsService.apiHotelsHotelIdRoomsRoomIdCleaningPost$Json({ hotelId, roomId, body: request }).pipe(
          map(response => {
            this.notificationService.success('Room cleaning recorded');
            return HotelActions.recordRoomCleaningSuccess({ room: response });
          }),
          catchError(error => {
            this.notificationService.error('Failed to record room cleaning');
            return of(HotelActions.recordRoomCleaningFailure({ error: error.message || 'Failed to record room cleaning' }));
          })
        )
      )
    )
  );

  // Load Room Availability Summary Effect
  loadRoomAvailabilitySummary$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.loadRoomAvailabilitySummary),
      mergeMap(({ hotelId }) =>
        // Use apiHotelsHotelIdRoomsGet$Json to get ALL rooms (not just available ones)
        // This ensures we can calculate accurate occupied rooms count
        this.apiRoomsService.apiHotelsHotelIdRoomsGet$Json({ hotelId, page: 1, pageSize: 1000 }).pipe(
          map(response => {
            const allRooms = response || [];
            // Convert RoomResponse[] to RoomAvailabilitySummary
            const summary = {
              totalRooms: allRooms.length,
              availableRooms: allRooms.filter(r => r.status === 0).length, // $0 = Available
              occupiedRooms: allRooms.filter(r => r.status === 1).length, // $1 = Occupied
              maintenanceRooms: allRooms.filter(r => r.status === 3).length, // $3 = Maintenance
              outOfOrderRooms: allRooms.filter(r => r.status === 2).length, // $2 = OutOfOrder
              cleaningRooms: allRooms.filter(r => r.status === 4).length, // $4 = Cleaning
              dirtyRooms: allRooms.filter(r => r.status === 6).length, // $6 = Dirty
              occupancyRate: allRooms.length > 0 ? (allRooms.filter(r => r.status === 1).length / allRooms.length) * 100 : 0,
              roomsByType: allRooms.reduce((acc, room) => {
                const typeKey = room.type?.toString() || '0';
                acc[typeKey] = (acc[typeKey] || 0) + 1;
                return acc;
              }, {} as Record<string, number>)
            };
            return HotelActions.loadRoomAvailabilitySummarySuccess({ summary });
          }),
          catchError(error => {
            this.notificationService.error('Failed to load room availability summary');
            return of(HotelActions.loadRoomAvailabilitySummaryFailure({ error: error.message || 'Failed to load room availability summary' }));
          })
        )
      )
    )
  );

  // QR Code Management Effects

  // Generate QR Code Effect
  generateQRCode$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.generateQRCode),
      mergeMap(({ hotelId, roomId, roomNumber }) =>
        this.apiQrCodesService.apiHotelsHotelIdQrCodesRoomsRoomIdPost$Json({
          hotelId,
          roomId,
          roomNumber
        }).pipe(
          map(response => {
            this.notificationService.success('QR code generated successfully');
            return HotelActions.generateQRCodeSuccess({ qrCode: response });
          }),
          catchError(error => {
            this.notificationService.error('Failed to generate QR code');
            return of(HotelActions.generateQRCodeFailure({
              error: error.message || 'Failed to generate QR code'
            }));
          })
        )
      )
    )
  );

  // Load QR Code Effect
  loadQRCode$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.loadQRCode),
      mergeMap(({ hotelId, roomId }) =>
        this.apiQrCodesService.apiHotelsHotelIdQrCodesRoomsRoomIdGet$Json({
          hotelId,
          roomId
        }).pipe(
          map(response => HotelActions.loadQRCodeSuccess({ qrCode: response, roomId })),
          catchError(error => {
            // Handle 404 as "no QR code exists" - treat as success with null
            // This allows the UI to show the "no QR code" state and generate button
            if (error.status === 404) {
              return of(HotelActions.loadQRCodeSuccess({ qrCode: null, roomId }));
            }
            // For other errors, dispatch failure
            const errorMessage = error.error?.error || error.error?.Error || error.message || 'Failed to load QR code';
            return of(HotelActions.loadQRCodeFailure({
              error: errorMessage
            }));
          })
        )
      )
    )
  );

  // Regenerate QR Code Effect
  regenerateQRCode$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.regenerateQRCode),
      mergeMap(({ hotelId, roomId, roomNumber }) =>
        this.apiQrCodesService.apiHotelsHotelIdQrCodesRoomsRoomIdRegeneratePost$Json({
          hotelId,
          roomId,
          body: {
            reason: 'Manager requested regeneration'
          }
        }).pipe(
          map(response => {
            this.notificationService.success('QR code regenerated successfully');
            return HotelActions.regenerateQRCodeSuccess({ qrCode: response });
          }),
          catchError(error => {
            this.notificationService.error('Failed to regenerate QR code');
            return of(HotelActions.regenerateQRCodeFailure({
              error: error.message || 'Failed to regenerate QR code'
            }));
          })
        )
      )
    )
  );

  // Activate QR Code Effect
  activateQRCode$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.activateQRCode),
      mergeMap(({ hotelId, roomId }) =>
        this.apiQrCodesService.apiHotelsHotelIdQrCodesRoomsRoomIdActivatePost$Json({
          hotelId,
          roomId
        }).pipe(
          map(response => {
            this.notificationService.success('QR code activated successfully');
            return HotelActions.activateQRCodeSuccess({ qrCode: response });
          }),
          catchError(error => {
            this.notificationService.error('Failed to activate QR code');
            return of(HotelActions.activateQRCodeFailure({
              error: error.message || 'Failed to activate QR code'
            }));
          })
        )
      )
    )
  );

  // Deactivate QR Code Effect
  deactivateQRCode$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.deactivateQRCode),
      mergeMap(({ hotelId, roomId }) =>
        this.apiQrCodesService.apiHotelsHotelIdQrCodesRoomsRoomIdDelete({ hotelId, roomId }).pipe(
          map(response => {
            this.notificationService.success('QR code deactivated successfully');
            return HotelActions.deactivateQRCodeSuccess({ roomId: roomId });
          }),
          catchError(error => {
            this.notificationService.error('Failed to deactivate QR code');
            return of(HotelActions.deactivateQRCodeFailure({
              error: error.message || 'Failed to deactivate QR code'
            }));
          })
        )
      )
    )
  );

  checkInGuest$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.checkInGuest),
      withLatestFrom(
        this.store.select(AppSelectors.selectCurrentHotel),
        this.store.select(HotelSelectors.selectRooms)
      ),
      switchMap(([action, currentHotel, rooms]) => {
        const selectedRoom = rooms.find(room => room.id === action.data.roomId);
        const guestName = `${action.data.firstName} ${action.data.lastName}`;
        
        return this.apiGuestManagementService.apiHotelsHotelIdGuestsCheckInPost$Json(
          {
            hotelId: action.hotelId!,
            body: action.data
          }
        ).pipe(
          map((response: GuestResponse) => {
            // Dispatch PIN dialog action with all necessary data
            // PIN is not stored in state for security
            return HotelActions.showGuestPinDialog({
              guestId: response.id!,
              pinCode: response.checkinPin!,
              hotelName: currentHotel?.name || 'Unknown Hotel',
              roomNumber: selectedRoom?.roomNumber || 'Unknown Room',
              guestName: guestName
            });
          }),
          catchError((error) =>
            of(HotelActions.checkInGuestFailure({
              error: error.message || 'An error occurred while checking in guest'
            }))
          )
        );
      })
    )
  );


  checkInGuestFailure$ = createEffect(() =>

    this.actions$.pipe(
      ofType(HotelActions.checkInGuestFailure),
      tap(() => {
        this.notificationService.error('Failed to check in guest');
      })
    ),
    { dispatch: false }
  );

  // Guest Management Effects
  loadGuests$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.loadGuests),
      mergeMap((action) =>
        this.apiGuestManagementService.apiHotelsHotelIdGuestsGet$Json({
          hotelId: action.hotelId,
          status: action.status,
          roomId: action.roomId,
          searchTerm: action.searchTerm,
          pageNumber: action.pageNumber || 1,
          pageSize: action.pageSize || 50
        }).pipe(
          map((response) =>
            HotelActions.loadGuestsSuccess({
              guests: response.items || [],
              totalCount: response.totalCount || 0,
              pageNumber: response.pageNumber || 1,
              pageSize: response.pageSize || 50
            })
          ),
          catchError((error) =>
            of(HotelActions.loadGuestsFailure({
              error: error.message || 'Failed to load guests'
            }))
          )
        )
      )
    )
  );

  resetGuestPin$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.resetGuestPin),
      mergeMap((action) =>
        this.apiGuestManagementService.apiHotelsHotelIdGuestsGuestIdResetPinPost$Json({
          hotelId: action.hotelId,
          guestId: action.guestId,
          body: { reason: action.reason || null }
        }).pipe(
          switchMap((response) => {
            // Get guest name from state for dialog
            return this.store.select(HotelSelectors.selectGuests).pipe(
              take(1),
              map((guests) => {
                const guest = guests.find(g => g.id === action.guestId);
                return HotelActions.resetGuestPinSuccess({
                  guestId: action.guestId,
                  newPinCode: response.newPinCode!,
                  isTemporaryPin: response.isTemporaryPin!
                });
              })
            );
          }),
          catchError((error) =>
            of(HotelActions.resetGuestPinFailure({
              error: error.message || 'Failed to reset guest PIN'
            }))
          )
        )
      )
    )
  );

  resetGuestPinSuccess$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.resetGuestPinSuccess),
      withLatestFrom(
        this.store.select(AppSelectors.selectCurrentHotel),
        this.store.select(HotelSelectors.selectGuests)
      ),
      map(([action, currentHotel, guests]) => {
        const guest = guests.find(g => g.id === action.guestId);
        const guestName = guest 
          ? `${guest.firstName || ''} ${guest.lastName || ''}`.trim() || 'Guest'
          : 'Guest';
        const roomNumber = guest?.roomNumber || 'Unknown';
        
        return HotelActions.showGuestPinDialog({
          guestId: action.guestId,
          pinCode: action.newPinCode,
          hotelName: currentHotel?.name || 'Unknown Hotel',
          roomNumber: roomNumber,
          guestName: guestName
        });
      })
    )
  );

  extendGuestStay$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.extendGuestStay),
      mergeMap((action) =>
        this.apiGuestManagementService.apiHotelsHotelIdGuestsGuestIdExtendStayPost$Json({
          hotelId: action.hotelId,
          guestId: action.guestId,
          body: { newCheckOutDate: action.newCheckOutDate }
        }).pipe(
          map((response) =>
            HotelActions.extendGuestStaySuccess({ guest: response })
          ),
          catchError((error) =>
            of(HotelActions.extendGuestStayFailure({
              error: error.message || 'Failed to extend guest stay'
            }))
          )
        )
      )
    )
  );

  extendGuestStaySuccess$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.extendGuestStaySuccess),
      tap(() => {
        this.notificationService.success('Guest stay extended successfully');
      })
    ),
    { dispatch: false }
  );

  extendGuestStayFailure$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.extendGuestStayFailure),
      tap(({ error }) => {
        this.notificationService.error(error || 'Failed to extend guest stay');
      })
    ),
    { dispatch: false }
  );

  earlyCheckoutGuest$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.earlyCheckoutGuest),
      mergeMap((action) =>
        this.apiGuestManagementService.apiHotelsHotelIdGuestsGuestIdEarlyCheckoutPost$Json({
          hotelId: action.hotelId,
          guestId: action.guestId,
          body: { reason: action.reason || null }
        }).pipe(
          map((response) =>
            HotelActions.earlyCheckoutGuestSuccess({ guest: response })
          ),
          catchError((error) =>
            of(HotelActions.earlyCheckoutGuestFailure({
              error: error.message || 'Failed to perform early checkout'
            }))
          )
        )
      )
    )
  );

  earlyCheckoutGuestSuccess$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.earlyCheckoutGuestSuccess),
      tap(() => {
        this.notificationService.success('Guest checked out successfully');
      })
    ),
    { dispatch: false }
  );

  earlyCheckoutGuestFailure$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.earlyCheckoutGuestFailure),
      tap(({ error }) => {
        this.notificationService.error(error || 'Failed to perform early checkout');
      })
    ),
    { dispatch: false }
  );

  // PIN Reset Log Effects
  loadPinResetLogs$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.loadPinResetLogs, HotelActions.loadGuestPinResetLogs),
      mergeMap((action) => {
        const hotelId = action.hotelId;
        let request = action.request;
        
        // If loading guest-specific logs, set guestId in request
        if ('guestId' in action) {
          request = { ...request, guestId: action.guestId };
        }

        // Build query parameters
        let params = new HttpParams();
        if (request.pageNumber) params = params.set('pageNumber', request.pageNumber.toString());
        if (request.pageSize) params = params.set('pageSize', request.pageSize.toString());
        if (request.guestId) params = params.set('guestId', request.guestId);
        if (request.resetType !== null && request.resetType !== undefined) {
          params = params.set('resetType', request.resetType.toString());
        }
        if (request.resetByUserId) params = params.set('resetByUserId', request.resetByUserId);
        if (request.dateFrom) params = params.set('dateFrom', request.dateFrom);
        if (request.dateTo) params = params.set('dateTo', request.dateTo);
        if (request.success !== null && request.success !== undefined) {
          params = params.set('success', request.success.toString());
        }

        const baseUrl = this.apiConfig.rootUrl;
        const url = 'guestId' in action
          ? `${baseUrl}/api/hotels/${hotelId}/pin-reset-logs/guests/${action.guestId}`
          : `${baseUrl}/api/hotels/${hotelId}/pin-reset-logs`;

        return this.http.get<PagedPinResetLogResponse>(url, { params }).pipe(
          map((response) => HotelActions.loadPinResetLogsSuccess({ response })),
          catchError((error) => {
            const errorMessage = error.error?.message || error.message || 'Failed to load PIN reset logs';
            return of(HotelActions.loadPinResetLogsFailure({ error: errorMessage }));
          })
        );
      })
    )
  );

  loadPinResetLogsFailure$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.loadPinResetLogsFailure),
      tap(({ error }) => {
        this.notificationService.error(error || 'Failed to load PIN reset logs');
      })
    ),
    { dispatch: false }
  );

  // Bulk Create Rooms Effect
  bulkCreateRooms$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.bulkCreateRooms),
      mergeMap(({ hotelId, request }) =>
        this.apiRoomsService.apiHotelsHotelIdRoomsBulkPost$Json({ hotelId, body: request }).pipe(
          map(response => {
            this.notificationService.success(`Successfully created ${response?.successful || 0} rooms`);
            return HotelActions.bulkCreateRoomsSuccess({ response });
          }),
          catchError(error => {
            const errorMessage = error.error?.message || error.message || 'Failed to bulk create rooms';
            this.notificationService.error(errorMessage);
            return of(HotelActions.bulkCreateRoomsFailure({ error: errorMessage }));
          })
        )
      )
    )
  );

  // Bulk Create Rooms Success Effect - Show result dialog
  bulkCreateRoomsSuccess$ = createEffect(() =>
    this.actions$.pipe(
      ofType(HotelActions.bulkCreateRoomsSuccess),
      tap(({ response }) => {
        // The component will handle showing the result dialog and refreshing the list
        // This effect just ensures the success notification is shown
      })
    ),
    { dispatch: false }
  );

}


