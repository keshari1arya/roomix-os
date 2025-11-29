import { Component, Inject, ChangeDetectionStrategy } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef, MatDialogTitle, MatDialogContent, MatDialogActions } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { CommonModule } from '@angular/common';
import { Store } from '@ngrx/store';
import * as AuthActions from '../../../auth/store/auth.actions';
import { TablerIconsModule } from 'angular-tabler-icons';

export interface SubscriptionPurchaseSuccessDialogData {
  message?: string;
}

@Component({
  selector: 'app-subscription-purchase-success-dialog',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogTitle,
    MatDialogContent,
    MatDialogActions,
    MatButtonModule,
    TablerIconsModule
  ],
  templateUrl: './subscription-purchase-success-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SubscriptionPurchaseSuccessDialogComponent {
  constructor(
    private readonly dialogRef: MatDialogRef<SubscriptionPurchaseSuccessDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: SubscriptionPurchaseSuccessDialogData,
    private store: Store
  ) {
    // Prevent dialog from closing on backdrop click or ESC key
    dialogRef.disableClose = true;
  }

  onLogout(): void {
    // Close dialog first
    this.dialogRef.close();
    
    // Dispatch logout action (effect will handle navigation to login page)
    this.store.dispatch(AuthActions.logout());
  }
}

