import { ChangeDetectionStrategy, Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatButtonModule } from '@angular/material/button';
import { MatDividerModule } from '@angular/material/divider';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconComponent } from 'angular-tabler-icons';
import { CreateMenuRequest } from '../../../../api-client/models/create-menu-request';
import { MenuType } from '../../../../api-client/models/menu-type';

export interface MenuEditData {
  initial?: Partial<CreateMenuRequest>;
}

@Component({
  selector: 'rxos-menu-edit-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatCheckboxModule,
    MatButtonModule,
    MatDividerModule,
    TranslateModule,
    TablerIconComponent
  ],
  templateUrl: './menu-edit-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MenuEditDialogComponent {
  form = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(200)]],
    description: ['', [Validators.maxLength(1000)]],
    type: [0 as MenuType, [Validators.required]],
    isActive: [true],
    displayOrder: [0, [Validators.min(0)]],
    imageUrl: ['', [Validators.maxLength(500)]]
  });

  imageUrl: string | ArrayBuffer | null = null;

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<MenuEditDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: MenuEditData
  ) {
    if (data?.initial) {
      this.form.patchValue(data.initial);
      if (data.initial.imageUrl) {
        this.imageUrl = data.initial.imageUrl;
      }
    }
  }

  onFileSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (file) {
      const reader = new FileReader();
      reader.onload = () => {
        this.imageUrl = reader.result;
        this.form.patchValue({ imageUrl: reader.result as string });
      };
      reader.readAsDataURL(file);
    }
  }

  submit(): void {
    if (this.form.valid) {
      this.dialogRef.close(this.form.value as CreateMenuRequest);
    }
  }

  cancel(): void {
    this.dialogRef.close();
  }
}
