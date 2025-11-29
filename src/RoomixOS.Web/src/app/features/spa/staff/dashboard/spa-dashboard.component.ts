import { ChangeDetectionStrategy, Component, OnInit, OnDestroy, AfterViewInit, ViewChild, inject, signal, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Store } from '@ngrx/store';
import { Observable, Subject, combineLatest } from 'rxjs';
import { takeUntil, filter, switchMap, map, debounceTime, distinctUntilChanged, startWith } from 'rxjs/operators';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTabsModule } from '@angular/material/tabs';
import { MatTableModule, MatTableDataSource } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatDialogModule } from '@angular/material/dialog';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';
import { FormBuilder, FormGroup, ReactiveFormsModule, FormControl } from '@angular/forms';
import { SpaStatusService } from '../../services/spa-status.service';
import { AppState } from '../../../../store/app.state';
import { selectCurrentHotelId, selectHasHotels } from '../../../../store/app.selectors';
import * as SpaActions from '../../store/spa.actions';
import * as SpaSelectors from '../../store/spa.selectors';
import { AppointmentResponse, TherapistResponse } from '../../store/spa.models';
import { MatDialog } from '@angular/material/dialog';
import { AppointmentDetailsDialogComponent } from '../../components/appointment-details-dialog/appointment-details-dialog.component';
import { AuthService } from '../../../../core/services/auth.service';
import { SpaFacade } from '../../shared/facades/spa.facade';
import { AppointmentStatus } from '../../../../api-client/models';
import { NoHotelComponent } from '../../../../shared/components/no-hotel/no-hotel.component';
import { InstantBookingDialogComponent } from '../../admin/appointments/instant-booking-dialog/instant-booking-dialog.component';

