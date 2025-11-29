import { Component, Inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { TranslateModule } from '@ngx-translate/core';

import { KitchenOrderResponse, OrderStatus } from '../../../../api-client/models';
import { OrderStatusUtils, OrderStatusConfig } from '../../../../shared/utils';

export interface StatusUpdateDialogData {
  order: KitchenOrderResponse;
  dashboardType?: 'kitchen' | 'delivery';
}

export interface StatusUpdateResult {
  status: OrderStatus;
  reason?: string;
}

@Component({
  selector: 'app-status-update-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    TranslateModule,
    MatDialogModule,
    MatButtonModule,
    MatFormFieldModule,
    MatSelectModule,
    MatInputModule,
    MatIconModule
  ],
  templateUrl: './status-update-dialog.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class StatusUpdateDialogComponent {
  statusForm: FormGroup;

  // Available status options based on current status
  statusOptions: { value: OrderStatus; label: string; icon: string; color: string }[] = [];

  constructor(
    private fb: FormBuilder,
    public dialogRef: MatDialogRef<StatusUpdateDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: StatusUpdateDialogData
  ) {
    this.statusOptions = this.getAvailableStatusOptions(data.order.status, data.dashboardType);

    this.statusForm = this.fb.group({
      status: [OrderStatusUtils.getNextStatus(data.order.status, data.dashboardType), Validators.required],
      reason: ['']
    });
  }

  onCancel(): void {
    this.dialogRef.close();
  }

  onSubmit(): void {
    if (this.statusForm.valid) {
      const result: StatusUpdateResult = {
        status: this.statusForm.get('status')?.value,
        reason: this.statusForm.get('reason')?.value || undefined
      };
      this.dialogRef.close(result);
    }
  }

  private getAvailableStatusOptions(currentStatus: OrderStatus | undefined, dashboardType?: 'kitchen' | 'delivery'): { value: OrderStatus; label: string; icon: string; color: string }[] {

    if (!currentStatus) return [];

    const availableTransitions = OrderStatusConfig.getAvailableTransitions(currentStatus, dashboardType);

    return availableTransitions.flatMap(transition =>
      transition.to.map(status => {
        const statusInfo = OrderStatusConfig.getStatusInfo(status);
        return {
          value: status,
          label: statusInfo?.labelKey || 'KITCHEN.STATUS.UNKNOWN',
          icon: statusInfo?.icon || 'help',
          color: statusInfo?.color || ''
        };
      })
    );
  }

  getStatusColor(status: OrderStatus): string {
    return OrderStatusUtils.getStatusColor(status);
  }

  getStatusIcon(status: OrderStatus): string {
    return OrderStatusUtils.getStatusIcon(status);
  }

  getCurrentStatusLabel(): string {
    return OrderStatusUtils.getStatusLabel(this.data.order.status);
  }

  getCurrentStatusIcon(): string {
    return OrderStatusUtils.getStatusIcon(this.data.order.status);
  }

  isReasonRequired(): boolean {
    const selectedStatus = this.statusForm.get('status')?.value;
    return selectedStatus === OrderStatus.$8 || selectedStatus === OrderStatus.$9; // Rejected, Cancelled status requires reason
  }
}