import { ChangeDetectionStrategy, Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatDividerModule } from '@angular/material/divider';
import { TranslateModule } from '@ngx-translate/core';
import { CreateMenuCategoryRequest } from '../../../../../api-client/models/create-menu-category-request';
import { TablerIconComponent } from 'angular-tabler-icons';

export interface CategoryEditData {
  initial?: Partial<CreateMenuCategoryRequest>;
}

@Component({
  selector: 'rxos-category-edit-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatDividerModule,
    TranslateModule,
    TablerIconComponent
  ],
  templateUrl: './category-edit-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CategoryEditDialogComponent {
  form = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(200)]],
    description: ['', [Validators.maxLength(1000)]],
    displayOrder: [0, [Validators.min(0)]],
    imageUrl: ['', [Validators.maxLength(500)]],
    icon: ['', [Validators.maxLength(100)]]
  });

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<CategoryEditDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: CategoryEditData
  ) {
    if (data?.initial) {
      this.form.patchValue(data.initial);
    }
  }

  submit(): void {
    if (this.form.valid) {
      this.dialogRef.close(this.form.value as CreateMenuCategoryRequest);
    }
  }

  cancel(): void {
    this.dialogRef.close();
  }
}

