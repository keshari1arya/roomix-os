import { Component, OnInit, ChangeDetectionStrategy, OnDestroy, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDialog } from '@angular/material/dialog';
import { MatPaginator, MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { IconModule } from "src/app/icon/icon.module";
import { MaterialModule } from "src/app/material.module";
import { Store } from '@ngrx/store';
import { Observable, Subject, takeUntil, map, startWith } from 'rxjs';
import { RoleSummaryResponse } from 'src/app/api-client/models';
import * as RoleActions from '../../store/role.actions';
import * as RoleSelectors from '../../store/role.selectors';
import { Router } from '@angular/router';
import { CreateRoleDialogComponent } from '../create-role-dialog/create-role-dialog.component';

@Component({
  selector: 'app-role-list',
  standalone: true,
  imports: [
    CommonModule,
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
    IconModule,
    MaterialModule
  ],
  templateUrl: './role-list.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RoleListComponent implements OnInit, OnDestroy {
  
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  
  // Observable properties
  allRoles$: Observable<RoleSummaryResponse[]>;
  paginatedRoles$: Observable<RoleSummaryResponse[]>;
  loading$: Observable<boolean>;
  error$: Observable<string | null>;

  // Table configuration
  displayedColumns: string[] = [
    'name',
    'permissions',
    'status',
    'createdAt'
  ];

  // Pagination properties
  pageSize = 10;
  pageIndex = 0;
  totalRoles = 0;
  
  // Search properties
  searchTerm = '';
  filteredRoles$: Observable<RoleSummaryResponse[]>;

  private destroy$ = new Subject<void>();

  constructor(
    private store: Store, 
    private router: Router,
    private dialog: MatDialog
  ) {
    this.allRoles$ = this.store.select(RoleSelectors.selectRoles);
    this.loading$ = this.store.select(RoleSelectors.selectRolesLoading);
    this.error$ = this.store.select(RoleSelectors.selectRolesError);
    
    // Set up filtered roles observable
    this.filteredRoles$ = this.allRoles$.pipe(
      map(roles => this.filterRoles(roles, this.searchTerm))
    );
    
    // Set up paginated roles observable
    this.paginatedRoles$ = this.filteredRoles$.pipe(
      map(roles => {
        this.totalRoles = roles.length;
        const startIndex = this.pageIndex * this.pageSize;
        const endIndex = startIndex + this.pageSize;
        return roles.slice(startIndex, endIndex);
      })
    );
  }

  ngOnInit(): void {
    // Load roles when component initializes with higher page size to show all roles
    this.store.dispatch(RoleActions.loadRoles());
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  applyFilter(filterValue: string): void {
    this.searchTerm = filterValue.toLowerCase().trim();
    this.pageIndex = 0; // Reset to first page when filtering
    
    // Update filtered roles observable
    this.filteredRoles$ = this.allRoles$.pipe(
      map(roles => this.filterRoles(roles, this.searchTerm))
    );
    
    // Update paginated roles observable
    this.paginatedRoles$ = this.filteredRoles$.pipe(
      map(roles => {
        this.totalRoles = roles.length;
        const startIndex = this.pageIndex * this.pageSize;
        const endIndex = startIndex + this.pageSize;
        return roles.slice(startIndex, endIndex);
      })
    );
  }

  clearFilters(): void {
    this.searchTerm = '';
    this.pageIndex = 0;
    
    // Reset filtered roles observable
    this.filteredRoles$ = this.allRoles$.pipe(
      map(roles => this.filterRoles(roles, this.searchTerm))
    );
    
    // Reset paginated roles observable
    this.paginatedRoles$ = this.filteredRoles$.pipe(
      map(roles => {
        this.totalRoles = roles.length;
        const startIndex = this.pageIndex * this.pageSize;
        const endIndex = startIndex + this.pageSize;
        return roles.slice(startIndex, endIndex);
      })
    );
  }

  refreshRoles(): void {
    this.store.dispatch(RoleActions.loadRoles());
  }

  private filterRoles(roles: RoleSummaryResponse[], searchTerm: string): RoleSummaryResponse[] {
    if (!searchTerm) {
      return roles;
    }

    return roles.filter(role => {
      // Search in role name
      const nameMatch = role.name?.toLowerCase().includes(searchTerm) || false;
      
      // Search in description
      const descriptionMatch = role.description?.toLowerCase().includes(searchTerm) || false;
      
      // Search in status
      const statusMatch = (role.isActive ? 'active' : 'inactive').includes(searchTerm);
      
      // Note: RoleSummaryResponse doesn't have permissions, only permissionCount
      // Permission search is not available with summary data
      
      // Search in created date (formatted)
      const createdDateMatch = this.formatDate(new Date(role.createdAt || '')).toLowerCase().includes(searchTerm);
      
      return nameMatch || descriptionMatch || statusMatch || createdDateMatch;
    });
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    
    // Update paginated roles with current filtered results
    this.paginatedRoles$ = this.filteredRoles$.pipe(
      map(roles => {
        this.totalRoles = roles.length;
        const startIndex = this.pageIndex * this.pageSize;
        const endIndex = startIndex + this.pageSize;
        return roles.slice(startIndex, endIndex);
      })
    );
  }

  openCreateDialog(): void {
    const dialogRef = this.dialog.open(CreateRoleDialogComponent, {
      width: '800px',
      maxWidth: '90vw',
      maxHeight: '90vh',
      disableClose: true,
      autoFocus: false
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        // Refresh roles list after successful creation with higher page size
        this.store.dispatch(RoleActions.loadRoles());
      }
    });
  }

  openEditDialog(role: RoleSummaryResponse): void {
    alert('Edit dialog not implemented yet');
  }

  openDeleteDialog(role: RoleSummaryResponse): void {
    if (confirm(`Are you sure you want to delete the role "${role.name}"?`)) {
    }
  }

  toggleRoleStatus(role: RoleSummaryResponse): void {
    role.isActive = !role.isActive;
  }

  onViewDetails(role: RoleSummaryResponse): void {
    this.router.navigate(['/roles/info', role.id]);
  }

  // Removed pagination - no longer needed

  formatDate(date: Date): string {
    return new Date(date).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'short',
      day: 'numeric'
    });
  }
}