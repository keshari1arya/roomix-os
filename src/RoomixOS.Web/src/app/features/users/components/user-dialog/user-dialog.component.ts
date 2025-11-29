import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { take } from 'rxjs/operators';
import { MaterialModule } from '../../../../material.module';
import { TablerIconsModule } from 'angular-tabler-icons';
import { TranslateModule } from '@ngx-translate/core';
import { UserResponse, RoleResponse, CreateUserRequest, UpdateUserRequest, Gender } from '../../../../api-client/models';
import * as UsersActions from '../../store/users.actions';
import * as UsersSelectors from '../../store/users.selectors';
import { passwordStrengthValidator, businessEmailValidator, namePatternValidator, phonePatternValidator } from '../../../../shared/validators';

// Department options
const DEPARTMENT_OPTIONS = [
  { value: 'Front Desk', label: 'Front Desk' },
  { value: 'Housekeeping', label: 'Housekeeping' },
  { value: 'Restaurant', label: 'Restaurant' },
  { value: 'Maintenance', label: 'Maintenance' },
  { value: 'Management', label: 'Management' },
  { value: 'Security', label: 'Security' },
  { value: 'Spa', label: 'Spa' },
  { value: 'Transport', label: 'Transport' },
  { value: 'Laundry', label: 'Laundry' }
];

export interface UserDialogData {
  action: string;
  user?: UserResponse;
}

@Component({
  selector: 'app-user-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MaterialModule,
    MatDialogModule,
    TablerIconsModule,
    TranslateModule
  ],
  templateUrl: './user-dialog.component.html',
})
export class UserDialogComponent implements OnInit {
  userForm: FormGroup;
  action: string;
  localData: any;

  // NgRx selectors
  roles$: Observable<RoleResponse[]>;
  isLoadingRoles$: Observable<boolean>;

  // Simplified role and department management
  availableRoles: RoleResponse[] = [];
  availableDepartments: Array<{ value: string, label: string }> = [];
  filteredRoles: RoleResponse[] = [];

  // Modern Angular dependency injection
  public readonly data = inject<UserDialogData>(MAT_DIALOG_DATA);
  private readonly fb = inject(FormBuilder);
  private readonly store = inject(Store);
  public readonly dialogRef = inject(MatDialogRef<UserDialogComponent>);

  constructor() {
    // Initialize local data (Kitchen Sink pattern)
    this.localData = this.data?.user ? { ...this.data.user } : {};
    this.action = this.data?.action || 'Add';

    // Load roles for dropdown
    this.store.dispatch(UsersActions.loadRoles());
    this.roles$ = this.store.select(UsersSelectors.selectAllRoles);
    this.isLoadingRoles$ = this.store.select(UsersSelectors.selectRolesLoading);

    // Initialize roles and departments when roles are loaded
    this.roles$.subscribe(roles => {
      this.availableRoles = roles || [];
      this.updateAvailableDepartments();
      this.updateFilteredRoles();
    });

    // Create form
    this.userForm = this.createForm();

    // Populate form if editing
    if (this.action === 'Update' && this.localData.id) {
      this.populateForm();
    }

  }

  private createForm(): FormGroup {
    const isEdit = this.action === 'Update';

    // Build email validators - add business email validator only for Create action
    const emailValidators = [Validators.required, Validators.email, Validators.maxLength(255)];
    if (!isEdit) {
      emailValidators.push(businessEmailValidator());
    }

    return this.fb.group({
      firstName: [this.localData.firstName || '', [Validators.required, Validators.maxLength(50), namePatternValidator()]],
      lastName: [this.localData.lastName || '', [Validators.required, Validators.maxLength(50), namePatternValidator()]],
      email: [this.localData.email || '', emailValidators],
      phoneNumber: [this.localData.phoneNumber || '', [Validators.maxLength(20), phonePatternValidator()]],
      department: [this.localData.department || '', [Validators.maxLength(100)]],
      gender: [this.localData.gender ?? null],

      // Password fields only for Add action
      password: [
        '',
        isEdit ? [] : [Validators.required, Validators.minLength(8), Validators.maxLength(100), passwordStrengthValidator()]
      ],
      confirmPassword: [
        '',
        isEdit ? [] : [Validators.required]
      ],
      roleId: [this.extractRoleId(), [Validators.required]],

      // Status checkbox only for Update action
      isActive: [this.localData.isActive !== undefined ? this.localData.isActive : true]
    }, {
      validators: isEdit ? null : this.passwordMatchValidator
    });
  }

