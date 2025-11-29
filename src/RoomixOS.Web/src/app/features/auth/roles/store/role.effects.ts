import { Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { catchError, map, switchMap, tap } from 'rxjs/operators';
import { of } from 'rxjs';
import { RoleManagementService } from 'src/app/api-client/services/role-management.service';
import { MatSnackBar } from '@angular/material/snack-bar';
import * as RoleActions from './role.actions';

@Injectable()
export class RoleEffects {
  constructor(
    private actions$: Actions,
    private roleManagementService: RoleManagementService,
    private snackBar: MatSnackBar
  ) { }

  loadRoles$ = createEffect(() =>
    this.actions$.pipe(
      ofType(RoleActions.loadRoles),
      switchMap(() =>
        this.roleManagementService.apiRolesAllGet().pipe(
          map((roles) => RoleActions.loadRolesSuccess({ roles })),
          catchError((error) => {
            const errorMessage = error?.error?.message || 'Failed to load roles';
            this.snackBar.open(errorMessage, 'Close', { duration: 5000 });
            return of(RoleActions.loadRolesFailure({ error: errorMessage }));
          })
        )
      )
    )
  );

  loadRoleById$ = createEffect(() =>
    this.actions$.pipe(
      ofType(RoleActions.loadRoleById),
      switchMap(({ id }) =>
        this.roleManagementService.apiRolesIdGet({ id }).pipe(
          map((role) => RoleActions.loadRoleByIdSuccess({ role })),
          catchError((error) => {
            const errorMessage = error?.error?.message || 'Failed to load role';
            this.snackBar.open(errorMessage, 'Close', { duration: 5000 });
            return of(RoleActions.loadRoleByIdFailure({ error: errorMessage }));
          })
        )
      )
    )
  );

  createRole$ = createEffect(() =>
    this.actions$.pipe(
      ofType(RoleActions.createRole),
      switchMap(({ request }) =>
        this.roleManagementService.apiRolesPost({ body: request }).pipe(
          map((role) => {
            this.snackBar.open('Role created successfully', 'Close', { duration: 3000 });
            return RoleActions.createRoleSuccess({ role });
          }),
          catchError((error) => {
            const errorMessage = error?.error?.message || 'Failed to create role';
            this.snackBar.open(errorMessage, 'Close', { duration: 5000 });
            return of(RoleActions.createRoleFailure({ error: errorMessage }));
          })
        )
      )
    )
  );

  loadPermissions$ = createEffect(() =>
    this.actions$.pipe(
      ofType(RoleActions.loadPermissions),
      switchMap(() =>
        this.roleManagementService.apiRolesPermissionsGet().pipe(
          map((permissions) => RoleActions.loadPermissionsSuccess({ permissions })),
          catchError((error) => {
            const errorMessage = error?.error?.message || 'Failed to load permissions';
            this.snackBar.open(errorMessage, 'Close', { duration: 5000 });
            return of(RoleActions.loadPermissionsFailure({ error: errorMessage }));
          })
        )
      )
    )
  );

  loadAllPermissions$ = createEffect(() =>
    this.actions$.pipe(
      ofType(RoleActions.loadAllPermissions),
      switchMap(() =>
        this.roleManagementService.apiRolesPermissionsGet().pipe(
          map((permissions) => RoleActions.loadAllPermissionsSuccess({ permissions })),
          catchError((error) => {
            const errorMessage = error?.error?.message || 'Failed to load all permissions';
            this.snackBar.open(errorMessage, 'Close', { duration: 5000 });
            return of(RoleActions.loadAllPermissionsFailure({ error: errorMessage }));
          })
        )
      )
    )
  );

  assignPermissionsToRole$ = createEffect(() =>
    this.actions$.pipe(
      ofType(RoleActions.assignPermissionsToRole),
      switchMap(({ roleId, permissionIds }) =>
        this.roleManagementService.apiRolesIdPermissionsPost({
          id: roleId,
          body: { permissionIds }
        }).pipe(
          map((role) => {
            this.snackBar.open('Permissions assigned successfully', 'Close', { duration: 3000 });
            return RoleActions.assignPermissionsToRoleSuccess({ role });
          }),
          catchError((error) => {
            const errorMessage = error?.error?.message || 'Failed to assign permissions';
            this.snackBar.open(errorMessage, 'Close', { duration: 5000 });
            return of(RoleActions.assignPermissionsToRoleFailure({ error: errorMessage }));
          })
        )
      )
    )
  );

  removePermissionsFromRole$ = createEffect(() =>
    this.actions$.pipe(
      ofType(RoleActions.removePermissionsFromRole),
      switchMap(({ roleId, permissionIds }) =>
        this.roleManagementService.apiRolesIdPermissionsDelete({
          id: roleId,
          body: permissionIds
        }).pipe(
          map((role) => {
            this.snackBar.open('Permissions removed successfully', 'Close', { duration: 3000 });
            return RoleActions.removePermissionsFromRoleSuccess({ role });
          }),
          catchError((error) => {
            const errorMessage = error?.error?.message || 'Failed to remove permissions';
            this.snackBar.open(errorMessage, 'Close', { duration: 5000 });
            return of(RoleActions.removePermissionsFromRoleFailure({ error: errorMessage }));
          })
        )
      )
    )
  );
}
