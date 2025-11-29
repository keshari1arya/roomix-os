import { Component, inject, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogRef, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';
import { MaterialModule } from 'src/app/material.module';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, AbstractControl, ValidationErrors } from '@angular/forms';
import { Store } from '@ngrx/store';
import { AppState } from 'src/app/store/app.state';
import { selectCurrentHotelId } from 'src/app/store/app.selectors';
import { Observable, Subject, firstValueFrom, takeUntil } from 'rxjs';
import { filter, take } from 'rxjs/operators';
import { SpaTherapistsService, UsersService, RoleManagementService } from 'src/app/api-client/services';
import { CreateUserRequest, CreateTherapistRequest, Gender, RoleResponse } from 'src/app/api-client/models';
import { NotificationService } from 'src/app/core/services/notification.service';
import { CheckEmailForTherapistResponse } from 'src/app/api-client/models';
import * as SpaActions from '../../../store/spa.actions';

type DialogStep = 'email-input' | 'user-creation' | 'add-therapist';

@Component({
  selector: 'app-add-therapist-info-dialog',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogModule,
    MatButtonModule,
    MaterialModule,
    TablerIconsModule,
    TranslateModule,
    ReactiveFormsModule
  ],
  templateUrl: './add-therapist-info-dialog.component.html',
})
export class AddTherapistInfoDialogComponent implements OnInit, OnDestroy {
  private store = inject(Store<AppState>);
  private dialogRef = inject(MatDialogRef<AddTherapistInfoDialogComponent>);
  private fb = inject(FormBuilder);
  private spaTherapistsService = inject(SpaTherapistsService);
  private usersService = inject(UsersService);
  private roleManagementService = inject(RoleManagementService);
  private notifications = inject(NotificationService);
  private destroy$ = new Subject<void>();

  hotelId$: Observable<string | null> = this.store.select(selectCurrentHotelId);

  emailForm: FormGroup;
  userCreationForm: FormGroup;
  therapistForm: FormGroup;

  currentStep: DialogStep = 'email-input';
  checkingEmail = false;
  emailCheckError: string | null = null;
  existingUserId: string | null = null;
  availableRoles: any[] = [];
  spaTherapistRoleId: string | null = null;
  creating = false;

