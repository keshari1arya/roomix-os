import { Component, OnInit, OnDestroy, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatDialogRef, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Store } from '@ngrx/store';
import { Observable, Subject } from 'rxjs';
import { takeUntil, filter } from 'rxjs/operators';

import { CreateRoleRequest } from 'src/app/api-client/models/create-role-request';
import { PermissionSummaryResponse } from 'src/app/api-client/models';
import * as RoleActions from '../../store/role.actions';
import * as RoleSelectors from '../../store/role.selectors';
import { IconModule } from 'src/app/icon/icon.module';
import { MaterialModule } from 'src/app/material.module';
import { codePatternValidator } from 'src/app/shared/validators';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-create-role-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatCheckboxModule,
    MatProgressSpinnerModule,
    MatChipsModule,
    MatIconModule,
    MatTooltipModule,
    IconModule,
    MaterialModule,
    TranslateModule
  ],
  templateUrl: './create-role-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CreateRoleDialogComponent implements OnInit, OnDestroy {
  roleForm: FormGroup;
  createLoading$: Observable<boolean>;
  loading$: Observable<boolean>;
  permissions$: Observable<PermissionSummaryResponse[]>;

  selectedPermissions: PermissionSummaryResponse[] = [];
  permissionsGroupedByResource: { [key: string]: PermissionSummaryResponse[] } = {};

  private destroy$ = new Subject<void>();

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<CreateRoleDialogComponent>,
    private store: Store
  ) {
    this.roleForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100), codePatternValidator(true)]], // Allow hyphen for role names
      description: ['', [Validators.maxLength(500)]],
      isActive: [true],
      hotelId: [null],
      permissionIds: [[]]
    });

    this.createLoading$ = this.store.select(RoleSelectors.selectRolesCreating);
    this.loading$ = this.store.select(RoleSelectors.selectRolesLoading);
    this.permissions$ = this.store.select(RoleSelectors.selectPermissions);
  }

  ngOnInit(): void {
    // Load permissions
    this.store.dispatch(RoleActions.loadPermissions());

    // Subscribe to permissions to group them by resource
    this.permissions$
      .pipe(takeUntil(this.destroy$))
      .subscribe(permissions => {
        this.permissionsGroupedByResource = this.groupPermissionsByResource(permissions);
      });

    // Subscribe to create success to close dialog
    let hasAttemptedCreate = false;

    this.store.select(RoleSelectors.selectRolesCreating)
      .pipe(takeUntil(this.destroy$))
      .subscribe(creating => {
        if (creating) {
          hasAttemptedCreate = true;
        } else if (hasAttemptedCreate) {
          // Creating finished, check if it was successful
          this.store.select(RoleSelectors.selectRolesCreateError)
            .pipe(takeUntil(this.destroy$))
            .subscribe(error => {
              if (!error) {
                // No error means success, close dialog
                this.dialogRef.close(true);
              }
            });
        }
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onSubmit(): void {
    if (this.roleForm.valid) {
      const request: CreateRoleRequest = {
        name: this.roleForm.value.name,
        description: this.roleForm.value.description || null,
        isActive: this.roleForm.value.isActive,
        hotelId: this.roleForm.value.hotelId || null,
        permissionIds: this.selectedPermissions.map(p => p.id)
      };

      this.store.dispatch(RoleActions.createRole({ request }));
    } else {
      // Mark all fields as touched to show validation errors
      Object.keys(this.roleForm.controls).forEach(key => {
        this.roleForm.get(key)?.markAsTouched();
      });
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }

  getFieldError(fieldName: string): string {
    const field = this.roleForm.get(fieldName);
    if (field?.errors && field.touched) {
      if (field.errors['required']) {
        return `ROLES.VALIDATION.${fieldName.toUpperCase()}_REQUIRED`;
      }
      if (field.errors['minlength']) {
        return `ROLES.VALIDATION.${fieldName.toUpperCase()}_MIN_LENGTH`;
      }
      if (field.errors['maxlength']) {
        return `ROLES.VALIDATION.${fieldName.toUpperCase()}_MAX_LENGTH`;
      }
      if (field.errors['codePattern']) {
        return 'ROLES.VALIDATION.CODE_PATTERN';
      }
    }
    return '';
  }

  getResourceKeys(): string[] {
    return Object.keys(this.permissionsGroupedByResource);
  }

  groupPermissionsByResource(permissions: PermissionSummaryResponse[]): { [key: string]: PermissionSummaryResponse[] } {
    return permissions.reduce((groups, permission) => {
      const resource = permission.resource || 'Other';
      if (!groups[resource]) {
        groups[resource] = [];
      }
      groups[resource].push(permission);
      return groups;
    }, {} as { [key: string]: PermissionSummaryResponse[] });
  }

  isPermissionSelected(permission: PermissionSummaryResponse): boolean {
    return this.selectedPermissions.some(p => p.id === permission.id);
  }

  togglePermission(permission: PermissionSummaryResponse): void {
    if (this.isPermissionSelected(permission)) {
      this.removePermission(permission);
    } else {
      this.addPermission(permission);
    }
  }

  addPermission(permission: PermissionSummaryResponse): void {
    if (!this.isPermissionSelected(permission)) {
      this.selectedPermissions.push(permission);
    }
  }

  removePermission(permission: PermissionSummaryResponse): void {
    this.selectedPermissions = this.selectedPermissions.filter(p => p.id !== permission.id);
  }

  selectAllPermissionsInResource(resource: string): void {
    const permissions = this.permissionsGroupedByResource[resource] || [];
    permissions.forEach(permission => {
      if (!this.isPermissionSelected(permission)) {
        this.addPermission(permission);
      }
    });
  }

  deselectAllPermissionsInResource(resource: string): void {
    const permissions = this.permissionsGroupedByResource[resource] || [];
    permissions.forEach(permission => {
      this.removePermission(permission);
    });
  }

  areAllPermissionsSelectedInResource(resource: string): boolean {
    const permissions = this.permissionsGroupedByResource[resource] || [];
    return permissions.length > 0 && permissions.every(p => this.isPermissionSelected(p));
  }
}