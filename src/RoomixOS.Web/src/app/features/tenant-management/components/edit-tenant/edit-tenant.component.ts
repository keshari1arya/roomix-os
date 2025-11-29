import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnDestroy, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { Store } from '@ngrx/store';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';
import { distinctUntilChanged, filter, pairwise, take, takeUntil } from 'rxjs/operators';
import { firstValueFrom, Subject } from 'rxjs';
import { MaterialModule } from '../../../../material.module';
import { AppState } from '../../../../store/app.state';
import * as TenantActions from '../../store/tenant.actions';
import * as TenantSelectors from '../../store/tenant.selectors';
import { urlValidator, phonePatternValidator } from '../../../../shared/validators';
import { TenantResponse } from '../../../../api-client/models';

@Component({
    selector: 'app-edit-tenant',
    standalone: true,
    imports: [
        CommonModule,
        RouterModule,
        TranslateModule,
        MaterialModule,
        ReactiveFormsModule,
        TablerIconsModule
    ],
    templateUrl: './edit-tenant.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class EditTenantComponent implements OnInit, OnDestroy {
    tenantForm: FormGroup;
    tenant$ = this.store.select(TenantSelectors.selectTenant);
    isUpdating$ = this.store.select(TenantSelectors.selectIsUpdating);
    error$ = this.store.select(TenantSelectors.selectError);
    updateSuccess$ = this.store.select(TenantSelectors.selectUpdateSuccess);
    private formPopulated = false;
    private destroy$ = new Subject<void>();

    constructor(
        private fb: FormBuilder,
        private store: Store<AppState>,
        private router: Router,
        private cdr: ChangeDetectorRef
    ) {
        this.tenantForm = this.fb.group({
            name: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
            website: ['', [urlValidator()]],
            contactEmail: ['', [Validators.required, Validators.email]],
            contactPhone: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(20), phonePatternValidator()]],
            headquartersAddress: ['', [Validators.required, Validators.minLength(5), Validators.maxLength(200)]],
            headquartersCity: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
            headquartersState: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
            headquartersCountry: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
            headquartersPostalCode: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(20)]]
        });
    }

    ngOnInit(): void {
        // Load tenant data
        this.store.dispatch(TenantActions.loadMyTenant());

        // Subscribe to tenant data and populate form when available
        this.tenant$.pipe(
            filter(tenant => tenant !== null),
            take(1)
        ).subscribe(tenant => {
            if (tenant && !this.formPopulated) {
                this.populateForm(tenant);
            }
        });

        // Subscribe to update success and navigate back to details page
        // Only navigate when success transitions from false to true
        this.updateSuccess$.pipe(
            distinctUntilChanged(),
            pairwise(),
            filter(([prev, curr]) => prev === false && curr === true),
            takeUntil(this.destroy$)
        ).subscribe(() => {
            this.router.navigate(['/tenant-management/details']);
        });
    }

    ngOnDestroy(): void {
        this.destroy$.next();
        this.destroy$.complete();
    }

    private populateForm(tenant: TenantResponse): void {
        if (tenant) {
            this.tenantForm.patchValue({
                name: tenant.name || '',
                website: tenant.website || '',
                contactEmail: tenant.contactEmail || '',
                contactPhone: tenant.contactPhone || '',
                headquartersAddress: tenant.headquartersAddress || '',
                headquartersCity: tenant.headquartersCity || '',
                headquartersState: tenant.headquartersState || '',
                headquartersCountry: tenant.headquartersCountry || '',
                headquartersPostalCode: tenant.headquartersPostalCode || ''
            }, { emitEvent: false });
            this.formPopulated = true;
            this.cdr.markForCheck();
        }
    }

    get f() {
        return this.tenantForm.controls;
    }

    async onSubmit(): Promise<void> {
        if (this.tenantForm.valid) {
            try {
                const tenant = await firstValueFrom(this.tenant$.pipe(take(1)));
                if (tenant && tenant.id) {
                    const formValue = this.tenantForm.value;

                    this.store.dispatch(TenantActions.updateTenant({
                        tenantId: tenant.id,
                        name: formValue.name,
                        website: formValue.website || '',
                        contactEmail: formValue.contactEmail,
                        contactPhone: formValue.contactPhone,
                        headquartersAddress: formValue.headquartersAddress,
                        headquartersCity: formValue.headquartersCity,
                        headquartersState: formValue.headquartersState,
                        headquartersCountry: formValue.headquartersCountry,
                        headquartersPostalCode: formValue.headquartersPostalCode
                    }));
                }
            } catch (error) {
                console.error('Error getting tenant data:', error);
            }
        } else {
            Object.keys(this.tenantForm.controls).forEach(key => {
                const control = this.tenantForm.get(key);
                control?.markAsTouched();
            });
        }
    }

    onCancel(): void {
        this.router.navigate(['/tenant-management/details']);
    }
    // Helper methods for validation
    hasError(fieldName: string): boolean {
        const field = this.tenantForm.get(fieldName);
        return !!(field && field.touched && field.errors);
    }

    getErrorMessage(fieldName: string): string {
        const field = this.tenantForm.get(fieldName);
        if (field && field.touched) {
            if (field.hasError('required')) {
                return `TENANT.EDIT.VALIDATION.${fieldName.toUpperCase()}_REQUIRED`;
            }
            if (field.hasError('email')) {
                return 'TENANT.EDIT.VALIDATION.INVALID_EMAIL';
            }
            if (field.hasError('pattern')) {
                if (fieldName === 'code') {
                    return 'TENANT.EDIT.VALIDATION.CODE_PATTERN';
                }
                return 'TENANT.EDIT.VALIDATION.INVALID_FORMAT';
            }
            if (field.hasError('phonePattern')) {
                return 'TENANT.EDIT.VALIDATION.CONTACT_PHONE_PATTERN';
            }
        }
        return '';
    }
}
