import { Component, OnInit, ChangeDetectionStrategy, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable, Subject } from 'rxjs';
import { map, takeUntil, distinctUntilChanged, take } from 'rxjs/operators';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatDialog } from '@angular/material/dialog';
import { MaterialModule } from 'src/app/material.module';
import { IconModule } from 'src/app/icon/icon.module';
import { RoleDetailResponse, PermissionSummaryResponse } from 'src/app/api-client/models';
import * as RoleSelectors from '../../store/role.selectors';
import * as RoleActions from '../../store/role.actions';
import { AddPermissionDialogComponent } from '../add-permission-dialog/add-permission-dialog.component';

@Component({
  selector: 'app-role-details',
  standalone: true,
  imports: [
    CommonModule, 
    MaterialModule,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatTooltipModule,
    MatFormFieldModule,
    MatInputModule,
    MatCheckboxModule,
    MatProgressSpinnerModule,
    MatPaginatorModule,
    IconModule
  ],
  templateUrl: './role-details.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RoleDetailsComponent implements OnInit, OnDestroy {
  
  roleId: string | null = null;
  role$: Observable<RoleDetailResponse | null>;
  loading$: Observable<boolean>;
  error$: Observable<string | null>;
  filteredPermissions$: Observable<PermissionSummaryResponse[]>;
  paginatedPermissions$: Observable<PermissionSummaryResponse[]>;
  
  // Permission assignment states
  assigningPermissions$: Observable<boolean>;
  assignPermissionsError$: Observable<string | null>;
  
  // Permission removal states
  removingPermissions$: Observable<boolean>;
  removePermissionsError$: Observable<string | null>;

  // Permission table configuration
  permissionColumns: string[] = [
    'name',
    'description',
    'action',
    'resource',
    'actions'
  ];

  permissionFilter: string = '';
  selectedPermissions: Set<string> = new Set();
  private destroy$ = new Subject<void>();
  
  // Pagination properties
  pageSize: number = 10;
  pageIndex: number = 0;
  totalPermissions: number = 0;

  constructor(
    private route: ActivatedRoute,
    private store: Store,
    private dialog: MatDialog
  ) {}

  ngOnInit(): void {
    // Get the role ID from the route parameters
    this.roleId = this.route.snapshot.paramMap.get('id');
    
    // Set up observables
    this.role$ = this.store.select(RoleSelectors.selectCurrentRole);
    this.loading$ = this.store.select(RoleSelectors.selectCurrentRoleLoading);
    this.error$ = this.store.select(RoleSelectors.selectCurrentRoleError);
    
    // Permission assignment states
    this.assigningPermissions$ = this.store.select(RoleSelectors.selectAssigningPermissions);
    this.assignPermissionsError$ = this.store.select(RoleSelectors.selectAssignPermissionsError);
    
    // Permission removal states
    this.removingPermissions$ = this.store.select(RoleSelectors.selectRemovingPermissions);
    this.removePermissionsError$ = this.store.select(RoleSelectors.selectRemovePermissionsError);
    
    // Load role if ID is provided
    if (this.roleId) {
      this.loadRole();
    }
    
    // Set up filtered permissions observable
    this.filteredPermissions$ = this.role$.pipe(
      map(role => {
        if (!role?.permissions) return [];
        if (!this.permissionFilter) return role.permissions;
        
        return role.permissions.filter(permission =>
          permission.name?.toLowerCase().includes(this.permissionFilter.toLowerCase()) ||
          permission.description?.toLowerCase().includes(this.permissionFilter.toLowerCase()) ||
          permission.action?.toLowerCase().includes(this.permissionFilter.toLowerCase()) ||
          permission.resource?.toLowerCase().includes(this.permissionFilter.toLowerCase())
        );
      })
    );

    // Set up paginated permissions observable
    this.paginatedPermissions$ = this.filteredPermissions$.pipe(
      map(permissions => {
        this.totalPermissions = permissions.length;
        const startIndex = this.pageIndex * this.pageSize;
        const endIndex = startIndex + this.pageSize;
        return permissions.slice(startIndex, endIndex);
      })
    );

    // Watch for route parameter changes
    this.route.paramMap
      .pipe(
        takeUntil(this.destroy$),
        distinctUntilChanged((prev, curr) => prev.get('id') === curr.get('id'))
      )
      .subscribe(params => {
        const newRoleId = params.get('id');
        if (newRoleId && newRoleId !== this.roleId) {
          this.roleId = newRoleId;
          this.loadRole();
        }
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private loadRole(): void {
    if (this.roleId) {
      this.store.dispatch(RoleActions.loadRoleById({ id: this.roleId }));
    }
  }

  applyPermissionFilter(filterValue: string): void {
    this.permissionFilter = filterValue;
    this.pageIndex = 0; // Reset to first page when filtering
    
    // Update filtered permissions
    this.filteredPermissions$ = this.role$!.pipe(
      map(role => {
        if (!role?.permissions) return [];
        if (!this.permissionFilter) return role.permissions;
        
        return role.permissions.filter(permission =>
          permission.name?.toLowerCase().includes(this.permissionFilter.toLowerCase()) ||
          permission.description?.toLowerCase().includes(this.permissionFilter.toLowerCase()) ||
          permission.action?.toLowerCase().includes(this.permissionFilter.toLowerCase()) ||
          permission.resource?.toLowerCase().includes(this.permissionFilter.toLowerCase())
        );
      })
    );

    // Update paginated permissions
    this.updatePaginatedPermissions();
  }

  clearPermissionFilters(): void {
    this.permissionFilter = '';
    this.pageIndex = 0; // Reset to first page when clearing filters
    
    // Reset to show all permissions
    this.filteredPermissions$ = this.role$!.pipe(
      map(role => role?.permissions || [])
    );

    // Update paginated permissions
    this.updatePaginatedPermissions();
  }

  onPermissionSelect(event: { checked: boolean }, permission: PermissionSummaryResponse): void {
    if (event.checked) {
      this.selectedPermissions.add(permission.id);
    } else {
      this.selectedPermissions.delete(permission.id);
    }
  }

  isPermissionSelected(permissionId: string): boolean {
    return this.selectedPermissions.has(permissionId);
  }

  hasSelectedPermissions(): boolean {
    return this.selectedPermissions.size > 0;
  }

  addPermissions(): void {
    if (!this.roleId) return;

    // Get current role permissions once and open dialog
    this.role$.pipe(
      takeUntil(this.destroy$),
      take(1) // Only take the first emission to prevent re-opening
    ).subscribe(role => {
      const dialogRef = this.dialog.open(AddPermissionDialogComponent, {
        width: '700px',
        maxWidth: '90vw',
        height: '500px',
        maxHeight: '90vh',
        data: {
          roleId: this.roleId,
          currentPermissions: role?.permissions || []
        },
        disableClose: false
      });
    });
  }

  removePermissions(): void {
    if (this.selectedPermissions.size > 0 && this.roleId) {
      const selectedPermissionIds = Array.from(this.selectedPermissions);
      
      // Dispatch action to remove permissions from role
      this.store.dispatch(RoleActions.removePermissionsFromRole({
        roleId: this.roleId,
        permissionIds: selectedPermissionIds
      }));
      
      // Clear selection after dispatching action
      this.selectedPermissions.clear();
    }
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.updatePaginatedPermissions();
  }

  private updatePaginatedPermissions(): void {
    this.paginatedPermissions$ = this.filteredPermissions$.pipe(
      map(permissions => {
        this.totalPermissions = permissions.length;
        const startIndex = this.pageIndex * this.pageSize;
        const endIndex = startIndex + this.pageSize;
        return permissions.slice(startIndex, endIndex);
      })
    );
  }
}