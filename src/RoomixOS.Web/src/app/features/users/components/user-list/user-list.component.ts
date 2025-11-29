import { CommonModule } from '@angular/common';
import { AfterViewInit, ChangeDetectionStrategy, Component, OnInit, OnDestroy, ViewChild } from '@angular/core';
import { RouterModule } from '@angular/router';
import { Store } from '@ngrx/store';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { MatDialog } from '@angular/material/dialog';
import { MaterialModule } from '../../../../material.module';
import { TablerIconsModule } from 'angular-tabler-icons';
import { MatTableDataSource, MatTable } from '@angular/material/table';
import { MatPaginator } from '@angular/material/paginator';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import * as UsersActions from '../../store/users.actions';
import * as UsersSelectors from '../../store/users.selectors';
import { UserResponse } from '../../../../api-client/models';
import { UserDialogComponent } from '../user-dialog/user-dialog.component';

@Component({
    selector: 'app-user-list',
    standalone: true,
    imports: [
        CommonModule,
        TranslateModule,
        MaterialModule,
        RouterModule,
        TablerIconsModule
    ],
    templateUrl: './user-list.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class UserListComponent implements OnInit, AfterViewInit, OnDestroy {
    @ViewChild(MatTable, { static: true }) table: MatTable<UserResponse> = Object.create(null);
    @ViewChild(MatPaginator, { static: true }) paginator: MatPaginator = Object.create(null);

    // Kitchen Sink pattern properties
    searchText: string = '';
    displayedColumns: string[] = ['name', 'email', 'roles', 'status', 'action'];
    dataSource = new MatTableDataSource<UserResponse>([]);

    // Pagination properties
    pageSize = 10;
    pageIndex = 0;
    totalCount = 0;
    allUsers: UserResponse[] = []; // Store all users for client-side operations

    // Memory management
    private destroy$ = new Subject<void>();

    // NgRx selectors
    isLoading$ = this.store.select(UsersSelectors.selectUsersLoading);
    error$ = this.store.select(UsersSelectors.selectUsersError);
    totalCount$ = this.store.select(UsersSelectors.selectUsersTotalCount);

    constructor(
        private store: Store,
        private dialog: MatDialog,
        private translate: TranslateService
    ) {
        // Subscribe to users data and update dataSource with proper cleanup
        this.store.select(UsersSelectors.selectAllUsers)
            .pipe(takeUntil(this.destroy$))
            .subscribe(users => {
                this.allUsers = users || [];
                this.updateDataSource();
            });

        // Subscribe to total count for pagination with proper cleanup
        this.store.select(UsersSelectors.selectUsersTotalCount)
            .pipe(takeUntil(this.destroy$))
            .subscribe(count => {
                this.totalCount = count;
            });
    }

    ngOnInit(): void {
        this.loadUsers();
    }

    ngAfterViewInit(): void {
        // Connect paginator to dataSource (Kitchen Sink pattern)
        this.dataSource.paginator = this.paginator;
    }

    ngOnDestroy(): void {
        // Clean up subscriptions to prevent memory leaks
        this.destroy$.next();
        this.destroy$.complete();
    }

    loadUsers(): void {
        // Load all manageable users for client-side pagination and search
        this.store.dispatch(UsersActions.loadUsers());
    }

    updateDataSource(): void {
        // Apply client-side pagination to all users
        const startIndex = this.pageIndex * this.pageSize;
        const endIndex = startIndex + this.pageSize;
        const paginatedUsers = this.allUsers.slice(startIndex, endIndex);
        
        this.dataSource.data = paginatedUsers;
        this.totalCount = this.allUsers.length;
    }

    // Kitchen Sink pattern - Search functionality
    applyFilter(filterValue: string): void {
        this.searchText = filterValue.trim().toLowerCase();
        
        // Custom filter predicate to search across all columns
        this.dataSource.filterPredicate = (data: UserResponse, filter: string) => {
            if (!filter) return true;
            
            const searchText = filter.toLowerCase();
            
            // Search in name (first name + last name)
            const fullName = this.getUserDisplayName(data).toLowerCase();
            if (fullName.includes(searchText)) return true;
            
            // Search in email
            if (data.email && data.email.toLowerCase().includes(searchText)) return true;
            
            // Search in roles
            const roleNames = this.getRoleNames(data);
            if (roleNames.some(role => role.toLowerCase().includes(searchText))) return true;
            
            // Search in status
            const status = data.isActive ? 'active' : 'inactive';
            if (status.includes(searchText)) return true;
            
            // Search in department
            if (data.department && data.department.toLowerCase().includes(searchText)) return true;
            
            return false;
        };
        
        this.dataSource.filter = this.searchText;
        
        // Reset to first page when filtering
        if (this.dataSource.paginator) {
            this.dataSource.paginator.firstPage();
        }
    }

    // Pagination event handlers
    onPageChange(event: any): void {
        this.pageIndex = event.pageIndex;
        this.pageSize = event.pageSize;
        this.updateDataSource();
    }

    onPageSizeChange(event: any): void {
        this.pageSize = event.value;
        this.pageIndex = 0; // Reset to first page
        this.updateDataSource();
    }

    // Kitchen Sink Pattern - Dialog Methods
    openDialog(action: string, user?: UserResponse): void {
        const dialogData = {
            action: action,
            user: user
        };

        const dialogRef = this.dialog.open(UserDialogComponent, {
            data: dialogData,
            width: '800px',
            maxHeight: '90vh'
        });

        dialogRef.afterClosed()
            .pipe(takeUntil(this.destroy$))
            .subscribe((result) => {
                if (result && result.event !== 'Cancel') {
                    if (result.event === 'Add') {
                        this.addUser(result.data);
                    } else if (result.event === 'Update') {
                        this.updateUser(result.userId, result.data);
                    } else if (result.event === 'Delete') {
                        this.deleteUser(result.data.id);
                    }
                }
            });
    }

    // Kitchen Sink Pattern - CRUD Operations
    addUser(userData: any): void {
        this.store.dispatch(UsersActions.createUser({ user: userData }));
        // TODO: Show success notification
    }

    updateUser(userId: string, userData: any): void {
        this.store.dispatch(UsersActions.updateUser({ id: userId, user: userData }));
        // TODO: Show success notification
    }

    deleteUser(userId: string): void {
        this.store.dispatch(UsersActions.deleteUser({ id: userId }));
        // TODO: Show success notification
    }

    onDeleteUser(userId: string): void {
        const confirmMessage = this.translate.instant('USERS.DELETE_CONFIRMATION');
        if (confirm(confirmMessage)) {
            this.deleteUser(userId);
        }
    }

    getRoleNames(user: UserResponse): string[] {
        return user.roles?.map(role => role.name || 'Unknown') || [];
    }

    getUserDisplayName(user: UserResponse): string {
        const firstName = user.firstName || 'Unknown';
        const lastName = user.lastName || 'User';
        return `${firstName} ${lastName}`;
    }

    getUserInitials(user: UserResponse): string {
        const first = (user.firstName || 'U').charAt(0).toUpperCase();
        const last = (user.lastName || 'U').charAt(0).toUpperCase();
        return `${first}${last}`;
    }

    // Toggle user status functionality
    onToggleUserStatus(userId: string, isActive: boolean): void {
        if (isActive) {
            this.store.dispatch(UsersActions.activateUser({ userId }));
        } else {
            this.store.dispatch(UsersActions.deactivateUser({ userId }));
        }
    }
}
