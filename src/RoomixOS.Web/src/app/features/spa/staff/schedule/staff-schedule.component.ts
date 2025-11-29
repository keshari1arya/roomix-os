import { ChangeDetectionStrategy, Component, inject, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Store } from '@ngrx/store';
import { MatDialog } from '@angular/material/dialog';
import { Observable, Subject } from 'rxjs';
import { takeUntil, map, filter } from 'rxjs/operators';
import { MaterialModule } from '../../../../material.module';
import { IconModule } from '../../../../icon/icon.module';
import { TablerIconsModule } from 'angular-tabler-icons';
import { TranslateModule } from '@ngx-translate/core';
import { AppState } from '../../../../store/app.state';
import { selectCurrentHotelId } from '../../../../store/app.selectors';
import * as SpaSelectors from '../../store/spa.selectors';
import * as SpaActions from '../../store/spa.actions';
import { AppointmentResponse } from '../../store/spa.models';
import { AppointmentStatus } from '../../../../api-client/models/appointment-status';
import { AppointmentDetailsDialogComponent } from '../../components/appointment-details-dialog/appointment-details-dialog.component';
import { SpaStatusService } from '../../services/spa-status.service';
import { HotelTimePipe } from '../../../../pipe/hotel-time.pipe';
import { HotelDatePipe } from '../../../../pipe/hotel-date.pipe';

interface CalendarDay {
  date: Date;
  appointments: AppointmentResponse[];
  isToday: boolean;
  isCurrentMonth: boolean;
}