@Component({
    selector: 'app-spa-dashboard',
    standalone: true,
    imports: [
        CommonModule,
        ReactiveFormsModule,
        MatButtonModule,
        MatCardModule,
        MatTabsModule,
        MatTableModule,
        MatIconModule,
        MatChipsModule,
        MatProgressSpinnerModule,
        MatFormFieldModule,
        MatSelectModule,
        MatDatepickerModule,
        MatInputModule,
        MatCheckboxModule,
        MatTooltipModule,
        MatDialogModule,
        MatPaginatorModule,
        MatSortModule,
        TranslateModule,
        TablerIconsModule,
        NoHotelComponent,
    ],
    templateUrl: './spa-dashboard.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SpaDashboardComponent implements OnInit, OnDestroy, AfterViewInit {
    private store = inject(Store<AppState>)
    private spaStatusService = inject(SpaStatusService);
    private fb = inject(FormBuilder);
    private dialog = inject(MatDialog);
    private authService = inject(AuthService);
    private spaFacade = inject(SpaFacade);
    private cdr = inject(ChangeDetectorRef);
    private destroy$ = new Subject<void>();

    private readonly availableAppointmentRoles = [
        'Spa Manager',
        'Spa Coordinator/Reception',
        'Spa Staff',
        'Spa Therapist',
        'Therapist',
        'Hotel Manager',
        'Hotel Admin',
        'Tenant Admin',
        'System Administrator'
    ];

    private readonly myAppointmentRoles = [
        'Spa Therapist',
        'Therapist'
    ];

    // Signals for UI state
    activeTab = signal<string>('All');
    appointmentType = signal<string>('All');
    searchQuery = signal<string>('');
    selectedAppointmentTypeIndex = signal<number>(0);

    // Observables
    allAppointments$: Observable<AppointmentResponse[]> = this.store.select(SpaSelectors.selectDashboardAppointments);
    myAppointments$: Observable<AppointmentResponse[]> = this.store.select(SpaSelectors.selectMyAppointments);
    availableAppointments$: Observable<AppointmentResponse[]> = this.store.select(SpaSelectors.selectAvailableAppointments);
    therapists$: Observable<TherapistResponse[]> = this.store.select(SpaSelectors.selectTherapists);
    loading$: Observable<boolean> = this.store.select(SpaSelectors.selectLoading);
    error$: Observable<string | undefined> = this.store.select(SpaSelectors.selectError);
    hotelId$: Observable<string | null> = this.store.select(selectCurrentHotelId);
    hasHotels$ = this.store.select(selectHasHotels);

    // Table data
    appointmentList = new MatTableDataSource<AppointmentResponse>([]);
    // Keep unfiltered appointments for counting (always load ALL without status filter)
    allAppointmentsForCount: AppointmentResponse[] = [];
    // Store current appointment arrays
    currentAllAppointments: AppointmentResponse[] = [];
    currentMyAppointments: AppointmentResponse[] = [];
    currentAvailableAppointments: AppointmentResponse[] = [];
    displayedColumns: string[] = ['chk', 'treatment', 'guest', 'therapist', 'startTime', 'endTime', 'status', 'action'];
    canViewAvailableAppointments: boolean;
    canViewMyAppointments: boolean;
    tabOrder: string[] = [];

    getDisplayedColumns(): string[] {
        if (this.isAvailableAppointmentMode()) {
            return this.displayedColumns;
        }
        return this.displayedColumns.filter(col => col !== 'chk');
    }
    hotelId: string | null = null;

    // Assignment feature
    selectedAppointments: Set<string> = new Set();
    assignmentForm: FormGroup;
    
    get selectedTherapistIdControl(): FormControl {
        return this.assignmentForm.get('selectedTherapistId') as FormControl;
    }

    // Filter form
    filterForm: FormGroup;

    @ViewChild(MatPaginator) paginator!: MatPaginator;
    @ViewChild(MatSort) sort!: MatSort;

    constructor() {
        // Filter form for search and dates (appointment type removed - now using tabs)
        this.filterForm = this.fb.group({
            search: [''],
            dateFrom: [new Date()],
            dateTo: [null],
        });

        // Assignment form for therapist selection
        this.assignmentForm = this.fb.group({
            selectedTherapistId: [null],
        });

        this.canViewAvailableAppointments = this.authService.hasAnyRole(this.availableAppointmentRoles);
        this.canViewMyAppointments = this.authService.hasAnyRole(this.myAppointmentRoles);

        this.tabOrder = ['All'];
        if (this.canViewAvailableAppointments) {
            this.tabOrder.push('Available');
        }
        if (this.canViewMyAppointments) {
            this.tabOrder.push('My');
        }
    }

    ngOnInit(): void {
        // Get hotelId from store
        this.hotelId$.pipe(
            filter(id => !!id),
            takeUntil(this.destroy$)
        ).subscribe(hotelId => {
            this.hotelId = hotelId;
            if (hotelId) {
                // Load all appointments first for status bar counting
                this.loadDashboardAppointments();
                // Load appointments for current type
                this.loadAppointmentsByType(this.appointmentType());
                // Load therapists for assignment feature
                this.loadTherapists();
            this.spaFacade.loadTreatments(hotelId);
            }
        });

        // Appointment type changes are now handled via tab changes (handleAppointmentTypeTabChange)

        // Watch for date filter changes (triggers API call)
        const dateFromControl = this.filterForm.get('dateFrom');
        const dateToControl = this.filterForm.get('dateTo');
        
        if (dateFromControl && dateToControl) {
            combineLatest([
                dateFromControl.valueChanges.pipe(startWith(dateFromControl.value)),
                dateToControl.valueChanges.pipe(startWith(dateToControl.value))
            ]).pipe(
                debounceTime(300),
                distinctUntilChanged((prev, curr) => {
                    const prevFrom = prev[0] instanceof Date ? prev[0].getTime() : null;
                    const prevTo = prev[1] instanceof Date ? prev[1].getTime() : null;
                    const currFrom = curr[0] instanceof Date ? curr[0].getTime() : null;
                    const currTo = curr[1] instanceof Date ? curr[1].getTime() : null;
                    return prevFrom === currFrom && prevTo === currTo;
                }),
                takeUntil(this.destroy$)
            ).subscribe(() => {
                if (this.hotelId) {
                    const appointmentType = this.appointmentType();
                    this.loadAppointmentsByType(appointmentType);
                }
            });
        }

        // Subscribe to all appointments data and store them
        // Always keep allAppointmentsForCount updated for status bar counting
        this.allAppointments$.pipe(
            startWith([]),
            takeUntil(this.destroy$)
        ).subscribe(all => {
            this.currentAllAppointments = all || [];
            this.allAppointmentsForCount = this.currentAllAppointments;
            // Update table only if currently on "All" tab
            if (this.appointmentType() === 'All') {
                this.updateTableData();
            }
        });
        
        this.myAppointments$.pipe(
            startWith([]),
            takeUntil(this.destroy$)
        ).subscribe(my => {
            this.currentMyAppointments = my || [];
            if (this.appointmentType() === 'My') {
                this.updateTableData();
            }
        });
        
        this.availableAppointments$.pipe(
            startWith([]),
            takeUntil(this.destroy$)
        ).subscribe(available => {
            this.currentAvailableAppointments = available || [];
            if (this.appointmentType() === 'Available') {
                this.updateTableData();
            }
        });
    }

    ngAfterViewInit(): void {
        this.appointmentList.paginator = this.paginator;
        this.appointmentList.sort = this.sort;
        this.cdr.detectChanges();
    }

    openInstantBookingDialog(): void {
        if (!this.hotelId) {
            return;
        }

        const dialogRef = this.dialog.open(InstantBookingDialogComponent, {
            width: '640px',
            maxWidth: '95vw',
            data: { hotelId: this.hotelId }
        });

        dialogRef.afterClosed()
            .pipe(takeUntil(this.destroy$))
            .subscribe();
    }

    handleAppointmentTypeTabChange(index: number): void {
        // Update selected index
        this.selectedAppointmentTypeIndex.set(index);
        
        const type = this.tabOrder[index] ?? 'All';

        // Clear selected appointments when switching tabs
        this.selectedAppointments.clear();
        
        // DON'T reset status tab - let it stay as is for seamless experience
        // Status bar is independent and always shows counts for all appointments
        
        // Update appointment type signal
        this.appointmentType.set(type);
        
        // Update table data immediately from cached data
        this.updateTableData();
        
        // Load appointments for the selected type
        if (this.hotelId) {
            this.loadAppointmentsByType(type);
        }
        
        // Force change detection
        this.cdr.markForCheck();
    }
    
    private updateTableData(): void {
        const type = this.appointmentType();
        let appointments: AppointmentResponse[] = [];
        
        switch (type) {
            case 'My':
                appointments = this.currentMyAppointments;
                break;
            case 'Available':
                appointments = this.currentAvailableAppointments;
                break;
            case 'All':
            default:
                appointments = this.currentAllAppointments;
                this.allAppointmentsForCount = appointments;
                break;
        }
        
        this.applyTableData(appointments, type);
    }
    
    private applyTableData(appointments: AppointmentResponse[], type: string): void {
        // Store unfiltered appointments for counting - always update allAppointmentsForCount when on "All" tab
        if (type === 'All') {
            this.allAppointmentsForCount = appointments;
        }
        
        // Apply status filter to table display only when on "All" tab
        // Status filtering only works for "All" appointments tab
        const currentTab = this.activeTab();
        if (currentTab !== 'All' && type === 'All') {
            const statusEnum = this.getStatusFromString(currentTab);
            if (statusEnum !== undefined) {
                // Filter by status for table display
                const filteredAppointments = this.allAppointmentsForCount.filter(a => a.status === statusEnum);
                this.appointmentList.data = filteredAppointments;
            } else {
                this.appointmentList.data = appointments;
            }
        } else {
            // For "Available" and "My" tabs, show all data without status filtering
            this.appointmentList.data = appointments;
        }
        
        // Reset pagination when data changes
        if (this.paginator) {
            this.paginator.firstPage();
        }
        
        this.filterAppointments();
        this.cdr.markForCheck();
    }

    handleTabClick(tab: string): void {
        this.activeTab.set(tab);
        
        // Status tabs only filter when on "All" appointments tab
        // Status bar always shows counts for ALL appointments regardless of current tab
        const appointmentType = this.appointmentType();
        if (appointmentType === 'All') {
            // Filter the table display based on status tab
            if (tab === 'All') {
                // Show all appointments
                this.appointmentList.data = this.allAppointmentsForCount;
            } else {
                // Filter by status
                const statusEnum = this.getStatusFromString(tab);
                if (statusEnum !== undefined) {
                    this.appointmentList.data = this.allAppointmentsForCount.filter(a => a.status === statusEnum);
                }
            }
            this.filterAppointments();
            this.cdr.markForCheck();
        }
        // For "Available" and "My" tabs, status tabs don't filter - they're just for display
    }

    getStatusNumber(statusString: string): number | undefined {
        switch (statusString) {
            case 'Pending':
                return AppointmentStatus.$0;
            case 'Confirmed':
                return AppointmentStatus.$1;
            case 'Completed':
                return AppointmentStatus.$3;
            case 'Cancelled':
                return AppointmentStatus.$4;
            case 'All':
            default:
                return undefined;
        }
    }

    loadAppointmentsByType(type: string): void {
        if (!this.hotelId) return;
        const filters = this.filterForm.value;
        const currentTab = this.activeTab();
        
        switch (type) {
            case 'My':
                if (!this.canViewMyAppointments) {
                    return;
                }
                const myFilters: any = {};
                if (filters.dateFrom) {
                    myFilters.dateFrom = filters.dateFrom instanceof Date ? filters.dateFrom.toISOString() : new Date(filters.dateFrom).toISOString();
                }
                if (filters.dateTo) {
                    myFilters.dateTo = filters.dateTo instanceof Date ? filters.dateTo.toISOString() : new Date(filters.dateTo).toISOString();
                }
                this.store.dispatch(SpaActions.loadMyAppointments({ 
                    hotelId: this.hotelId, 
                    dateFrom: myFilters.dateFrom,
                    dateTo: myFilters.dateTo 
                }));
                break;
            case 'Available':
                if (!this.canViewAvailableAppointments) {
                    return;
                }
                this.store.dispatch(SpaActions.loadAvailableAppointments({ hotelId: this.hotelId }));
                break;
            case 'All':
            default:
                this.loadDashboardAppointments();
                break;
        }
    }

    loadDashboardAppointments(): void {
        if (!this.hotelId) return;
        const filters = this.filterForm.value;
        // Always load ALL appointments without status filter for counting
        // Status filtering will be done client-side
        const filterParams: any = {};
        
        if (filters.dateFrom) {
            filterParams.dateFrom = filters.dateFrom instanceof Date ? filters.dateFrom : new Date(filters.dateFrom);
        }
        if (filters.dateTo) {
            filterParams.dateTo = filters.dateTo instanceof Date ? filters.dateTo : new Date(filters.dateTo);
        }
        
        // Don't include status filter - we'll filter client-side for display
        // This ensures we always have all appointments for counting
        
        this.store.dispatch(SpaActions.loadDashboardAppointments({ hotelId: this.hotelId, filters: filterParams }));
    }

    loadTherapists(): void {
        if (!this.hotelId) return;
        this.spaFacade.loadTherapists(this.hotelId);
    }

    filter(event?: any): void {
        const value = event?.target?.value || event || '';
        this.searchQuery.set(value);
        this.filterAppointments();
    }

    filterAppointments(): void {
        const searchTerm = this.searchQuery().toLowerCase();
        this.appointmentList.filter = searchTerm;
        
        // Custom filter predicate
        this.appointmentList.filterPredicate = (appointment: AppointmentResponse, filter: string) => {
            if (!filter) return true;
            const search = filter.toLowerCase();
            const statusStr = this.getStatusString(appointment.status);
            return (
                appointment.treatmentName?.toLowerCase().includes(search) ||
                appointment.guestName?.toLowerCase().includes(search) ||
                appointment.therapistName?.toLowerCase().includes(search) ||
                statusStr.toLowerCase().includes(search)
            );
        };
        
        if (this.paginator) {
            this.paginator.firstPage();
        }
    }

    countAppointmentsByStatus(status: string): number {
        // ALWAYS count from ALL appointments regardless of current tab
        // Status bar shows counts for all appointments, not just the current tab
        const sourceData = this.allAppointmentsForCount;
        
        if (status === 'All') {
            return sourceData.length;
        }
        // Convert status string to AppointmentStatus enum for comparison
        const statusEnum = this.getStatusFromString(status);
        if (statusEnum === undefined) return 0;
        return sourceData.filter(a => a.status === statusEnum).length;
    }

    getStatusString(status: AppointmentStatus | undefined): string {
        return this.spaStatusService.getStatusString(status);
    }

    getStatusFromString(statusString: string): AppointmentStatus | undefined {
        return this.spaStatusService.getStatusFromString(statusString);
    }

    getStatusColor(status: AppointmentStatus | undefined): { backgroundColor: string; color: string } {
        return this.spaStatusService.getStatusColorStyle(status);
    }

    // Assignment feature methods
    isAvailableAppointmentMode(): boolean {
        return this.appointmentType() === 'Available';
    }

    toggleAppointmentSelection(appointment: AppointmentResponse): void {
        const appointmentId = appointment.id || '';
        if (!appointmentId) return;
        
        if (this.selectedAppointments.has(appointmentId)) {
            this.selectedAppointments.delete(appointmentId);
        } else {
            this.selectedAppointments.add(appointmentId);
        }
        
        this.cdr.markForCheck();
    }

    isSelected(appointment: AppointmentResponse): boolean {
        const appointmentId = appointment.id || '';
        return this.selectedAppointments.has(appointmentId);
    }

    allComplete(): boolean {
        if (!this.isAvailableAppointmentMode() || this.appointmentList.data.length === 0) return false;
        return this.selectedAppointments.size === this.appointmentList.data.length && this.selectedAppointments.size > 0;
    }

    someComplete(): boolean {
        if (!this.isAvailableAppointmentMode()) return false;
        return this.selectedAppointments.size > 0 && !this.allComplete();
    }

    setAll(completed: boolean): void {
        if (!this.isAvailableAppointmentMode()) return;
        
        if (completed) {
            this.appointmentList.data.forEach(appointment => {
                const appointmentId = appointment.id || '';
                if (appointmentId) {
                    this.selectedAppointments.add(appointmentId);
                }
            });
        } else {
            this.selectedAppointments.clear();
        }
        this.cdr.markForCheck();
    }

    updateAllComplete(): void {
        // This is called when individual checkboxes change
        // The state is already updated by toggleAppointmentSelection
        this.cdr.markForCheck();
    }

    assignSelectedAppointments(): void {
        if (this.selectedAppointments.size === 0 || !this.hotelId) return;

        const selectedTherapistId = this.assignmentForm.get('selectedTherapistId')?.value;
        const isManager = this.authService.hasAnyRole(['Spa Manager', 'Hotel Manager', 'Tenant Admin', 'System Administrator']);

        if (isManager && !selectedTherapistId) {
            // Show validation message - therapist selection required for managers
            alert('Please select a therapist to assign appointments');
            return;
        }

        this.spaFacade.assignAppointments(
            this.hotelId,
            Array.from(this.selectedAppointments),
            selectedTherapistId || undefined
        );

        // Reload available appointments after assignment
        setTimeout(() => {
            this.loadAvailableAppointments();
            this.selectedAppointments.clear();
            this.assignmentForm.patchValue({ selectedTherapistId: null });
            this.cdr.markForCheck();
        }, 1000);
    }

    loadAvailableAppointments(): void {
        if (!this.hotelId) return;
        this.store.dispatch(SpaActions.loadAvailableAppointments({ hotelId: this.hotelId }));
    }

    viewAppointmentDetails(appointment: AppointmentResponse): void {
        this.dialog.open(AppointmentDetailsDialogComponent, {
            width: '600px',
            data: { appointment },
        });
    }

    ngOnDestroy(): void {
        this.destroy$.next();
        this.destroy$.complete();
    }
}
