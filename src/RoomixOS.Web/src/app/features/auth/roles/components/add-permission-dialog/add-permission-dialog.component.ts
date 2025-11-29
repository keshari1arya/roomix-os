import { Component, Inject, OnInit, ChangeDetectionStrategy, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MaterialModule } from 'src/app/material.module';
import { IconModule } from 'src/app/icon/icon.module';
import { Observable, startWith, takeUntil, Subject } from 'rxjs';
import { FormControl } from '@angular/forms';
import { Store } from '@ngrx/store';
import { PermissionSummaryResponse } from 'src/app/api-client/models';
import * as RoleActions from '../../store/role.actions';
import * as RoleSelectors from '../../store/role.selectors';

export interface PermissionDialogData {
  roleId: string;
  currentPermissions: PermissionSummaryResponse[];
}

@Component({
  selector: 'app-add-permission-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MaterialModule,
    MatDialogModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatCheckboxModule,
    MatTableModule,
    MatTooltipModule,
    IconModule
  ],
  templateUrl: './add-permission-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AddPermissionDialogComponent implements OnInit, OnDestroy {
  
  searchControl = new FormControl('');
  selectedPermissions: Set<string> = new Set();
  private destroy$ = new Subject<void>();
  
  // Store observables
  loading$: Observable<boolean>;
  error$: Observable<string | null>;
  
  // Local permissions data to prevent re-triggering
  private localPermissions: PermissionSummaryResponse[] = [];
  filteredPermissions: PermissionSummaryResponse[] = [];
  
  // Table configuration
  permissionColumns: string[] = ['select', 'name', 'description', 'action'];

  constructor(
    public dialogRef: MatDialogRef<AddPermissionDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: PermissionDialogData,
    private store: Store
  ) {}

  ngOnInit(): void {
    // Set up store observables
    this.loading$ = this.store.select(RoleSelectors.selectRolesLoading);
    this.error$ = this.store.select(RoleSelectors.selectRolesError);

    // Load all permissions only once when dialog opens
    this.store.dispatch(RoleActions.loadAllPermissions());

    // Subscribe to permissions once and store locally
    this.store.select(RoleSelectors.selectAllPermissions).pipe(
      takeUntil(this.destroy$)
    ).subscribe(permissions => {
      if (permissions && permissions.length > 0) {
        this.localPermissions = permissions;
        this.setupFilteredPermissions();
      }
    });

    // Set up search functionality
    this.searchControl.valueChanges.pipe(
      takeUntil(this.destroy$),
      startWith('')
    ).subscribe(() => {
      this.setupFilteredPermissions();
    });
  }

  private setupFilteredPermissions(): void {
    if (this.localPermissions.length === 0) {
      this.filteredPermissions = [];
      return;
    }

    // Filter out permissions that are already assigned to the role
    const currentPermissionIds = this.data.currentPermissions.map(p => p.id);
    const availablePermissions = this.localPermissions.filter(permission => 
      !currentPermissionIds.includes(permission.id)
    );

    // Apply search filter
    const searchTerm = this.searchControl.value?.toLowerCase() || '';
    this.filteredPermissions = searchTerm 
      ? availablePermissions.filter(permission =>
          permission.name?.toLowerCase().includes(searchTerm) ||
          permission.description?.toLowerCase().includes(searchTerm) ||
          permission.action?.toLowerCase().includes(searchTerm) ||
          permission.resource?.toLowerCase().includes(searchTerm)
        )
      : availablePermissions;
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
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

  onAddPermissions(): void {
    const selectedPermissionIds = Array.from(this.selectedPermissions);
    if (selectedPermissionIds.length > 0) {
      // Dispatch action to assign permissions to role
      this.store.dispatch(RoleActions.assignPermissionsToRole({
        roleId: this.data.roleId,
        permissionIds: selectedPermissionIds
      }));
      
      // Close dialog immediately after dispatching action
      this.dialogRef.close(selectedPermissionIds);
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }

  clearSearch(): void {
    this.searchControl.setValue('');
  }
}