@Component({
  selector: 'app-spa-staff-schedule',
  standalone: true,
  imports: [
    CommonModule,
    MaterialModule,
    IconModule,
    TablerIconsModule,
    TranslateModule,
    HotelTimePipe
  ],
  templateUrl: './staff-schedule.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StaffScheduleComponent implements OnInit, OnDestroy {
  private store = inject(Store<AppState>);
  private dialog = inject(MatDialog);
  private spaStatusService = inject(SpaStatusService);
  private hotelDatePipe = inject(HotelDatePipe);
  private destroy$ = new Subject<void>();

  myAppointments$: Observable<AppointmentResponse[]> = this.store.select(SpaSelectors.selectMyAppointments);
  loading$: Observable<boolean> = this.store.select(SpaSelectors.selectLoading);
  hotelId$: Observable<string | null> = this.store.select(selectCurrentHotelId);
  hotelId: string | null = null;

  currentDate = new Date();
  selectedDate = new Date();
  viewMode: 'week' | 'month' = 'week';
  calendarDays: CalendarDay[] = [];
  weekDays = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'];
  appointmentsMap: Map<string, AppointmentResponse[]> = new Map();

  ngOnInit(): void {
    // Get hotelId first
    this.hotelId$.pipe(
      filter(id => !!id),
      takeUntil(this.destroy$)
    ).subscribe(hotelId => {
      this.hotelId = hotelId;
      if (hotelId) {
        const today = new Date();
        this.loadMyAppointments(today);
      }
    });

    this.myAppointments$.pipe(takeUntil(this.destroy$)).subscribe(appointments => {
      this.buildAppointmentsMap(appointments);
      this.updateCalendar();
    });

    this.updateCalendar();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadMyAppointments(date: Date): void {
    if (!this.hotelId) return;

    const dateFrom = new Date(date);
    dateFrom.setDate(dateFrom.getDate() - 7); // Load 7 days before
    const dateTo = new Date(date);
    dateTo.setDate(dateTo.getDate() + 7); // Load 7 days after

    this.store.dispatch(SpaActions.loadMyAppointments({
      hotelId: this.hotelId,
      dateFrom: dateFrom.toISOString(),
      dateTo: dateTo.toISOString(),
    }));
  }

  buildAppointmentsMap(appointments: AppointmentResponse[]): void {
    this.appointmentsMap.clear();
    appointments.forEach(apt => {
      if (apt.startUtc) {
        const dateKey = new Date(apt.startUtc).toDateString();
        if (!this.appointmentsMap.has(dateKey)) {
          this.appointmentsMap.set(dateKey, []);
        }
        this.appointmentsMap.get(dateKey)!.push(apt);
      }
    });
  }

  updateCalendar(): void {
    this.calendarDays = this.viewMode === 'week' ? this.buildWeekView() : this.buildMonthView();
  }

  buildWeekView(): CalendarDay[] {
    const startOfWeek = new Date(this.selectedDate);
    const day = startOfWeek.getDay();
    startOfWeek.setDate(startOfWeek.getDate() - day);

    const days: CalendarDay[] = [];
    for (let i = 0; i < 7; i++) {
      const date = new Date(startOfWeek);
      date.setDate(date.getDate() + i);
      const dateKey = date.toDateString();
      days.push({
        date,
        appointments: this.appointmentsMap.get(dateKey) || [],
        isToday: this.isToday(date),
        isCurrentMonth: true,
      });
    }
    return days;
  }

  buildMonthView(): CalendarDay[] {
    const year = this.selectedDate.getFullYear();
    const month = this.selectedDate.getMonth();
    const firstDay = new Date(year, month, 1);
    const lastDay = new Date(year, month + 1, 0);
    const startDate = new Date(firstDay);
    startDate.setDate(startDate.getDate() - firstDay.getDay());

    const days: CalendarDay[] = [];
    const endDate = new Date(lastDay);
    endDate.setDate(endDate.getDate() + (6 - lastDay.getDay()));

    for (let d = new Date(startDate); d <= endDate; d.setDate(d.getDate() + 1)) {
      const dateKey = new Date(d).toDateString();
      days.push({
        date: new Date(d),
        appointments: this.appointmentsMap.get(dateKey) || [],
        isToday: this.isToday(d),
        isCurrentMonth: d.getMonth() === month,
      });
    }
    return days;
  }

  isToday(date: Date): boolean {
    const today = new Date();
    return date.toDateString() === today.toDateString();
  }

  previousPeriod(): void {
    if (this.viewMode === 'week') {
      this.selectedDate.setDate(this.selectedDate.getDate() - 7);
    } else {
      this.selectedDate.setMonth(this.selectedDate.getMonth() - 1);
    }
    this.loadMyAppointments(this.selectedDate);
    this.updateCalendar();
  }

  nextPeriod(): void {
    if (this.viewMode === 'week') {
      this.selectedDate.setDate(this.selectedDate.getDate() + 7);
    } else {
      this.selectedDate.setMonth(this.selectedDate.getMonth() + 1);
    }
    this.loadMyAppointments(this.selectedDate);
    this.updateCalendar();
  }

  today(): void {
    this.selectedDate = new Date();
    this.loadMyAppointments(this.selectedDate);
    this.updateCalendar();
  }

  setViewMode(mode: 'week' | 'month'): void {
    this.viewMode = mode;
    this.updateCalendar();
  }

  openAppointmentDetails(appointment: AppointmentResponse): void {
    this.dialog.open(AppointmentDetailsDialogComponent, {
      width: '600px',
      data: { appointment },
    });
  }

  getHourSlots(): number[] {
    return Array.from({ length: 24 }, (_, i) => i);
  }

  getAppointmentsForHour(date: Date, hour: number): AppointmentResponse[] {
    const dateKey = date.toDateString();
    const appointments = this.appointmentsMap.get(dateKey) || [];
    return appointments.filter(apt => {
      if (!apt.startUtc) return false;
      const aptDate = new Date(apt.startUtc);
      return aptDate.getHours() === hour || (aptDate.getHours() < hour && apt.endUtc && new Date(apt.endUtc).getHours() > hour);
    });
  }

  getStatusColor(status: number | undefined): string {
    // Note: This component uses hex colors for styling, so we'll use a simple mapping
    // The service provides Material color names, but this component needs hex values
    if (!status && status !== 0) return '#9e9e9e';
    const statusEnum = status as AppointmentStatus;
    const statusString = this.spaStatusService.getStatusString(statusEnum);
    // Map status strings to hex colors (matching the original implementation)
    const colorMap: { [key: string]: string } = {
      'Pending': '#2196f3', // blue
      'Confirmed': '#4caf50', // green
      'In Progress': '#ff9800', // orange
      'Completed': '#2196f3', // blue
      'Cancelled': '#f44336', // red
    };
    return colorMap[statusString] || '#9e9e9e';
  }

  getMonthYearLabel(): string {
    return this.selectedDate.toLocaleDateString('en-US', { month: 'long', year: 'numeric' });
  }

  getWeekLabel(): string {
    const start = this.calendarDays[0];
    const end = this.calendarDays[this.calendarDays.length - 1];
    if (start && end) {
      const startFormatted = this.hotelDatePipe.transform(start.date.toISOString());
      const endFormatted = this.hotelDatePipe.transform(end.date.toISOString());
      return `${startFormatted} - ${endFormatted}`;
    }
    return '';
  }
}
