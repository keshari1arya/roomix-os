import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { of } from 'rxjs';
import { catchError, map, mergeMap, tap } from 'rxjs/operators';
import { UpdateTenantRequest, TenantResponse } from 'src/app/api-client/models';
import { TenantService } from '../../../api-client/services/tenant.service';
import { NotificationService } from '../../../core/services/notification.service';
import * as TenantActions from './tenant.actions';

@Injectable()
export class TenantEffects {
    constructor(
        private actions$: Actions,
        private tenantService: TenantService,
        private notificationService: NotificationService,
        private router: Router
    ) { }



    // Load My Tenant Effect
    loadMyTenant$ = createEffect(() =>
        this.actions$.pipe(
            ofType(TenantActions.loadMyTenant),
            mergeMap(() => {
                return this.tenantService.apiTenantMyGet().pipe(
                    map((tenant: TenantResponse) => TenantActions.loadMyTenantSuccess({ tenant })),
                    catchError((error) => {
                        const errorMessage = error.errorMessage || error.message || 'TENANT.LOAD_ERROR';
                        return of(TenantActions.loadMyTenantFailure({ error: errorMessage }));
                    })
                );
            })
        )
    );

    // Check Tenant Exists Effect
    checkMyTenantExists$ = createEffect(() =>
        this.actions$.pipe(
            ofType(TenantActions.checkMyTenantExists),
            mergeMap(() =>
                this.tenantService.apiTenantMyGet().pipe(
                    mergeMap((tenant: TenantResponse) => {
                        if (tenant) {
                            return of(TenantActions.checkMyTenantExistsSuccess({
                                hasTenant: true,
                                tenant
                            }));
                        } else {
                            return of(TenantActions.checkMyTenantExistsSuccess({
                                hasTenant: false,
                                tenant: null
                            }));
                        }
                    }),
                    catchError((error) => {
                        const errorMessage = error.errorMessage || error.message || 'TENANT.CHECK_ERROR';
                        return of(TenantActions.checkMyTenantExistsFailure({ error: errorMessage }));
                    })
                )
            )
        )
    );

    // Update Tenant Effect
    updateTenant$ = createEffect(() =>
        this.actions$.pipe(
            ofType(TenantActions.updateTenant),
            mergeMap((request: UpdateTenantRequest & { tenantId: string }) =>
                this.tenantService.apiTenantTenantIdPut({
                    tenantId: request.tenantId,
                    body: request
                }).pipe(
                    map((tenant: any) => TenantActions.updateTenantSuccess({ tenant })),
                    catchError((error) => {
                        const errorMessage = error.errorMessage || error.message || 'TENANT.UPDATE_ERROR';
                        return of(TenantActions.updateTenantFailure({ error: errorMessage }));
                    })
                )
            )
        )
    );

    // Update Tenant Success Effect
    updateTenantSuccess$ = createEffect(() =>
        this.actions$.pipe(
            ofType(TenantActions.updateTenantSuccess),
            tap(() => {
                this.notificationService.success('TENANT.UPDATE_SUCCESS');
            })
        ),
        { dispatch: false }
    );
}
