import { ChangeDetectionStrategy, Component, OnInit, AfterViewInit, OnDestroy, ViewChild, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Store } from '@ngrx/store';
import { SpaFacade } from '../../shared/facades/spa.facade';
import { TherapistResponse } from '../../store/spa.models';
import { BehaviorSubject, combineLatest, Observable } from 'rxjs';
import { map, filter, takeUntil, take } from 'rxjs/operators';
import { Subject } from 'rxjs';
import { MatDialog } from '@angular/material/dialog';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { NotificationService } from '../../../../core/services/notification.service';
import { TherapistEditDialogComponent, TherapistEditData } from './therapist-edit-dialog/therapist-edit-dialog.component';
import { AppState } from '../../../../store/app.state';
import { selectCurrentHotelId, selectHasHotels } from '../../../../store/app.selectors';
import { AddTherapistInfoDialogComponent } from './add-therapist/add-therapist-info-dialog.component';
import { MaterialModule } from '../../../../material.module';
import { IconModule } from '../../../../icon/icon.module';
import { NoHotelComponent } from '../../../../shared/components/no-hotel/no-hotel.component';

@Component({
  selector: 'app-spa-admin-therapists',
  standalone: true,
  imports: [CommonModule, FormsModule, MaterialModule, IconModule, MatTableModule, MatPaginatorModule, MatSortModule, NoHotelComponent],
  templateUrl: './therapists.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TherapistsComponent implements OnInit, AfterViewInit, OnDestroy {
  private store = inject(Store<AppState>);
  private facade = inject(SpaFacade);
  private dialog = inject(MatDialog);
  notifications = inject(NotificationService);
  private destroy$ = new Subject<void>();

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  private search$ = new BehaviorSubject<string>('');
  private sortKey$ = new BehaviorSubject<'fullName' | 'gender'>('fullName');
  private sortDir$ = new BehaviorSubject<'asc' | 'desc'>('asc');
  hotelId$: Observable<string | null> = this.store.select(selectCurrentHotelId);
  hasHotels$ = this.store.select(selectHasHotels);

  dataSource = new MatTableDataSource<TherapistResponse>([]);
  displayedColumns: string[] = ['fullName', 'gender', 'specializations', 'actions'];

  vm$ = combineLatest([
    this.facade.therapists$,
    this.search$,
    this.sortKey$,
    this.sortDir$
  ]).pipe(
    map(([therapists, search, sortKey, sortDir]) => {
      const term = (search || '').toLowerCase();
      let list = (therapists || []).filter(t =>
        !term || t.fullName?.toLowerCase().includes(term)
      );
      list = list.sort((a, b) => {
        const dir = sortDir === 'asc' ? 1 : -1;
        const av = sortKey === 'fullName' ? a.fullName : (a.gender as any);
        const bv = sortKey === 'fullName' ? b.fullName : (b.gender as any);
        return (av < bv ? -1 : av > bv ? 1 : 0) * dir;
      });
      return { list };
    })
  );

  loading$ = this.facade.loading$;
  error$ = this.facade.error$;

  ngOnInit(): void {
    // Get hotelId and load therapists
    this.hotelId$.pipe(
      filter(id => !!id),
      takeUntil(this.destroy$)
    ).subscribe(hotelId => {
      if (hotelId) {
        this.refresh(hotelId);
      }
    });

    // Update dataSource when vm$ changes
    this.vm$.pipe(
      takeUntil(this.destroy$)
    ).subscribe(vm => {
      this.dataSource.data = vm.list;
    });
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  refresh(hotelId?: string | null): void {
    if (hotelId) {
      this.facade.loadTherapists(hotelId);
    } else {
      this.hotelId$.pipe(
        filter(id => !!id),
        take(1)
      ).subscribe(id => {
        if (id) {
          this.facade.loadTherapists(id);
        }
      });
    }
  }

  onSearch(value: string) { this.search$.next(value); }
  setSort(key: 'fullName' | 'gender') { this.sortKey$.next(key); }
  toggleSortDir() { this.sortDir$.next(this.sortDir$.value === 'asc' ? 'desc' : 'asc'); }

  trackById(index: number, item: TherapistResponse) { return item.id; }

  openCreateDialog(): void {
    // Show info dialog to navigate to user management or add user with role
    const dialogRef = this.dialog.open(AddTherapistInfoDialogComponent, {
      width: '500px'
    });

    dialogRef.afterClosed().subscribe(() => {
      // Refresh therapists list after returning from user management
      this.hotelId$.pipe(
        filter(id => !!id),
        take(1)
      ).subscribe(hotelId => {
        if (hotelId) {
          this.refresh(hotelId);
        }
      });
    });
  }

  openEditDialog(item: TherapistResponse): void {
    this.hotelId$.pipe(
      filter(id => !!id),
      take(1)
    ).subscribe(hotelId => {
      const data: TherapistEditData = {
        therapist: item,
        hotelId: hotelId!
      };
      const dialogRef = this.dialog.open(TherapistEditDialogComponent, {
        data,
        width: '600px',
        maxHeight: '90vh'
      });

      dialogRef.afterClosed().subscribe(result => {
        if (result) {
          setTimeout(() => this.refresh(hotelId!), 500);
        }
      });
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
