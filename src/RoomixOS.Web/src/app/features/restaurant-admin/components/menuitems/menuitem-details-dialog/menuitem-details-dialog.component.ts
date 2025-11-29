import { ChangeDetectionStrategy, Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatDividerModule } from '@angular/material/divider';
import { MatCardModule } from '@angular/material/card';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconComponent } from 'angular-tabler-icons';
import { MenuItemResponse } from '../../../../../api-client/models/menu-item-response';

export interface MenuItemDetailsDialogData {
  menuItem: MenuItemResponse;
}

@Component({
  selector: 'rxos-menuitem-details-dialog',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatDividerModule,
    MatCardModule,
    TranslateModule,
    TablerIconComponent
  ],
  templateUrl: './menuitem-details-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MenuItemDetailsDialogComponent {
  constructor(
    private dialogRef: MatDialogRef<MenuItemDetailsDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: MenuItemDetailsDialogData
  ) {}

  get menuItem(): MenuItemResponse {
    return this.data.menuItem;
  }

  close(): void {
    this.dialogRef.close();
  }

  getDietaryRestrictions(): string[] {
    if (!this.menuItem.dietaryRestrictions) return [];
    try {
      return JSON.parse(this.menuItem.dietaryRestrictions);
    } catch {
      return this.menuItem.dietaryRestrictions.split(',').map(s => s.trim());
    }
  }

  getAllergens(): string[] {
    if (!this.menuItem.allergens) return [];
    try {
      return JSON.parse(this.menuItem.allergens);
    } catch {
      return this.menuItem.allergens.split(',').map(s => s.trim());
    }
  }
}

