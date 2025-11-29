import { Component, ChangeDetectionStrategy, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormArray, Validators, ReactiveFormsModule } from '@angular/forms';
import { MaterialModule } from '../../../../../material.module';
import { MatDialogRef } from '@angular/material/dialog';
import { MatNativeDateModule } from '@angular/material/core';
import { LaundryService } from '../../../../../api-client/services';
import { CreateLaundryRequestRequest, LaundryItemRequest, LaundryServiceType, LaundryExpressOption, LaundryItemType } from '../../../../../api-client/models';
import { TokenService } from '../../../../../core/services/token.service';
import { NotificationService } from '../../../../../core/services/notification.service';

@Component({
    selector: 'app-create-laundry-request-dialog',
    standalone: true,
    imports: [
        CommonModule,
        MaterialModule,
        ReactiveFormsModule,
        MatNativeDateModule
    ],
    templateUrl: './create-laundry-request-dialog.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class CreateLaundryRequestDialogComponent implements OnInit {
    requestForm: FormGroup;
    loading = false;

    // Enums
    LaundryServiceType = LaundryServiceType;
    LaundryExpressOption = LaundryExpressOption;
    LaundryItemType = LaundryItemType;

    serviceTypes = [
        { value: LaundryServiceType.$1, label: 'Wash Only' },
        { value: LaundryServiceType.$2, label: 'Wash & Dry' },
        { value: LaundryServiceType.$3, label: 'Wash & Iron' },
        { value: LaundryServiceType.$4, label: 'Dry Clean' }
    ];

    expressOptions = [
        { value: LaundryExpressOption.$1, label: 'Standard' },
        { value: LaundryExpressOption.$2, label: '2-Hour Express' },
        { value: LaundryExpressOption.$3, label: 'Same Day' },
        { value: LaundryExpressOption.$4, label: 'Next Day' }
    ];

    itemTypes = [
        { value: LaundryItemType.$1, label: 'Shirt' },
        { value: LaundryItemType.$2, label: 'Pants' },
        { value: LaundryItemType.$3, label: 'Dress' },
        { value: LaundryItemType.$4, label: 'Jacket' },
        { value: LaundryItemType.$5, label: 'Underwear' },
        { value: LaundryItemType.$6, label: 'Socks' },
        { value: LaundryItemType.$7, label: 'Bedding' },
        { value: LaundryItemType.$8, label: 'Towels' },
        { value: LaundryItemType.$9, label: 'Other' }
    ];

    constructor(
        private fb: FormBuilder,
        private dialogRef: MatDialogRef<CreateLaundryRequestDialogComponent>,
        private tokenService: TokenService,
        private laundryService: LaundryService,
        private notificationService: NotificationService,
        private cdr: ChangeDetectorRef
    ) {
        this.requestForm = this.fb.group({
            serviceType: [LaundryServiceType.$2, Validators.required],
            expressOption: [LaundryExpressOption.$1, Validators.required],
            pickupScheduledFor: [null],
            specialCareInstructions: [''],
            notes: [''],
            items: this.fb.array([this.createItemFormGroup()], Validators.required)
        });
    }

    ngOnInit(): void {
        // Add validation for express options
        this.requestForm.get('expressOption')?.valueChanges.subscribe(option => {
            const pickupControl = this.requestForm.get('pickupScheduledFor');
            if (option === LaundryExpressOption.$2 || option === LaundryExpressOption.$3) {
                pickupControl?.setValidators([Validators.required]);
            } else {
                pickupControl?.clearValidators();
            }
            pickupControl?.updateValueAndValidity();
        });
    }

    get itemsFormArray(): FormArray {
        return this.requestForm.get('items') as FormArray;
    }

    createItemFormGroup(): FormGroup {
        return this.fb.group({
            itemName: ['', [Validators.required, Validators.maxLength(200)]],
            itemType: [LaundryItemType.$1, Validators.required],
            quantity: [1, [Validators.required, Validators.min(1), Validators.max(50)]],
            requiresSpecialCare: [false],
            declaredValue: [0, [Validators.min(0), Validators.max(200)]],
            notes: ['']
        });
    }

    addItem(): void {
        this.itemsFormArray.push(this.createItemFormGroup());
        this.cdr.detectChanges();
    }

    removeItem(index: number): void {
        if (this.itemsFormArray.length > 1) {
            this.itemsFormArray.removeAt(index);
        }
    }

    onSubmit(): void {
        if (this.requestForm.valid) {
            const formValue = this.requestForm.value;
            const roomId = this.tokenService.getRoomId();
            const hotelId = this.tokenService.getHotelId();

            if (!roomId || !hotelId) {
                this.notificationService.error('Guest session not found. Please log in again.');
                return;
            }

            this.loading = true;

            const items: LaundryItemRequest[] = formValue.items.map((item: any) => ({
                itemName: item.itemName,
                itemType: item.itemType,
                quantity: item.quantity,
                requiresSpecialCare: item.requiresSpecialCare || false,
                declaredValue: item.declaredValue || 0,
                notes: item.notes || null
            }));

            const request: CreateLaundryRequestRequest = {
                roomId: roomId,
                serviceType: formValue.serviceType,
                expressOption: formValue.expressOption,
                pickupScheduledFor: formValue.pickupScheduledFor ? new Date(formValue.pickupScheduledFor).toISOString() : null,
                specialCareInstructions: formValue.specialCareInstructions || null,
                notes: formValue.notes || null,
                items: items
            };

            this.laundryService.apiHotelsHotelIdLaundryRequestsPost({
                hotelId: hotelId,
                body: request
            }).subscribe({
                next: () => {
                    this.notificationService.success('Laundry request created successfully');
                    this.dialogRef.close(true);
                },
                error: (error) => {
                    this.notificationService.error(error.message || 'Failed to create laundry request');
                    this.loading = false;
                    this.cdr.detectChanges();
                }
            });
        }
    }

    onCancel(): void {
        this.dialogRef.close(false);
    }

    isExpressOption(): boolean {
        const option = this.requestForm.get('expressOption')?.value;
        return option === LaundryExpressOption.$2 || option === LaundryExpressOption.$3;
    }
}

