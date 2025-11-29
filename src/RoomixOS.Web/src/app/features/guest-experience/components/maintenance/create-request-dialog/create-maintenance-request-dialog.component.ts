import { Component, ChangeDetectionStrategy, OnInit, OnDestroy, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Store } from '@ngrx/store';
import { Observable, Subject } from 'rxjs';
import { TranslateModule } from '@ngx-translate/core';
import { MaterialModule } from '../../../../../material.module';
import { MatDialogRef } from '@angular/material/dialog';

import { AppState } from '../../../../../store/app.state';
import * as GuestExperienceActions from '../../../store/guest-experience.actions';
import * as GuestExperienceSelectors from '../../../store/guest-experience.selectors';
import { MaintenanceRequestType, MaintenancePriority, MaintenanceUrgency, CreateMaintenanceRequestRequest } from '../../../../../api-client/models';
import { TokenService } from '../../../../../core/services/token.service';

@Component({
    selector: 'app-create-maintenance-request-dialog',
    standalone: true,
    imports: [
        CommonModule,
        MaterialModule,
        TranslateModule,
        ReactiveFormsModule
    ],
    templateUrl: './create-maintenance-request-dialog.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class CreateMaintenanceRequestDialogComponent implements OnInit, OnDestroy {
    private destroy$ = new Subject<void>();
    private fb = inject(FormBuilder);
    private store = inject(Store<AppState>);
    private dialogRef = inject(MatDialogRef<CreateMaintenanceRequestDialogComponent>);
    private tokenService = inject(TokenService);
    private cdr = inject(ChangeDetectorRef);

    // Component state
    loading$: Observable<boolean>;
    error$: Observable<string | null>;

    // Form
    requestForm: FormGroup;

    // Enums for template
    MaintenanceRequestType = MaintenanceRequestType;
    MaintenancePriority = MaintenancePriority;
    MaintenanceUrgency = MaintenanceUrgency;

    // Request type options - Must match backend enum order:
    // 1=EquipmentMalfunction, 2=PreventiveMaintenance, 3=SafetyIssue, 4=TemperatureControl, 5=LightingControl, 6=GeneralRepair
    requestTypes = [
        { value: MaintenanceRequestType.$1, label: 'Equipment Malfunction', icon: 'build' },
        { value: MaintenanceRequestType.$2, label: 'Preventive Maintenance', icon: 'settings' },
        { value: MaintenanceRequestType.$3, label: 'Safety Issue', icon: 'warning' },
        { value: MaintenanceRequestType.$4, label: 'Room Temperature Control', icon: 'ac_unit' },
        { value: MaintenanceRequestType.$5, label: 'Lighting Control', icon: 'lightbulb' },
        { value: MaintenanceRequestType.$6, label: 'General Repair', icon: 'handyman' }
    ];

    // Priority options
    priorityOptions = [
        { value: MaintenancePriority.$1, label: 'Low' },
        { value: MaintenancePriority.$2, label: 'Normal' },
        { value: MaintenancePriority.$3, label: 'High' },
        { value: MaintenancePriority.$4, label: 'Urgent' },
        { value: MaintenancePriority.$5, label: 'Critical' }
    ];

    // Urgency options
    urgencyOptions = [
        { value: MaintenanceUrgency.$1, label: 'Immediate' },
        { value: MaintenanceUrgency.$2, label: 'Within 4 Hours' },
        { value: MaintenanceUrgency.$3, label: 'Next Day' },
        { value: MaintenanceUrgency.$4, label: 'Scheduled' }
    ];

    constructor() {
        this.loading$ = this.store.select(GuestExperienceSelectors.selectMaintenanceLoading);
        this.error$ = this.store.select(GuestExperienceSelectors.selectMaintenanceError);

        // Initialize form
        this.requestForm = this.fb.group({
            requestType: [MaintenanceRequestType.$6, Validators.required], // Default to General Repair
            title: ['', [Validators.required, Validators.maxLength(200)]],
            description: ['', [Validators.required, Validators.maxLength(2000)]],
            priority: [MaintenancePriority.$2, Validators.required], // Default to Normal
            urgency: [MaintenanceUrgency.$3, Validators.required], // Default to Next Day
            notes: ['', [Validators.maxLength(1000)]],
            scheduledForUtc: [null],
            estimatedDurationMinutes: [null, [Validators.min(1), Validators.max(480)]]
        });
    }

    ngOnInit(): void {
        // Subscribe to success to close dialog
        this.store.select(GuestExperienceSelectors.selectMaintenanceLoading).subscribe(loading => {
            if (!loading) {
                // Check if we just completed a successful action
            }
        });
    }

    ngOnDestroy(): void {
        this.destroy$.next();
        this.destroy$.complete();
    }

    onSubmit(): void {
        if (this.requestForm.valid) {
            const formValue = this.requestForm.value;
            const roomId = this.tokenService.getRoomId() || '';

            const request: CreateMaintenanceRequestRequest = {
                roomId: roomId,
                requestType: formValue.requestType,
                title: formValue.title,
                description: formValue.description,
                priority: formValue.priority,
                urgency: formValue.urgency,
                notes: formValue.notes || null,
                scheduledForUtc: formValue.scheduledForUtc || null,
                estimatedDurationMinutes: formValue.estimatedDurationMinutes || null,
                locationDescription: null, // Not needed for guest requests (room-based)
                photoAssetIds: null // TODO: Add photo upload if needed
            };

            this.store.dispatch(GuestExperienceActions.createMaintenanceRequest({ request }));
            this.dialogRef.close(true);
        }
    }

    onCancel(): void {
        this.dialogRef.close(false);
    }

    getPriorityLabel(priority: MaintenancePriority): string {
        switch (priority) {
            case MaintenancePriority.$1: return 'Low';
            case MaintenancePriority.$2: return 'Normal';
            case MaintenancePriority.$3: return 'High';
            case MaintenancePriority.$4: return 'Urgent';
            case MaintenancePriority.$5: return 'Critical';
            default: return 'Unknown';
        }
    }

    getPriorityColor(priority: MaintenancePriority): string {
        switch (priority) {
            case MaintenancePriority.$1: return 'default';
            case MaintenancePriority.$2: return 'primary';
            case MaintenancePriority.$3: return 'warn';
            case MaintenancePriority.$4: return 'warn';
            case MaintenancePriority.$5: return 'warn';
            default: return 'default';
        }
    }

    getUrgencyLabel(urgency: MaintenanceUrgency): string {
        switch (urgency) {
            case MaintenanceUrgency.$1: return 'Immediate';
            case MaintenanceUrgency.$2: return 'Within 4 Hours';
            case MaintenanceUrgency.$3: return 'Next Day';
            case MaintenanceUrgency.$4: return 'Scheduled';
            default: return 'Unknown';
        }
    }

    getFormErrors(fieldName: string): string[] {
        const field = this.requestForm.get(fieldName);
        if (!field || !field.errors || !field.touched) return [];

        const errors = field.errors;
        return Object.keys(errors).map(key => {
            switch (key) {
                case 'required': return `GUEST.MAINTENANCE.VALIDATION.${fieldName.toUpperCase()}_REQUIRED`;
                case 'maxlength': return `GUEST.MAINTENANCE.VALIDATION.${fieldName.toUpperCase()}_TOO_LONG`;
                case 'min': return `GUEST.MAINTENANCE.VALIDATION.${fieldName.toUpperCase()}_MIN`;
                case 'max': return `GUEST.MAINTENANCE.VALIDATION.${fieldName.toUpperCase()}_MAX`;
                default: return `GUEST.MAINTENANCE.VALIDATION.${fieldName.toUpperCase()}_INVALID`;
            }
        });
    }
}

