import { Component, ChangeDetectionStrategy, OnInit, OnDestroy, AfterViewInit, ViewChildren, QueryList, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { Location } from '@angular/common';
import { Store } from '@ngrx/store';
import { Observable, Subject } from 'rxjs';
import { map, takeUntil } from 'rxjs/operators';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { MaterialModule } from '../../../../../material.module';
import { MatDialog } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { Actions, ofType } from '@ngrx/effects';
import { TablerIconsModule } from 'angular-tabler-icons';

import { AppState } from '../../../../../store/app.state';
import * as TransportActions from '../../../../transport/store/transport.actions';
import * as TransportSelectors from '../../../../transport/store/transport.selectors';
import { TransportRequestResponse, TransportStatus, TransportType } from '../../../../../api-client/models';
import { CreateTransportRequestDialogComponent } from '../create-request-dialog/create-transport-request-dialog.component';
import { CancelTransportDialogComponent } from '../cancel-dialog/cancel-transport-dialog.component';
import { RateTransportDialogComponent } from '../rate-dialog/rate-transport-dialog.component';

@Component({
    selector: 'app-transport-list',
    standalone: true,
    imports: [
        CommonModule,
        MaterialModule,
        TranslateModule,
        TablerIconsModule
    ],
    templateUrl: './transport-list.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class TransportListComponent implements OnInit, OnDestroy, AfterViewInit {
    private destroy$ = new Subject<void>();
    private actions$ = inject(Actions);

    // Observables
    transportRequests$: Observable<TransportRequestResponse[]>;
    activeRequests$: Observable<TransportRequestResponse[]>;
    completedRequests$: Observable<TransportRequestResponse[]>;
    loading$: Observable<boolean>;
    error$: Observable<string | null>;

    // Component state
    activeTabIndex = 0;
    
    // Table data sources
    activeDataSource = new MatTableDataSource<TransportRequestResponse>([]);
    completedDataSource = new MatTableDataSource<TransportRequestResponse>([]);
    
    displayedColumns = ['transportType', 'pickupLocation', 'pickupDateTime', 'passengerCount', 'status', 'driver', 'actions'];
    completedDisplayedColumns = ['transportType', 'pickupLocation', 'pickupDateTime', 'completedAt', 'status', 'actions'];
    
    @ViewChildren(MatPaginator) paginators!: QueryList<MatPaginator>;
    @ViewChildren(MatSort) sorts!: QueryList<MatSort>;

    constructor(
        private store: Store<AppState>,
        public router: Router,
        private dialog: MatDialog,
        private translate: TranslateService,
        private location: Location
    ) {
        this.transportRequests$ = this.store.select(TransportSelectors.selectAllTransportRequests);
        this.loading$ = this.store.select(TransportSelectors.selectTransportLoading);
        this.error$ = this.store.select(TransportSelectors.selectTransportError);

        // Create separate observables for active and completed requests
        this.activeRequests$ = this.transportRequests$.pipe(
            map(requests => this.filterRequests(requests, 'active'))
        );
        
        this.completedRequests$ = this.transportRequests$.pipe(
            map(requests => this.filterRequests(requests, 'completed'))
        );
    }

    ngOnInit(): void {
        this.loadRequests();

        // Subscribe to data and update data sources
        this.activeRequests$.pipe(takeUntil(this.destroy$)).subscribe(requests => {
            this.activeDataSource.data = requests || [];
        });

        this.completedRequests$.pipe(takeUntil(this.destroy$)).subscribe(requests => {
            this.completedDataSource.data = requests || [];
        });

        // Listen for cancel success to reload requests
        this.actions$.pipe(
            ofType(TransportActions.cancelTransportRequestSuccess),
            takeUntil(this.destroy$)
        ).subscribe(() => {
            this.loadRequests();
        });
    }

    ngAfterViewInit(): void {
        // Assign paginators and sorts to data sources
        this.paginators.changes.pipe(takeUntil(this.destroy$)).subscribe(() => {
            this.assignPaginators();
        });

        this.sorts.changes.pipe(takeUntil(this.destroy$)).subscribe(() => {
            this.assignSorts();
        });

        // Initial assignment
        setTimeout(() => {
            this.assignPaginators();
            this.assignSorts();
        }, 100);
    }

    private assignPaginators(): void {
        const paginatorsArray = this.paginators.toArray();
        if (paginatorsArray.length > 0) {
            this.activeDataSource.paginator = paginatorsArray[0];
        }
        if (paginatorsArray.length > 1) {
            this.completedDataSource.paginator = paginatorsArray[1];
        }
    }

    private assignSorts(): void {
        const sortsArray = this.sorts.toArray();
        if (sortsArray.length > 0) {
            this.activeDataSource.sort = sortsArray[0];
        }
        if (sortsArray.length > 1) {
            this.completedDataSource.sort = sortsArray[1];
        }
    }

    ngOnDestroy(): void {
        this.destroy$.next();
        this.destroy$.complete();
    }

    loadRequests(): void {
        this.store.dispatch(TransportActions.loadTransportRequests());
    }

    onTabChange(index: number): void {
        this.activeTabIndex = index;
        // Paginators are already assigned in ngAfterViewInit
    }

    onBack(): void {
        this.location.back();
    }

    applyFilter(event: Event | string): void {
        const filterValue = typeof event === 'string' ? event : (event.target as HTMLInputElement).value;
        const trimmedValue = filterValue.trim().toLowerCase();
        
        this.activeDataSource.filter = trimmedValue;
        this.completedDataSource.filter = trimmedValue;

        // Custom filter predicate
        const filterPredicate = (request: TransportRequestResponse, filter: string) => {
            if (!filter) return true;
            const search = filter.toLowerCase();
            const transportTypeStr = this.getTransportTypeLabel(request.transportType).toLowerCase();
            const statusStr = this.getStatusLabel(request.status).toLowerCase();
            return (
                transportTypeStr.includes(search) ||
                request.pickupLocation?.toLowerCase().includes(search) ||
                request.dropoffLocation?.toLowerCase().includes(search) ||
                request.assignedToDriverName?.toLowerCase().includes(search) ||
                statusStr.includes(search)
            );
        };

        this.activeDataSource.filterPredicate = filterPredicate;
        this.completedDataSource.filterPredicate = filterPredicate;

        // Reset pagination for all data sources
        this.paginators?.forEach(paginator => {
            if (paginator) {
                paginator.firstPage();
            }
        });
    }

    getStatusColorStyle(status: TransportStatus | undefined): { backgroundColor: string; color: string } {
        if (!status) {
            return { backgroundColor: '#e0e0e0', color: '#000' };
        }
        
        switch (status) {
            case TransportStatus.$1: // Pending
                return { backgroundColor: 'rgba(255, 152, 0, 0.1)', color: '#f57c00' };
            case TransportStatus.$2: // Confirmed
                return { backgroundColor: 'rgba(25, 118, 210, 0.1)', color: '#1976d2' };
            case TransportStatus.$3: // InProgress
                return { backgroundColor: 'rgba(156, 39, 176, 0.1)', color: '#9c27b0' };
            case TransportStatus.$4: // Completed
                return { backgroundColor: 'rgba(76, 175, 80, 0.1)', color: '#388e3c' };
            case TransportStatus.$5: // Cancelled
                return { backgroundColor: 'rgba(158, 158, 158, 0.1)', color: '#616161' };
            default:
                return { backgroundColor: '#e0e0e0', color: '#000' };
        }
    }

    onCreateRequest(): void {
        const dialogRef = this.dialog.open(CreateTransportRequestDialogComponent, {
            width: '700px',
            maxWidth: '90vw'
        });

        dialogRef.afterClosed().subscribe(result => {
            if (result) {
                this.loadRequests();
            }
        });
    }

    onViewRequest(request: TransportRequestResponse): void {
        this.router.navigate(['/guest/transport', request.id]);
    }

    onCancelRequest(request: TransportRequestResponse): void {
        const dialogRef = this.dialog.open(CancelTransportDialogComponent, {
            width: '500px',
            maxWidth: '90vw',
            data: { request }
        });

        dialogRef.afterClosed().pipe(
            takeUntil(this.destroy$)
        ).subscribe();
    }

    onRateRequest(request: TransportRequestResponse): void {
        const dialogRef = this.dialog.open(RateTransportDialogComponent, {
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

    getTransportTypeLabel(type: TransportType | undefined): string {
        if (!type) return this.translate.instant('TRANSPORT.TYPE.UNKNOWN');
        switch (type) {
            case TransportType.$1: return this.translate.instant('TRANSPORT.TYPE.AIRPORT_TRANSFER');
            case TransportType.$2: return this.translate.instant('TRANSPORT.TYPE.LOCAL_TRANSPORTATION');
            case TransportType.$3: return this.translate.instant('TRANSPORT.TYPE.CAR_RENTAL');
            case TransportType.$4: return this.translate.instant('TRANSPORT.TYPE.TOUR_EXCURSION');
            default: return this.translate.instant('TRANSPORT.TYPE.UNKNOWN');
        }
    }

    getTransportTypeIcon(type: TransportType | undefined): string {
        if (!type) return 'help';
        switch (type) {
            case TransportType.$1: return 'flight';
            case TransportType.$2: return 'local_taxi';
            case TransportType.$3: return 'directions_car';
            case TransportType.$4: return 'tour';
            default: return 'help';
        }
    }

    getStatusLabel(status: TransportStatus | undefined): string {
        if (!status) return this.translate.instant('TRANSPORT.STATUS.UNKNOWN');
        switch (status) {
            case TransportStatus.$1: return this.translate.instant('TRANSPORT.STATUS.PENDING');
            case TransportStatus.$2: return this.translate.instant('TRANSPORT.STATUS.CONFIRMED');
            case TransportStatus.$3: return this.translate.instant('TRANSPORT.STATUS.IN_PROGRESS');
            case TransportStatus.$4: return this.translate.instant('TRANSPORT.STATUS.COMPLETED');
            case TransportStatus.$5: return this.translate.instant('TRANSPORT.STATUS.CANCELLED');
            default: return this.translate.instant('TRANSPORT.STATUS.UNKNOWN');
        }
    }

    getStatusColor(status: TransportStatus | undefined): string {
        if (!status) return 'default';
        switch (status) {
            case TransportStatus.$1: return 'warn';
            case TransportStatus.$2: return 'accent';
            case TransportStatus.$3: return 'primary';
            case TransportStatus.$4: return 'accent';
            case TransportStatus.$5: return 'default';
            default: return 'default';
        }
    }

    canCancelRequest(request: TransportRequestResponse): boolean {
        return request.status === TransportStatus.$1; // Pending
    }

    canRateRequest(request: TransportRequestResponse): boolean {
        return request.status === TransportStatus.$4; // Completed
    }

    private filterRequests(requests: TransportRequestResponse[], activeTab: 'active' | 'completed'): TransportRequestResponse[] {
        if (activeTab === 'active') {
            return requests.filter(r =>
                r.status === TransportStatus.$1 ||  // Pending
                r.status === TransportStatus.$2 ||  // Confirmed
                r.status === TransportStatus.$3     // InProgress
            );
        } else {
            return requests.filter(r =>
                r.status === TransportStatus.$4 ||  // Completed
                r.status === TransportStatus.$5     // Cancelled
            );
        }
    }
}
