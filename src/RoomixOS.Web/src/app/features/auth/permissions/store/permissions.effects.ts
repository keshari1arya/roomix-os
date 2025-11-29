import { Injectable, inject } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { catchError, map, switchMap, tap } from 'rxjs/operators';
import { of } from 'rxjs';
import { PermissionManagementService, RoleManagementService } from 'src/app/api-client/services';
import { MatSnackBar } from '@angular/material/snack-bar';
import * as PermissionsActions from './permissions.actions';

@Injectable()
export class PermissionsEffects {
  private snackBar = inject(MatSnackBar);

  loadPermissions$ = createEffect(() =>
    this.actions$.pipe(
      ofType(PermissionsActions.loadPermissions),
      switchMap(() =>
        this.roleManagementService.apiRolesPermissionsGet().pipe(
          map((permissions) => {
            return PermissionsActions.loadPermissionsSuccess({ permissions: permissions || [] });
          }),
          catchError((error) => {
            const errorMessage = error?.error?.message || 'Failed to load permissions';
            this.snackBar.open(errorMessage, 'Close', { duration: 5000 });
            return of(PermissionsActions.loadPermissionsFailure({ error: errorMessage }));
          })
        )
      )
    )
  );

  loadPermissionById$ = createEffect(() =>
    this.actions$.pipe(
      ofType(PermissionsActions.loadPermissionById),
      switchMap(({ id }) =>
        this.permissionManagementService.apiPermissionsIdGet({ id }).pipe(
          map((permission) => PermissionsActions.loadPermissionByIdSuccess({ permission })),
          catchError((error) => {
            const errorMessage = error?.error?.message || 'Failed to load permission';
            this.snackBar.open(errorMessage, 'Close', { duration: 5000 });
            return of(PermissionsActions.loadPermissionByIdFailure({ error: errorMessage }));
          })
        )
      )
    )
  );

  createPermission$ = createEffect(() =>
    this.actions$.pipe(
      ofType(PermissionsActions.createPermission),
      switchMap(({ request }) =>
        this.permissionManagementService.apiPermissionsPost({ body: request }).pipe(
          map((permission) => {
            this.snackBar.open('Permission created successfully', 'Close', { duration: 3000 });
            return PermissionsActions.createPermissionSuccess({ permission });
          }),
          catchError((error) => {
            const errorMessage = error?.error?.message || 'Failed to create permission';
            this.snackBar.open(errorMessage, 'Close', { duration: 5000 });
            return of(PermissionsActions.createPermissionFailure({ error: errorMessage }));
          })
        )
      )
    )
  );

  updatePermission$ = createEffect(() =>
    this.actions$.pipe(
      ofType(PermissionsActions.updatePermission),
      switchMap(({ id, request }) =>
        this.permissionManagementService.apiPermissionsIdPut({ id, body: request }).pipe(
          map((permission) => {
            this.snackBar.open('Permission updated successfully', 'Close', { duration: 3000 });
            return PermissionsActions.updatePermissionSuccess({ permission });
          }),
          catchError((error) => {
            const errorMessage = error?.error?.message || 'Failed to update permission';
            this.snackBar.open(errorMessage, 'Close', { duration: 5000 });
            return of(PermissionsActions.updatePermissionFailure({ error: errorMessage }));
          })
        )
      )
    )
  );

  deletePermission$ = createEffect(() =>
    this.actions$.pipe(
      ofType(PermissionsActions.deletePermission),
      switchMap(({ id }) =>
        this.permissionManagementService.apiPermissionsIdDelete({ id }).pipe(
          map(() => {
            this.snackBar.open('Permission deleted successfully', 'Close', { duration: 3000 });
            return PermissionsActions.deletePermissionSuccess({ id });
          }),
          catchError((error) => {
            const errorMessage = error?.error?.message || 'Failed to delete permission';
            this.snackBar.open(errorMessage, 'Close', { duration: 5000 });
            return of(PermissionsActions.deletePermissionFailure({ error: errorMessage }));
          })
        )
      )
    )
  );

  constructor(
    private actions$: Actions,
    private permissionManagementService: PermissionManagementService,
    private roleManagementService: RoleManagementService
  ) {}
}

