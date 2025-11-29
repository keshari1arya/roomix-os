import { Injectable, inject } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { Store } from '@ngrx/store';
import { of } from 'rxjs';
import { catchError, map, mergeMap, withLatestFrom } from 'rxjs/operators';
import * as UsersActions from './users.actions';
import * as UsersSelectors from './users.selectors';
import { UsersService, RoleManagementService } from '../../../api-client/services';
import { CreateUserRequest } from '../../../api-client/models';
import { NotificationService } from '../../../core/services/notification.service';

@Injectable()
export class UsersEffects {
    private notificationService = inject(NotificationService);

    loadUsers$ = createEffect(() =>
        this.actions$.pipe(
            ofType(UsersActions.loadUsers),
            mergeMap(() => {
                // Load manageable users (hierarchical filtering) for client-side pagination and search
                return this.usersService.apiUsersManageableGet().pipe(
                    map((users) => UsersActions.loadUsersSuccess({ 
                        users: users || [], 
                        totalCount: users?.length || 0 
                    })),
                    catchError((error) => of(UsersActions.loadUsersFailure({ 
                        error: error.message || 'Failed to load manageable users' 
                    })))
                );
            })
        )
    );

    createUser$ = createEffect(() =>
        this.actions$.pipe(
            ofType(UsersActions.createUser),
            mergeMap(({ user }) => {
                const createRequest = user as CreateUserRequest;
                return this.usersService.apiUsersPost({ body: createRequest }).pipe(
                    mergeMap((createdUser) => {
                        this.notificationService.success(`User ${createdUser.firstName} ${createdUser.lastName} created successfully!`);
                        return [
                            UsersActions.createUserSuccess({ user: createdUser }),
                            UsersActions.loadUsers() // Reload users list
                        ];
                    }),
                    catchError((error) => {
                        this.notificationService.error('Failed to create user. Please try again.');
                        return of(UsersActions.createUserFailure({ 
                            error: error.message || 'Failed to create user' 
                        }));
                    })
                );
            })
        )
    );

    updateUser$ = createEffect(() =>
        this.actions$.pipe(
            ofType(UsersActions.updateUser),
            mergeMap(({ id, user }) => {
                return this.usersService.apiUsersIdPut({ id, body: user }).pipe(
                    mergeMap((updatedUser) => {
                        this.notificationService.success(`User ${updatedUser.firstName} ${updatedUser.lastName} updated successfully!`);
                        return [
                            UsersActions.updateUserSuccess({ user: updatedUser }),
                            UsersActions.loadUsers() // Reload users list
                        ];
                    }),
                    catchError((error) => {
                        this.notificationService.error('Failed to update user. Please try again.');
                        return of(UsersActions.updateUserFailure({ 
                            error: error.message || 'Failed to update user' 
                        }));
                    })
                );
            })
        )
    );

    deleteUser$ = createEffect(() =>
        this.actions$.pipe(
            ofType(UsersActions.deleteUser),
            mergeMap(({ id }) => {
                return this.usersService.apiUsersIdDelete({ id }).pipe(
                    map(() => UsersActions.deleteUserSuccess({ id })),
                    catchError((error) => of(UsersActions.deleteUserFailure({ 
                        error: error.message || 'Failed to delete user' 
                    })))
                );
            })
        )
    );

    loadRoles$ = createEffect(() =>
        this.actions$.pipe(
            ofType(UsersActions.loadRoles),
            mergeMap(() => {
                return this.usersService.apiUsersAssignableRolesGet().pipe(
                    map((roles) => UsersActions.loadRolesSuccess({ roles: roles || [] })),
                    catchError((error) => of(UsersActions.loadRolesFailure({ 
                        error: error.message || 'Failed to load roles' 
                    })))
                );
            })
        )
    );

    assignRoleToUser$ = createEffect(() =>
        this.actions$.pipe(
            ofType(UsersActions.assignRoleToUser),
            mergeMap(({ userId, roleId }) => {
                return this.usersService.apiUsersIdRolesRoleIdPost({ id: userId, roleId }).pipe(
                    map(() => UsersActions.assignRoleToUserSuccess({ userId, roleId })),
                    catchError((error) => of(UsersActions.assignRoleToUserFailure({ 
                        error: error.message || 'Failed to assign role' 
                    })))
                );
            })
        )
    );

    removeRoleFromUser$ = createEffect(() =>
        this.actions$.pipe(
            ofType(UsersActions.removeRoleFromUser),
            mergeMap(({ userId, roleId }) => {
                return this.usersService.apiUsersIdRolesRoleIdDelete({ id: userId, roleId }).pipe(
                    map(() => UsersActions.removeRoleFromUserSuccess({ userId, roleId })),
                    catchError((error) => of(UsersActions.removeRoleFromUserFailure({ 
                        error: error.message || 'Failed to remove role' 
                    })))
                );
            })
        )
    );

    activateUser$ = createEffect(() =>
        this.actions$.pipe(
            ofType(UsersActions.activateUser),
            mergeMap(({ userId }) => {
                return this.usersService.apiUsersIdActivatePost({ id: userId }).pipe(
                    mergeMap(() => {
                        this.notificationService.success('User activated successfully!');
                        return [
                            UsersActions.activateUserSuccess(),
                            UsersActions.loadUsers() // Reload users list
                        ];
                    }),
                    catchError((error) => {
                        this.notificationService.error('Failed to activate user. Please try again.');
                        return of(UsersActions.activateUserFailure({ 
                            error: error.message || 'Failed to activate user' 
                        }));
                    })
                );
            })
        )
    );

    deactivateUser$ = createEffect(() =>
        this.actions$.pipe(
            ofType(UsersActions.deactivateUser),
            mergeMap(({ userId }) => {
                return this.usersService.apiUsersIdDeactivatePost({ id: userId }).pipe(
                    mergeMap(() => {
                        this.notificationService.success('User deactivated successfully!');
                        return [
                            UsersActions.deactivateUserSuccess(),
                            UsersActions.loadUsers() // Reload users list
                        ];
                    }),
                    catchError((error) => {
                        this.notificationService.error('Failed to deactivate user. Please try again.');
                        return of(UsersActions.deactivateUserFailure({ 
                            error: error.message || 'Failed to deactivate user' 
                        }));
                    })
                );
            })
        )
    );
    

    constructor(
        private actions$: Actions,
        private store: Store,
        private usersService: UsersService,
        private roleManagementService: RoleManagementService
    ) { }
}
