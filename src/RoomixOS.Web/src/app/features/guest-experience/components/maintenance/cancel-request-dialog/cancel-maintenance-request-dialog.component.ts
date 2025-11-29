import { Component, ChangeDetectionStrategy, OnInit, OnDestroy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Store } from '@ngrx/store';
import { Observable, Subject, BehaviorSubject, combineLatest } from 'rxjs';
import { map, takeUntil } from 'rxjs/operators';
import { TranslateModule } from '@ngx-translate/core';
import { MaterialModule } from '../../../../../material.module';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { Actions, ofType } from '@ngrx/effects';

import { AppState } from '../../../../../store/app.state';
import * as GuestExperienceActions from '../../../store/guest-experience.actions';
import * as GuestExperienceSelectors from '../../../store/guest-experience.selectors';
import { MaintenanceRequestResponse, MaintenanceRequestType } from '../../../../../api-client/models';

export interface CancelMaintenanceRequestDialogData {
    request: MaintenanceRequestResponse;
}

@Component({
    selector: 'app-cancel-maintenance-request-dialog',
    standalone: true,
    imports: [
        CommonModule,
        MaterialModule,
        TranslateModule,
        ReactiveFormsModule
    ],
    templateUrl: './cancel-maintenance-request-dialog.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class CancelMaintenanceRequestDialogComponent implements OnInit, OnDestroy {
    private destroy$ = new Subject<void>();
    private fb = inject(FormBuilder);
    private store = inject(Store<AppState>);
    private dialogRef = inject(MatDialogRef<CancelMaintenanceRequestDialogComponent>);
    private actions$ = inject(Actions);
    private canceling$ = new BehaviorSubject<boolean>(false);

    // Component state
    data = inject<CancelMaintenanceRequestDialogData>(MAT_DIALOG_DATA);
    loading$: Observable<boolean>;
    isCanceling$: Observable<boolean>;
    error$: Observable<string | null>;

    // Form
    cancelForm: FormGroup;

    constructor() {
        this.loading$ = this.store.select(GuestExperienceSelectors.selectMaintenanceLoading);
        this.error$ = this.store.select(GuestExperienceSelectors.selectMaintenanceError);
        
        // Create observable that combines loading state with local canceling flag
        this.isCanceling$ = combineLatest([
            this.loading$,
            this.canceling$
        ]).pipe(
            map(([loading, canceling]) => loading || canceling)
        );

        this.cancelForm = this.fb.group({
            reason: ['', [Validators.required, Validators.maxLength(500)]]
        });
    }

    ngOnInit(): void {
        // Listen for cancel success to close dialog
        this.actions$.pipe(
            ofType(GuestExperienceActions.cancelMaintenanceRequestSuccess),
            takeUntil(this.destroy$)
        ).subscribe(() => {
            this.canceling$.next(false);
            this.dialogRef.close(true);
        });

        // Listen for cancel failure to show error
        this.actions$.pipe(
            ofType(GuestExperienceActions.cancelMaintenanceRequestFailure),
            takeUntil(this.destroy$)
        ).subscribe(() => {
            this.canceling$.next(false);
        });
    }

    ngOnDestroy(): void {
        this.destroy$.next();
        this.destroy$.complete();
        this.canceling$.complete();
    }

    onSubmit(): void {
        if (this.cancelForm.valid && this.data?.request) {
            const formValue = this.cancelForm.value;
            const requestId = String(this.data.request.id);

            this.canceling$.next(true);
            this.store.dispatch(GuestExperienceActions.cancelMaintenanceRequest({
                requestId,
                reason: formValue.reason
            }));
            // Dialog will close when cancelMaintenanceRequestSuccess action is dispatched
        }
    }

    onCancel(): void {
        this.dialogRef.close(false);
    }

    isFormValid(): boolean {
        return this.cancelForm.valid;
    }

    getFormErrors(fieldName: string): string[] {
        const field = this.cancelForm.get(fieldName);
        if (!field || !field.errors || !field.touched) return [];

        return Object.keys(field.errors).map(key => {
            switch (key) {
                case 'required': return `GUEST.MAINTENANCE.VALIDATION.CANCEL_REASON_REQUIRED`;
                case 'maxlength': return `GUEST.MAINTENANCE.VALIDATION.CANCEL_REASON_TOO_LONG`;
                default: return `${fieldName} is invalid`;
            }
        });
    }

    getRequestTypeLabel(type: MaintenanceRequestType | undefined): string {
        if (!type) return 'Unknown';
        switch (type) {
            case MaintenanceRequestType.$1: return 'Equipment Malfunction';
            case MaintenanceRequestType.$2: return 'Preventive Maintenance';
            case MaintenanceRequestType.$3: return 'Safety Issue';
            case MaintenanceRequestType.$4: return 'Room Temperature Control';
            case MaintenanceRequestType.$5: return 'Lighting Control';
            case MaintenanceRequestType.$6: return 'General Repair';
            default: return 'Unknown';
        }
    }

    getRequestTypeIcon(type: MaintenanceRequestType | undefined): string {
        if (!type) return 'help';
        switch (type) {
            case MaintenanceRequestType.$1: return 'build';
            case MaintenanceRequestType.$2: return 'settings';
            case MaintenanceRequestType.$3: return 'warning';
            case MaintenanceRequestType.$4: return 'ac_unit';
            case MaintenanceRequestType.$5: return 'lightbulb';
            case MaintenanceRequestType.$6: return 'handyman';
            default: return 'help';
        }
    }
}

