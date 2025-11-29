import { Component, ChangeDetectionStrategy, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { Observable, Subject, BehaviorSubject, combineLatest, of } from 'rxjs';
import { map, takeUntil, catchError } from 'rxjs/operators';
import { TranslateModule } from '@ngx-translate/core';
import { MaterialModule } from '../../../../../material.module';
import { MatDialog } from '@angular/material/dialog';
import { LaundryService } from '../../../../../api-client/services';
import { LaundryRequestResponse, LaundryRequestStatus, LaundryServiceType, LaundryExpressOption } from '../../../../../api-client/models';
import { CreateLaundryRequestDialogComponent } from '../create-request-dialog/create-laundry-request-dialog.component';
import { CancelLaundryRequestDialogComponent } from '../cancel-request-dialog/cancel-laundry-request-dialog.component';
import { TokenService } from '../../../../../core/services/token.service';
import { NotificationService } from '../../../../../core/services/notification.service';

@Component({
    selector: 'app-laundry-list',
    standalone: true,
    imports: [
        CommonModule,
        MaterialModule,
        TranslateModule
    ],
    templateUrl: './laundry-list.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class LaundryListComponent implements OnInit, OnDestroy {
    private destroy$ = new Subject<void>();
    private activeTab$ = new BehaviorSubject<'active' | 'completed'>('active');

    // Observables
    laundryRequests$ = new BehaviorSubject<LaundryRequestResponse[]>([]);
    filteredRequests$: Observable<LaundryRequestResponse[]>;
    loading$ = new BehaviorSubject<boolean>(false);
    error$ = new BehaviorSubject<string | null>(null);

    // Component state
    activeTab: 'active' | 'completed' = 'active';

    // Enums for template
    LaundryRequestStatus = LaundryRequestStatus;
    LaundryServiceType = LaundryServiceType;
    LaundryExpressOption = LaundryExpressOption;

    constructor(
        public router: Router,
        private dialog: MatDialog,
        private tokenService: TokenService,
        private laundryService: LaundryService,
        private notificationService: NotificationService
    ) {
        // Create filtered requests observable that reacts to both requests and activeTab changes
        this.filteredRequests$ = combineLatest([
            this.laundryRequests$.asObservable(),
            this.activeTab$
        ]).pipe(
            map(([requests, activeTab]) => this.filterRequests(requests, activeTab))
        );
    }

    ngOnInit(): void {
        this.loadRequests();
    }

    ngOnDestroy(): void {
        this.destroy$.next();
        this.destroy$.complete();
        this.activeTab$.complete();
    }

    loadRequests(): void {
        const hotelId = this.tokenService.getHotelId();
        if (!hotelId) {
            this.error$.next('Guest session not found. Please log in again.');
            return;
        }

        this.loading$.next(true);
        this.error$.next(null);

        this.laundryService.apiHotelsHotelIdLaundryRequestsGet({ hotelId })
            .pipe(
                takeUntil(this.destroy$),
                catchError(error => {
                    this.error$.next(error.message || 'Failed to load laundry requests');
                    this.loading$.next(false);
                    return of([]);
                })
            )
            .subscribe(requests => {
                this.laundryRequests$.next(requests);
                this.loading$.next(false);
            });
    }

    onTabChange(tab: 'active' | 'completed'): void {
        this.activeTab = tab;
        this.activeTab$.next(tab);
    }

    onCreateRequest(): void {
        const dialogRef = this.dialog.open(CreateLaundryRequestDialogComponent, {
            width: '700px',
            maxWidth: '90vw'
        });

        dialogRef.afterClosed().subscribe(result => {
            if (result) {
                this.loadRequests();
            }
        });
    }

    onViewRequest(request: LaundryRequestResponse): void {
        if (request.id) {
            this.router.navigate(['/guest/laundry', request.id]);
        }
    }

    onCancelRequest(request: LaundryRequestResponse): void {
        const dialogRef = this.dialog.open(CancelLaundryRequestDialogComponent, {
            width: '500px',
            maxWidth: '90vw',
            data: { request }
        });

        dialogRef.afterClosed().subscribe(result => {
            if (result) {
                this.loadRequests();
            }
        });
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

    canCancelRequest(request: LaundryRequestResponse): boolean {
        return request.status === LaundryRequestStatus.$1 || request.status === LaundryRequestStatus.$2; // Pending or Scheduled
    }

    private filterRequests(requests: LaundryRequestResponse[], activeTab: 'active' | 'completed'): LaundryRequestResponse[] {
        if (activeTab === 'active') {
            return requests.filter(r => 
                r.status !== LaundryRequestStatus.$7 && r.status !== LaundryRequestStatus.$8
            );
        } else {
            return requests.filter(r => 
                r.status === LaundryRequestStatus.$7 || r.status === LaundryRequestStatus.$8
            );
        }
    }
}