  private populateForm(): void {
    if (this.localData) {
      this.userForm.patchValue({
        firstName: this.localData.firstName,
        lastName: this.localData.lastName,
        email: this.localData.email,
        phoneNumber: this.localData.phoneNumber,
        department: this.localData.department,
        gender: (this.localData as any).gender ?? null,
        roleId: this.extractRoleId(),
        isActive: this.localData.isActive !== undefined ? this.localData.isActive : true
      });
    }
  }

  private extractRoleId(): string {
    return this.localData.roles?.[0]?.id || '';
  }

  private passwordMatchValidator(form: FormGroup) {
    const password = form.get('password');
    const confirmPassword = form.get('confirmPassword');

    if (password && confirmPassword && password.value !== confirmPassword.value) {
      confirmPassword.setErrors({ passwordMismatch: true });
      return { passwordMismatch: true };
    }

    if (confirmPassword?.errors?.['passwordMismatch']) {
      delete confirmPassword.errors['passwordMismatch'];
      if (Object.keys(confirmPassword.errors).length === 0) {
        confirmPassword.setErrors(null);
      }
    }

    return null;
  }

  onDepartmentChange(): void {
    this.updateFilteredRoles();
  }

  onRoleChange(): void {
    // Role change handled by form control
  }

  private updateAvailableDepartments(): void {
    const departments = new Set<string>();
    this.availableRoles.forEach(role => {
      if (role.departmentName) {
        departments.add(role.departmentName);
      }
    });

    this.availableDepartments = Array.from(departments).map(dept => ({
      value: dept,
      label: dept
    }));
  }

  private updateFilteredRoles(): void {
    const selectedDepartment = this.userForm.get('department')?.value;

    if (selectedDepartment) {
      this.filteredRoles = this.availableRoles.filter(role =>
        role.departmentName === selectedDepartment
      );
    } else {
      this.filteredRoles = this.availableRoles;
    }
  }

  ngOnInit(): void {
    // Enforce gender required if Spa Therapist role is selected
    this.userForm.get('roleId')?.valueChanges.subscribe((roleId: string) => {
      const selectedRole = this.availableRoles.find(r => r.id === roleId);
      const genderCtrl = this.userForm.get('gender');
      if (!genderCtrl) return;
      if (selectedRole && (selectedRole.name || '').toLowerCase() === 'spa therapist') {
        genderCtrl.setValidators([Validators.required]);
      } else {
        genderCtrl.clearValidators();
      }
      genderCtrl.updateValueAndValidity({ emitEvent: false });
    });
  }

  getRoleTooltipText(role: RoleResponse): string {
    if (!role.name) return '';

    let tooltip = `${role.name}\n`;

    // Add department information
    if (role.departmentName) {
      tooltip += `Department: ${role.departmentName}\n`;
    }

    // Add hierarchy information
    if (role.hierarchyLevel !== undefined) {
      tooltip += `Level: ${role.hierarchyLevel}\n`;
    }

    // Add role type information
    if (role.isManagerRole) {
      tooltip += `Type: Manager Role\n`;
    }

    // Add role description if available
    if (role.description && role.description.trim() !== '') {
      tooltip += `\nDetails: ${role.description}`;
    }

    return tooltip;
  }

