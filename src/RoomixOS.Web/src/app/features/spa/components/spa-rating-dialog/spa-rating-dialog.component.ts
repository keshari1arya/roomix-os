import { ChangeDetectionStrategy, Component, Inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';
import { AppointmentResponse } from '../../store/spa.models';

export interface RatingDialogData {
    appointment: AppointmentResponse;
}

export interface RatingDialogResult {
    success: boolean;
    rating: number;
    review?: string;
}

@Component({
    selector: 'app-spa-rating-dialog',
    standalone: true,
    imports: [
        CommonModule,
        ReactiveFormsModule,
        MatDialogModule,
        MatButtonModule,
        MatFormFieldModule,
        MatInputModule,
        MatIconModule,
        TranslateModule,
        TablerIconsModule,
    ],
    templateUrl: './spa-rating-dialog.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SpaRatingDialogComponent implements OnInit {
    ratingForm!: FormGroup;
    selectedRating: number = 0;
    hoveredRating: number = 0;

    constructor(
        private fb: FormBuilder,
        public dialogRef: MatDialogRef<SpaRatingDialogComponent>,
        @Inject(MAT_DIALOG_DATA) public data: RatingDialogData
    ) {
        this.initializeForm();
    }

    ngOnInit(): void {
        // Pre-fill rating if appointment was already rated
        if (this.data.appointment.rating) {
            this.selectedRating = this.data.appointment.rating;
            this.ratingForm.patchValue({
                rating: this.data.appointment.rating,
                review: this.data.appointment.review || ''
            });
        }
    }

    private initializeForm(): void {
        this.ratingForm = this.fb.group({
            rating: [0, [Validators.required, Validators.min(1), Validators.max(5)]],
            review: ['', [Validators.maxLength(500)]]
        });
    }

    onStarClick(rating: number): void {
        this.selectedRating = rating;
        this.ratingForm.patchValue({ rating });
    }

    onStarHover(rating: number): void {
        this.hoveredRating = rating;
    }

    onStarLeave(): void {
        this.hoveredRating = 0;
    }

    onSubmit(): void {
        if (this.ratingForm.invalid) {
            return;
        }

        const formValue = this.ratingForm.value;
        const result: RatingDialogResult = {
            success: true,
            rating: formValue.rating,
            review: formValue.review?.trim() || undefined
        };

        this.dialogRef.close(result);
    }

    onCancel(): void {
        this.dialogRef.close({ success: false, rating: 0 });
    }

    getStarClass(index: number): string {
        const rating = this.hoveredRating || this.selectedRating;
        if (index <= rating) {
            return 'star-filled text-warning';
        }
        return 'star-outline text-muted';
    }

    getTreatmentName(): string {
        return this.data.appointment.treatmentName || 'Treatment';
    }
}