  constructor() {
    this.emailForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]]
    });

    this.userCreationForm = this.fb.group({
      firstName: ['', [Validators.required, Validators.maxLength(50)]],
      lastName: ['', [Validators.required, Validators.maxLength(50)]],
      email: ['', [Validators.required, Validators.email, Validators.maxLength(100)]],
      password: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', [Validators.required]],
      phoneNumber: ['', [Validators.maxLength(20)]],
      gender: [null, Validators.required], // Required for Spa Therapist role
      hotelId: [null]
    }, {
      validators: this.passwordMatchValidator
    });

    this.therapistForm = this.fb.group({
      bio: ['', [Validators.maxLength(500)]],
      specializations: [[]],
      isActive: [true],
      isRemote: [false]
    });
  }

  async ngOnInit(): Promise<void> {
    // Load roles to get Spa Therapist role ID
    this.roleManagementService.apiRolesAllGet().subscribe({
      next: (roles) => {
        this.availableRoles = roles || [];
        const spaTherapistRole = this.availableRoles.find(r =>
          (r.name || '').toLowerCase() === 'spa therapist'
        );
        if (spaTherapistRole?.id) {
          this.spaTherapistRoleId = spaTherapistRole.id;
          this.userCreationForm.patchValue({ roleId: spaTherapistRole.id });
        }
      },
      error: (err) => {
        console.error('Failed to load roles:', err);
      }
    });

    // Get hotelId and set it in user creation form
    const hotelId = await firstValueFrom(this.hotelId$.pipe(
      filter(id => !!id),
      take(1)
    ));
    if (hotelId) {
      this.userCreationForm.patchValue({ hotelId });
    }
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  async checkEmail(): Promise<void> {
    if (this.emailForm.invalid) {
      return;
    }

    const email = this.emailForm.value.email;
    const hotelId = await firstValueFrom(this.hotelId$.pipe(
      filter(id => !!id),
      take(1)
    ));

    if (!hotelId) {
      this.notifications.error('Hotel ID is required');
      return;
    }

    this.checkingEmail = true;
    this.emailCheckError = null;

    try {
      const result: CheckEmailForTherapistResponse = await firstValueFrom(
        this.spaTherapistsService.apiHotelsHotelIdSpaAdminTherapistsCheckEmailGet({
          hotelId,
          email
        })
      );

      if (result.userExists && result.hasTherapistRecord) {
        // User already has therapist record - show error
        this.emailCheckError = 'This user already has a therapist record';
        this.currentStep = 'email-input';
      } else if (result.userExists && !result.hasTherapistRecord) {
        // User exists but no therapist record - show add therapist form
        this.existingUserId = result.userId || null;
        this.currentStep = 'add-therapist';
        this.emailCheckError = null;
      } else {
        // User doesn't exist - show user creation form
        this.userCreationForm.patchValue({ email });
        this.currentStep = 'user-creation';
        this.emailCheckError = null;
      }
    } catch (error: any) {
      this.emailCheckError = error?.error?.message || 'Failed to check email';
      this.currentStep = 'email-input';
    } finally {
      this.checkingEmail = false;
    }
  }

  async createUserAndTherapist(): Promise<void> {
    if (this.userCreationForm.invalid || this.therapistForm.invalid) {
      return;
    }

    const hotelId = await firstValueFrom(this.hotelId$.pipe(
      filter(id => !!id),
      take(1)
    ));

    if (!hotelId || !this.spaTherapistRoleId) {
      this.notifications.error('Hotel ID and Spa Therapist role are required');
      return;
    }

    this.creating = true;

    try {
      // Step 1: Create user
      const userData = this.userCreationForm.value;
      const createUserRequest: CreateUserRequest = {
        firstName: userData.firstName,
        lastName: userData.lastName,
        email: userData.email,
        password: userData.password,
        confirmPassword: userData.confirmPassword,
        phoneNumber: userData.phoneNumber || undefined,
        hotelId: hotelId,
        roleId: this.spaTherapistRoleId,
        gender: userData.gender || undefined,
        roleAssignmentReason: undefined
      };

      const createdUser = await firstValueFrom(
        this.usersService.apiUsersPost({ body: createUserRequest })
      );

      // Step 2: Create therapist record
      const therapistData = this.therapistForm.value;
      const createTherapistRequest: CreateTherapistRequest = {
        hotelId: hotelId,
        firstName: userData.firstName,
        lastName: userData.lastName,
        email: userData.email,
        bio: therapistData.bio || undefined,
        specializations: therapistData.specializations || [],
        gender: userData.gender || undefined,
        isActive: therapistData.isActive !== undefined ? therapistData.isActive : true,
        isRemote: therapistData.isRemote !== undefined ? therapistData.isRemote : false
      };

      await firstValueFrom(
        this.spaTherapistsService.apiHotelsHotelIdSpaAdminTherapistsPost({
          hotelId,
          body: createTherapistRequest
        })
      );

      this.notifications.success('User and therapist created successfully');
      this.store.dispatch(SpaActions.loadTherapists({ hotelId }));
      this.dialogRef.close({ success: true });
    } catch (error: any) {
      const errorMessage = error?.error?.message || 'Failed to create user and therapist';
      this.notifications.error(errorMessage);
    } finally {
      this.creating = false;
    }
  }

  async addExistingUserAsTherapist(): Promise<void> {
    if (this.therapistForm.invalid) {
      return;
    }

    const hotelId = await firstValueFrom(this.hotelId$.pipe(
      filter(id => !!id),
      take(1)
    ));

    if (!hotelId || !this.existingUserId) {
      this.notifications.error('Hotel ID and User ID are required');
      return;
    }

    const email = this.emailForm.value.email;
    this.creating = true;

    try {
      // Get user details first (we need name and gender for therapist creation)
      // For now, we'll use the email and let the backend fetch user details
      // We need to pass firstName, lastName, email, and gender
      // Since we don't have these, we'll need to fetch user details or modify the API
      // For simplicity, let's fetch the user first
      const userResponse = await firstValueFrom(
        this.usersService.apiUsersIdGet({ id: this.existingUserId })
      );

      const therapistData = this.therapistForm.value;
      const createTherapistRequest: CreateTherapistRequest = {
        hotelId: hotelId,
        firstName: userResponse.firstName || '',
        lastName: userResponse.lastName || '',
        email: email,
        bio: therapistData.bio || undefined,
        specializations: therapistData.specializations || [],
        gender: (userResponse.gender as Gender) || undefined,
        isActive: therapistData.isActive !== undefined ? therapistData.isActive : true,
        isRemote: therapistData.isRemote !== undefined ? therapistData.isRemote : false
      };

      await firstValueFrom(
        this.spaTherapistsService.apiHotelsHotelIdSpaAdminTherapistsPost({
          hotelId,
          body: createTherapistRequest
        })
      );

      this.notifications.success('Therapist added successfully');
      this.store.dispatch(SpaActions.loadTherapists({ hotelId }));
      this.dialogRef.close({ success: true });
    } catch (error: any) {
      const errorMessage = error?.error?.message || 'Failed to add therapist';
      this.notifications.error(errorMessage);
    } finally {
      this.creating = false;
    }
  }

  goBackToEmail(): void {
    this.currentStep = 'email-input';
    this.emailCheckError = null;
    this.existingUserId = null;
    this.userCreationForm.reset();
    this.therapistForm.reset();
  }

  close(): void {
    this.dialogRef.close();
  }

  private passwordMatchValidator(control: AbstractControl): ValidationErrors | null {
    const password = control.get('password');
    const confirmPassword = control.get('confirmPassword');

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
}
