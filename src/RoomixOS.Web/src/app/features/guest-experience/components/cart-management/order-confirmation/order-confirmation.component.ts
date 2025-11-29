import { Component, Input, Output, EventEmitter, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';
import { MaterialModule } from 'src/app/material.module';

@Component({
  selector: 'app-order-confirmation',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MaterialModule,
    TranslateModule
  ],
  templateUrl: './order-confirmation.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class OrderConfirmationComponent {
  @Input() cart: any | null = null;
  @Input() total: number | null = 0;
  @Input() isPlacing: boolean | null = false;
  
  @Output() placeOrder = new EventEmitter<any>();
  @Output() back = new EventEmitter<void>();

  orderForm: FormGroup;

  constructor(private fb: FormBuilder) {
    this.orderForm = this.fb.group({
      orderType: ['RoomService', Validators.required],
      specialInstructions: [''],
      contactPhone: [''],
      requestedDeliveryTime: [null]
    });
  }

  onSubmitOrder(): void {
    if (this.orderForm.valid) {
      this.placeOrder.emit(this.orderForm.value);
    }
  }

  onGoBack(): void {
    this.back.emit();
  }

  get estimatedDeliveryTime(): Date {
    const now = new Date();
    const prepTime = this.cart?.items?.reduce((max: number, item: any) => 
      Math.max(max, item.prepTimeMinutes || 0), 0) || 30;
    return new Date(now.getTime() + (prepTime + 15) * 60000); // Add 15min buffer
  }
}
