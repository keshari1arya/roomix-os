import { Component, ChangeDetectionStrategy, OnInit, OnDestroy, inject } from '@angular/core';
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
import { HousekeepingRequestResponse } from '../../../../../api-client/models';

export interface RateRequestDialogData {
  request: HousekeepingRequestResponse;
}

@Component({
  selector: 'app-rate-request-dialog',
  standalone: true,
  imports: [
    CommonModule,
    MaterialModule,
    TranslateModule,
    ReactiveFormsModule
  ],
  templateUrl: './rate-request-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RateRequestDialogComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  private fb = inject(FormBuilder);
  private store = inject(Store<AppState>);
  private dialogRef = inject(MatDialogRef<RateRequestDialogComponent>);

  // Component state
  data = inject<RateRequestDialogData>(<any>undefined);
  loading$: Observable<boolean>;
  error$: Observable<string | null>;

  // Form
  ratingForm: FormGroup;
  selectedRating: number = 0;

  constructor() {
    this.loading$ = this.store.select(GuestExperienceSelectors.selectHousekeepingLoading);
    this.error$ = this.store.select(GuestExperienceSelectors.selectHousekeepingError);

    this.ratingForm = this.fb.group({
      rating: [0, [Validators.required, Validators.min(1), Validators.max(5)]],
      comments: ['', [Validators.maxLength(1000)]]
    });
  }

  ngOnInit(): void {
    // Subscribe to success actions to close dialog
    this.store.select(GuestExperienceSelectors.selectHousekeepingLoading).subscribe(loading => {
      if (!loading) {
        // Check if we just completed a successful action
        // This is a simplified approach - in a real app you'd track success state
      }
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onRatingSelect(rating: number): void {
    this.selectedRating = rating;
    this.ratingForm.patchValue({ rating });
  }

  onSubmit(): void {
    if (this.ratingForm.valid && this.data?.request) {
      const formValue = this.ratingForm.value;

      const requestId = String(this.data.request.id);
      this.store.dispatch(GuestExperienceActions.submitHousekeepingFeedback({
        requestId,
        rating: formValue.rating,
        comments: formValue.comments
      }));

      this.dialogRef.close(true);
    }
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }

  isFormValid(): boolean {
    return this.ratingForm.valid && this.selectedRating > 0;
  }

  getStars(): number[] {
    return [1, 2, 3, 4, 5];
  }

  getStarIcon(index: number): string {
    if (index <= this.selectedRating) {
      return 'star';
    } else {
      return 'star_border';
    }
  }

  getStarColor(index: number): string {
    if (index <= this.selectedRating) {
      return 'accent';
    } else {
      return 'default';
    }
  }
}
