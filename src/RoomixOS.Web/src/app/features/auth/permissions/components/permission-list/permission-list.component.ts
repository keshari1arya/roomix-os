import { Component, OnInit, ChangeDetectionStrategy, OnDestroy, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatPaginator, MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { IconModule } from "src/app/icon/icon.module";
import { MaterialModule } from "src/app/material.module";
import { Store } from '@ngrx/store';
import { Observable, Subject, takeUntil, map, combineLatest, BehaviorSubject } from 'rxjs';
import { PermissionSummaryResponse } from 'src/app/api-client/models';
import * as PermissionsActions from '../../store/permissions.actions';
import * as PermissionsSelectors from '../../store/permissions.selectors';
import { CreatePermissionDialogComponent } from '../create-permission-dialog/create-permission-dialog.component';
import { UpdatePermissionDialogComponent } from '../update-permission-dialog/update-permission-dialog.component';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-permission-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatCardModule,
    MatChipsModule,
    MatTooltipModule,
    MatFormFieldModule,
    MatInputModule,
    MatPaginatorModule,
    MatDialogModule,
    IconModule,
    MaterialModule
  ],
  templateUrl: './permission-list.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PermissionListComponent implements OnInit, OnDestroy {
  
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  
  // Observable properties
  allPermissions$: Observable<PermissionSummaryResponse[]>;
  filteredPermissions$: Observable<PermissionSummaryResponse[]>;
  paginatedPermissions$: Observable<PermissionSummaryResponse[]>;
  loading$: Observable<boolean>;
  error$: Observable<string | null>;
  totalCount$: Observable<number>;

  // Table configuration
  displayedColumns: string[] = [
    'name',
    'resource',
    'action',
    'description',
    'actions'
  ];

  // Pagination properties
  pageSize = 10;
  pageIndex = 0;
  totalPermissions = 0;
  
  // Search properties - using BehaviorSubjects for reactivity
  private searchTerm$ = new BehaviorSubject<string>('');
  private resourceFilter$ = new BehaviorSubject<string>('');
  private actionFilter$ = new BehaviorSubject<string>('');
  private pageIndex$ = new BehaviorSubject<number>(0);
  private pageSize$ = new BehaviorSubject<number>(10);

  // Public getters/setters for template binding
  get searchTerm(): string { return this.searchTerm$.value; }
  set searchTerm(value: string) { this.searchTerm$.next(value); }
  
  get resourceFilter(): string { return this.resourceFilter$.value; }
  set resourceFilter(value: string) { this.resourceFilter$.next(value); }
  
  get actionFilter(): string { return this.actionFilter$.value; }
  set actionFilter(value: string) { this.actionFilter$.next(value); }

  private destroy$ = new Subject<void>();

  constructor(
    private store: Store, 
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {
    this.allPermissions$ = this.store.select(PermissionsSelectors.selectPermissions);
    this.loading$ = this.store.select(PermissionsSelectors.selectPermissionsLoading);
    this.error$ = this.store.select(PermissionsSelectors.selectPermissionsError);
    this.totalCount$ = this.store.select(PermissionsSelectors.selectPermissionsTotalCount);

    // Client-side filtering and pagination
    this.filteredPermissions$ = combineLatest([
      this.allPermissions$,
      this.searchTerm$,
      this.resourceFilter$,
      this.actionFilter$
    ]).pipe(
      map(([permissions, searchTerm, resourceFilter, actionFilter]) => {
        let filtered = [...permissions];
        
        if (searchTerm) {
          const search = searchTerm.toLowerCase();
          filtered = filtered.filter(p => 
            p.name?.toLowerCase().includes(search) ||
            p.description?.toLowerCase().includes(search) ||
            p.resource?.toLowerCase().includes(search) ||
            p.action?.toLowerCase().includes(search)
          );
        }
        
        if (resourceFilter) {
          filtered = filtered.filter(p => 
            p.resource?.toLowerCase() === resourceFilter.toLowerCase()
          );
        }
        
        if (actionFilter) {
          filtered = filtered.filter(p => 
            p.action?.toLowerCase() === actionFilter.toLowerCase()
          );
        }
        
        return filtered.sort((a, b) => {
          const resourceCompare = (a.resource || '').localeCompare(b.resource || '');
          return resourceCompare !== 0 ? resourceCompare : (a.action || '').localeCompare(b.action || '');
        });
      })
    );

    // Client-side pagination
    this.paginatedPermissions$ = combineLatest([
      this.filteredPermissions$,
      this.pageIndex$,
      this.pageSize$
    ]).pipe(
      map(([filtered, pageIndex, pageSize]) => {
        this.totalPermissions = filtered.length;
        const start = pageIndex * pageSize;
        const end = start + pageSize;
        return filtered.slice(start, end);
      })
    );
  }

  ngOnInit(): void {
    this.loadPermissions();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadPermissions(): void {
    this.store.dispatch(PermissionsActions.loadPermissions());
  }

  applyFilter(): void {
    this.pageIndex$.next(0);
    this.pageIndex = 0;
  }

  clearFilters(): void {
    this.searchTerm$.next('');
    this.resourceFilter$.next('');
    this.actionFilter$.next('');
    this.pageIndex$.next(0);
    this.pageIndex = 0;
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex$.next(event.pageIndex);
    this.pageSize$.next(event.pageSize);
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
  }

  openCreateDialog(): void {
    const dialogRef = this.dialog.open(CreatePermissionDialogComponent, {
      width: '600px',
      maxWidth: '90vw',
      disableClose: true,
      autoFocus: false
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.loadPermissions();
      }
    });
  }

  openEditDialog(permission: PermissionSummaryResponse): void {
    const dialogRef = this.dialog.open(UpdatePermissionDialogComponent, {
      width: '600px',
      maxWidth: '90vw',
      disableClose: true,
      autoFocus: false,
      data: { permission }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.loadPermissions();
      }
    });
  }

  deletePermission(permission: PermissionSummaryResponse): void {
    if (confirm(`Are you sure you want to delete the permission "${permission.name}"?`)) {
      this.store.dispatch(PermissionsActions.deletePermission({ id: permission.id }));
      
      // Subscribe to delete success/failure
      this.store.select(PermissionsSelectors.selectDeletingPermission)
        .pipe(takeUntil(this.destroy$))
        .subscribe(deleting => {
          if (!deleting) {
            // Check if there's an error
            this.store.select(PermissionsSelectors.selectDeletePermissionError)
              .pipe(takeUntil(this.destroy$))
              .subscribe(error => {
                if (!error) {
                  // Success - reload permissions
                  this.loadPermissions();
                }
              });
          }
        });
    }
  }

  formatDate(date: string | Date): string {
    if (!date) return '';
    return new Date(date).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'short',
      day: 'numeric'
    });
  }

  getPermissionString(permission: PermissionSummaryResponse): string {
    return `${permission.resource}.${permission.action}`;
  }
}

