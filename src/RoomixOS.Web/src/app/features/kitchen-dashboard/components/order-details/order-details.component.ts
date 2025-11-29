import { Component, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatDividerModule } from '@angular/material/divider';
import { TranslateModule } from '@ngx-translate/core';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { KitchenOrderResponse, OrderStatus } from '../../../../api-client/models';
import { OrderStatusUtils } from '../../../../shared/utils';
import { selectOrderById } from '../../store/kitchen.selectors';

@Component({
  selector: 'app-kitchen-order-details',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    TranslateModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatDividerModule
  ],
  template: `
    <div style="padding: 24px;">
      <div style="display: flex; align-items: center; gap: 16px; margin-bottom: 24px;">
        <button mat-icon-button (click)="onBack()">
          <mat-icon>arrow_back</mat-icon>
        </button>
        <h1 style="margin: 0;">{{ 'KITCHEN.ORDER_DETAILS.TITLE' | translate }}</h1>
      </div>

      <ng-container *ngIf="order$ | async as order">
        <mat-card>
          <mat-card-content>
            <div style="display: flex; justify-content: space-between; align-items: start; margin-bottom: 16px;">
              <div>
                <h2>Order #{{ order.id?.substring(0, 8) }}</h2>
                <p class="mat-body-2">{{ 'KITCHEN.ORDER.PLACED_AT' | translate }}: {{ order.placedAt | date:'medium' }}</p>
              </div>
              <mat-chip [color]="getStatusColor(order.status)" selected>
                <mat-icon>{{ getStatusIcon(order.status) }}</mat-icon>
                {{ getStatusLabel(order.status) }}
              </mat-chip>
            </div>

            <mat-divider style="margin: 16px 0;"></mat-divider>

            <div *ngIf="order.items && order.items.length > 0">
              <h3>{{ 'KITCHEN.ORDER_DETAILS.ITEMS' | translate }}</h3>
              <div *ngFor="let item of order.items" style="padding: 8px 0; border-bottom: 1px solid #f0f0f0;">
                <div style="display: flex; justify-content: space-between; align-items: center;">
                  <div>
                    <strong>{{ item.name }}</strong>
                    <p class="mat-caption" *ngIf="item.estimatedPrepMinutes">{{ item.estimatedPrepMinutes }} min prep time</p>
                  </div>
                  <div style="text-align: right;">
                    <div>{{ item.quantity }}x</div>
                  </div>
                </div>
              </div>
            </div>

            <mat-divider style="margin: 16px 0;" *ngIf="order.notes"></mat-divider>

            <div *ngIf="order.notes">
              <h3>{{ 'KITCHEN.ORDER_DETAILS.NOTES' | translate }}</h3>
              <p>{{ order.notes }}</p>
            </div>
          </mat-card-content>
        </mat-card>
      </ng-container>

      <div *ngIf="!(order$ | async)" style="text-align: center; padding: 48px;">
        <p>{{ 'KITCHEN.ORDER_DETAILS.NOT_FOUND' | translate }}</p>
      </div>
    </div>
  `,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class KitchenOrderDetailsComponent {
  order$: Observable<KitchenOrderResponse | null>;

  constructor(
    private store: Store,
    private route: ActivatedRoute,
    private router: Router
  ) {
    this.order$ = this.store.select(selectOrderById(this.route.snapshot.params['orderId']));
  }


  onBack(): void {
    this.router.navigate(['../'], { relativeTo: this.route });
  }

  getStatusColor(status: OrderStatus | undefined): string {
    return OrderStatusUtils.getStatusColor(status);
  }

  getStatusIcon(status: OrderStatus | undefined): string {
    return OrderStatusUtils.getStatusIcon(status);
  }

  getStatusLabel(status: OrderStatus | undefined): string {
    return OrderStatusUtils.getStatusLabel(status);
  }
}