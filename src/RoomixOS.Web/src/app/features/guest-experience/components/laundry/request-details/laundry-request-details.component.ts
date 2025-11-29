import { Component, ChangeDetectionStrategy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MaterialModule } from '../../../../../material.module';
import { LaundryService } from '../../../../../api-client/services';
import { LaundryRequestDetailsResponse, LaundryRequestStatus, LaundryServiceType, LaundryExpressOption } from '../../../../../api-client/models';
import { TokenService } from '../../../../../core/services/token.service';
import { NotificationService } from '../../../../../core/services/notification.service';

@Component({
    selector: 'app-laundry-request-details',
    standalone: true,
    imports: [CommonModule, MaterialModule],
    template: `
        <div class="laundry-details">
            <div class="banner-portfolio p-y-56">
                <div class="container">
                    <div class="d-flex align-items-center gap-3">
                        <button mat-icon-button (click)="router.navigate(['/guest/laundry'])">
                            <mat-icon>arrow_back</mat-icon>
                        </button>
                        <h2 class="section-sub-title f-s-44 lh-normal f-w-700">Laundry Request Details</h2>
                    </div>
                </div>
            </div>

            <div class="cards-list bg-white p-y-48 p-x-0" *ngIf="request">
                <div class="container">
                    <mat-card class="cardWithShadow">
                        <mat-card-header>
                            <mat-card-title>Room {{ request.roomNumber }}</mat-card-title>
                            <mat-card-subtitle>
                                <mat-chip [color]="getStatusColor(request.status)">
                                    {{ getStatusLabel(request.status) }}
                                </mat-chip>
                            </mat-card-subtitle>
                        </mat-card-header>
                        <mat-card-content>
                            <div class="row m-t-16">
                                <div class="col-md-6">
                                    <p><strong>Service Type:</strong> {{ getServiceTypeLabel(request.serviceType) }}</p>
                                    <p><strong>Express Option:</strong> {{ getExpressOptionLabel(request.expressOption) }}</p>
                                    <p><strong>Pickup Scheduled:</strong> {{ request.pickupScheduledFor | date:'short' }}</p>
                                </div>
                                <div class="col-md-6">
                                    <p><strong>Total Items:</strong> {{ request.items?.length || 0 }}</p>
                                    <p><strong>Assigned To:</strong> {{ request.assignedToUserName || 'Unassigned' }}</p>
                                    <p><strong>Created:</strong> {{ request.createdAt | date:'short' }}</p>
                                </div>
                            </div>
                            <div *ngIf="request.notes" class="m-t-16">
                                <strong>Notes:</strong>
                                <p>{{ request.notes }}</p>
                            </div>
                            <div *ngIf="request.specialCareInstructions" class="m-t-16">
                                <strong>Special Care Instructions:</strong>
                                <p>{{ request.specialCareInstructions }}</p>
                            </div>
                            <div *ngIf="request.items && request.items.length > 0" class="m-t-24">
                                <h3>Items</h3>
                                <mat-list>
                                    <mat-list-item *ngFor="let item of request.items">
                                        <mat-icon matListItemIcon>inventory</mat-icon>
                                        <div matListItemTitle>{{ item.itemName }}</div>
                                        <div matListItemLine>Quantity: {{ item.quantity }} | Type: {{ item.itemType }}</div>
                                    </mat-list-item>
                                </mat-list>
                            </div>
                        </mat-card-content>
                    </mat-card>
                </div>
            </div>
        </div>
    `
})
export class LaundryRequestDetailsComponent implements OnInit {
    request: LaundryRequestDetailsResponse | null = null;
    loading = false;

    LaundryRequestStatus = LaundryRequestStatus;
    LaundryServiceType = LaundryServiceType;
    LaundryExpressOption = LaundryExpressOption;

    constructor(
        public router: Router,
        private route: ActivatedRoute,
        private tokenService: TokenService,
        private laundryService: LaundryService,
        private notificationService: NotificationService
    ) {}

    ngOnInit(): void {
        const requestId = this.route.snapshot.paramMap.get('id');
        const hotelId = this.tokenService.getHotelId();

        if (!requestId || !hotelId) {
            this.notificationService.error('Invalid request or session');
            this.router.navigate(['/guest/laundry']);
            return;
        }

        this.loading = true;
        this.laundryService.apiHotelsHotelIdLaundryRequestsRequestIdGet({
            hotelId: hotelId,
            requestId: requestId
        }).subscribe({
            next: (request) => {
                this.request = request;
                this.loading = false;
            },
            error: (error) => {
                this.notificationService.error(error.message || 'Failed to load request details');
                this.router.navigate(['/guest/laundry']);
            }
        });
    }

    getStatusLabel(status: LaundryRequestStatus | undefined): string {
        if (!status) return 'Unknown';
        switch (status) {
            case LaundryRequestStatus.$1: return 'Pending';
            case LaundryRequestStatus.$2: return 'Scheduled';
            case LaundryRequestStatus.$3: return 'PickedUp';
            case LaundryRequestStatus.$4: return 'InProgress';
            case LaundryRequestStatus.$5: return 'ReadyForDelivery';
            case LaundryRequestStatus.$6: return 'OutForDelivery';
            case LaundryRequestStatus.$7: return 'Delivered';
            case LaundryRequestStatus.$8: return 'Cancelled';
            default: return 'Unknown';
        }
    }

    getStatusColor(status: LaundryRequestStatus | undefined): string {
        if (!status) return 'default';
        switch (status) {
            case LaundryRequestStatus.$1: return 'warn';
            case LaundryRequestStatus.$2: return 'primary';
            case LaundryRequestStatus.$3: return 'primary';
            case LaundryRequestStatus.$4: return 'accent';
            case LaundryRequestStatus.$5: return 'primary';
            case LaundryRequestStatus.$6: return 'primary';
            case LaundryRequestStatus.$7: return 'accent';
            case LaundryRequestStatus.$8: return 'default';
            default: return 'default';
        }
    }

    getServiceTypeLabel(type: LaundryServiceType | undefined): string {
        if (!type) return 'Unknown';
        switch (type) {
            case LaundryServiceType.$1: return 'Wash Only';
            case LaundryServiceType.$2: return 'Wash & Dry';
            case LaundryServiceType.$3: return 'Wash & Iron';
            case LaundryServiceType.$4: return 'Dry Clean';
            default: return 'Unknown';
        }
    }

    getExpressOptionLabel(option: LaundryExpressOption | undefined): string {
        if (!option || option === LaundryExpressOption.$1) return 'Standard';
        switch (option) {
            case LaundryExpressOption.$2: return '2-Hour Express';
            case LaundryExpressOption.$3: return 'Same Day';
            case LaundryExpressOption.$4: return 'Next Day';
            default: return 'Standard';
        }
    }
}