  doAction(): void {
    if (this.userForm.valid) {
      const formValue = this.userForm.value;

      if (this.action === 'Add') {
        const createRequest: CreateUserRequest = {
          firstName: formValue.firstName,
          lastName: formValue.lastName,
          email: formValue.email,
          phoneNumber: formValue.phoneNumber || null,
          department: formValue.department,
          password: formValue.password,
          confirmPassword: formValue.confirmPassword,
          roleId: formValue.roleId,
          gender: formValue.gender as Gender | undefined,
          hotelId: null // Will be set by backend based on current user context
        };

        this.dialogRef.close({
          event: this.action,
          data: createRequest
        });
      } else if (this.action === 'Update') {
        const updateRequest: UpdateUserRequest = {
          firstName: formValue.firstName,
          lastName: formValue.lastName,
          phoneNumber: formValue.phoneNumber || null,
          department: formValue.department,
          hotelId: null,
          isActive: formValue.isActive,
          newRoleId: formValue.roleId // Include the new role ID for role updates
        };

        this.dialogRef.close({
          event: this.action,
          data: updateRequest,
          userId: this.localData.id
        });
      }
    } else {
      this.markFormGroupTouched();
    }
  }
  closeDialog(): void {
    this.dialogRef.close({ event: 'Cancel' });
  }
  // Validation helper methods
  isFieldInvalid(fieldName: string): boolean {
    const field = this.userForm.get(fieldName);
    return !!(field && field.invalid && field.touched);
  }
  getFieldError(fieldName: string): string {
    const field = this.userForm.get(fieldName);
    if (!field || !field.errors || !field.touched) {
      return '';
    }
    const errors = field.errors;
    if (errors['required']) {
      return this.getFieldLabel(fieldName) + ' ' + 'USER_DIALOG.VALIDATION.FIELD_REQUIRED';
    }
    if (errors['email']) {
      return 'USER_DIALOG.VALIDATION.EMAIL_INVALID';
    }
    if (errors['minLength']) {
      return this.getFieldLabel(fieldName) + ' ' + 'USER_DIALOG.VALIDATION.MIN_LENGTH';
    }
    if (errors['maxLength']) {
      return this.getFieldLabel(fieldName) + ' ' + 'USER_DIALOG.VALIDATION.MAX_LENGTH';
    }
    if (errors['passwordMismatch']) {
      return 'USER_DIALOG.VALIDATION.PASSWORD_MISMATCH';
    }
    if (errors['passwordStrength']) {
      const strengthError = errors['passwordStrength'];
      if (strengthError.minLength) return 'USER_DIALOG.VALIDATION.PASSWORD_MIN_LENGTH';
      if (strengthError.maxLength) return 'USER_DIALOG.VALIDATION.PASSWORD_MAX_LENGTH';
      if (strengthError.uppercase) return 'USER_DIALOG.VALIDATION.PASSWORD_UPPERCASE';
      if (strengthError.lowercase) return 'USER_DIALOG.VALIDATION.PASSWORD_LOWERCASE';
      if (strengthError.digit) return 'USER_DIALOG.VALIDATION.PASSWORD_DIGIT';
      if (strengthError.specialChar) return 'USER_DIALOG.VALIDATION.PASSWORD_SPECIAL_CHAR';
      return 'USER_DIALOG.VALIDATION.PASSWORD_STRENGTH';
    }
    if (errors['businessEmail']) {
      return 'USER_DIALOG.VALIDATION.BUSINESS_EMAIL_REQUIRED';
    }
    if (errors['namePattern']) {
      return 'USER_DIALOG.VALIDATION.NAME_PATTERN';
    }
    if (errors['phonePattern']) {
      return 'USER_DIALOG.VALIDATION.PHONE_PATTERN';
    }
    return 'USER_DIALOG.VALIDATION.FIELD_INVALID';
  }
  private getFieldLabel(fieldName: string): string {
    const labels: { [key: string]: string } = {
      firstName: 'USER_DIALOG.FIELDS.FIRST_NAME',
      lastName: 'USER_DIALOG.FIELDS.LAST_NAME',
      email: 'USER_DIALOG.FIELDS.EMAIL',
      phoneNumber: 'USER_DIALOG.FIELDS.PHONE_NUMBER',
      department: 'USER_DIALOG.FIELDS.DEPARTMENT',
      password: 'USER_DIALOG.FIELDS.PASSWORD',
      confirmPassword: 'USER_DIALOG.FIELDS.CONFIRM_PASSWORD',
      roleId: 'USER_DIALOG.FIELDS.ROLES',
      isActive: 'COMMON.STATUS'
    };
    return labels[fieldName] || fieldName;
  }

  private markFormGroupTouched(): void {
    Object.keys(this.userForm.controls).forEach(key => {
      this.userForm.get(key)?.markAsTouched();
    });
  }
}