import { Component, ChangeDetectionStrategy, OnInit, OnDestroy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Store } from '@ngrx/store';
import { Observable, Subject, BehaviorSubject, combineLatest } from 'rxjs';
import { map, filter, takeUntil } from 'rxjs/operators';
import { TranslateModule } from '@ngx-translate/core';
import { MaterialModule } from '../../../../../material.module';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { Actions, ofType } from '@ngrx/effects';

import { AppState } from '../../../../../store/app.state';
import * as GuestExperienceActions from '../../../store/guest-experience.actions';
import * as GuestExperienceSelectors from '../../../store/guest-experience.selectors';
import { HousekeepingRequestResponse } from '../../../../../api-client/models';

export interface CancelRequestDialogData {
    request: HousekeepingRequestResponse;
}

@Component({
    selector: 'app-cancel-request-dialog',
    standalone: true,
    imports: [
        CommonModule,
        MaterialModule,
        TranslateModule,
        ReactiveFormsModule
    ],
    templateUrl: './cancel-request-dialog.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class CancelRequestDialogComponent implements OnInit, OnDestroy {
    private destroy$ = new Subject<void>();
    private fb = inject(FormBuilder);
    private store = inject(Store<AppState>);
    private dialogRef = inject(MatDialogRef<CancelRequestDialogComponent>);
    private actions$ = inject(Actions);
    private canceling$ = new BehaviorSubject<boolean>(false);

    // Component state
    data = inject<CancelRequestDialogData>(MAT_DIALOG_DATA);
    loading$: Observable<boolean>;
    isCanceling$: Observable<boolean>;
    error$: Observable<string | null>;

    // Form
    cancelForm: FormGroup;

    constructor() {
        this.loading$ = this.store.select(GuestExperienceSelectors.selectHousekeepingLoading);
        this.error$ = this.store.select(GuestExperienceSelectors.selectHousekeepingError);
        
        // Create observable that combines loading state with local canceling flag
        this.isCanceling$ = combineLatest([
            this.loading$,
            this.canceling$
        ]).pipe(
            map(([loading, canceling]) => loading || canceling)
        );

        this.cancelForm = this.fb.group({
            reason: ['', [Validators.maxLength(500)]]
        });
    }

    ngOnInit(): void {
        // Listen for cancel success to close dialog
        this.actions$.pipe(
            ofType(GuestExperienceActions.cancelHousekeepingRequestSuccess),
            takeUntil(this.destroy$)
        ).subscribe(() => {
            this.canceling$.next(false);
            this.dialogRef.close(true);
        });

        // Listen for cancel failure to show error
        this.actions$.pipe(
            ofType(GuestExperienceActions.cancelHousekeepingRequestFailure),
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
            this.store.dispatch(GuestExperienceActions.cancelHousekeepingRequest({
                requestId,
                reason: formValue.reason
            }));
            // Dialog will close when cancelHousekeepingRequestSuccess action is dispatched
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
        if (!field || !field.errors) return [];

        return Object.keys(field.errors).map(key => {
            switch (key) {
                case 'maxlength': return `${fieldName} is too long`;
                default: return `${fieldName} is invalid`;
            }
        });
    }
}
