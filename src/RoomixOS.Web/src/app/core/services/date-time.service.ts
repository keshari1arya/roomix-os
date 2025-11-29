import { Injectable, inject } from '@angular/core';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';
import { map, shareReplay, startWith } from 'rxjs/operators';
import { toZonedTime, fromZonedTime, formatInTimeZone } from 'date-fns-tz';
import { format } from 'date-fns';
import { AppState } from '../../store/app.state';
import * as AppSelectors from '../../store/app.selectors';

/**
 * Service for handling date/time conversions and formatting in hotel timezone.
 * All conversions assume UTC input (from server) and hotel timezone output (for display).
 */
@Injectable({
    providedIn: 'root'
})
export class DateTimeService {
    private store = inject(Store<AppState>);

    // Cache hotel timezone Observable
    private hotelTimezone$ = this.store.select(AppSelectors.selectCurrentHotel).pipe(
        map(hotel => hotel?.timeZone || null),
        startWith(null), // Start with null to avoid undefined on first subscription
        shareReplay(1) // Share with multiple subscribers
    );

    /**
     * Get the current hotel's timezone as an Observable.
     * Returns null if no hotel is selected.
     */
    getHotelTimezone(): Observable<string | null> {
        return this.hotelTimezone$;
    }

    /**
     * Get the current hotel's timezone synchronously (requires hotel to be in store).
     * Falls back to browser timezone if hotel timezone is unavailable.
     */
    private getHotelTimezoneSync(): string {
        // Try to get from store synchronously
        let hotelTimezone: string | null = null;
        this.store.select(AppSelectors.selectCurrentHotel).pipe(
            map(hotel => hotel?.timeZone || null),
            startWith(null)
        ).subscribe(tz => hotelTimezone = tz).unsubscribe();

        // Fallback to browser timezone if hotel timezone unavailable
        if (!hotelTimezone) {
            try {
                return Intl.DateTimeFormat().resolvedOptions().timeZone;
            } catch {
                return 'UTC';
            }
        }

        return hotelTimezone;
    }

    /**
     * Convert UTC Date to hotel timezone Date object.
     * @param utcDate UTC date string or Date object
     * @returns Observable of Date object in hotel timezone
     */
    toHotelTimezone(utcDate: string | Date): Observable<Date> {
        const date = typeof utcDate === 'string' ? new Date(utcDate) : utcDate;
        return this.hotelTimezone$.pipe(
            map(timezone => {
                if (!timezone) {
                    // Fallback to browser timezone
                    try {
                        const browserTz = Intl.DateTimeFormat().resolvedOptions().timeZone;
                        return toZonedTime(date, browserTz);
                    } catch {
                        return date; // Return as-is if conversion fails
                    }
                }
                return toZonedTime(date, timezone);
            })
        );
    }

    /**
     * Format date in hotel timezone.
     * @param utcDate UTC date string or Date object
     * @param formatString Format string (default: 'MMM dd, yyyy')
     * @returns Observable of formatted date string
     */
    formatDate(utcDate: string | Date, formatString: string = 'MMM dd, yyyy'): Observable<string> {
        const date = typeof utcDate === 'string' ? new Date(utcDate) : utcDate;
        return this.hotelTimezone$.pipe(
            map(timezone => {
                if (!timezone) {
                    // Fallback to browser timezone formatting
                    try {
                        const browserTz = Intl.DateTimeFormat().resolvedOptions().timeZone;
                        return formatInTimeZone(date, browserTz, formatString);
                    } catch {
                        return format(date, formatString);
                    }
                }
                return formatInTimeZone(date, timezone, formatString);
            })
        );
    }

    /**
     * Format time in hotel timezone.
     * @param utcDate UTC date string or Date object
     * @param formatString Format string (default: 'hh:mm a')
     * @returns Observable of formatted time string
     */
    formatTime(utcDate: string | Date, formatString: string = 'hh:mm a'): Observable<string> {
        const date = typeof utcDate === 'string' ? new Date(utcDate) : utcDate;
        return this.hotelTimezone$.pipe(
            map(timezone => {
                if (!timezone) {
                    // Fallback to browser timezone formatting
                    try {
                        const browserTz = Intl.DateTimeFormat().resolvedOptions().timeZone;
                        return formatInTimeZone(date, browserTz, formatString);
                    } catch {
                        return format(date, formatString);
                    }
                }
                return formatInTimeZone(date, timezone, formatString);
            })
        );
    }

    /**
     * Format date and time in hotel timezone.
     * @param utcDate UTC date string or Date object
     * @param formatString Format string (default: 'MMM dd, yyyy hh:mm a')
     * @returns Observable of formatted date-time string
     */
    formatDateTime(utcDate: string | Date, formatString: string = 'MMM dd, yyyy hh:mm a'): Observable<string> {
        const date = typeof utcDate === 'string' ? new Date(utcDate) : utcDate;
        return this.hotelTimezone$.pipe(
            map(timezone => {
                if (!timezone) {
                    // Fallback to browser timezone formatting
                    try {
                        const browserTz = Intl.DateTimeFormat().resolvedOptions().timeZone;
                        return formatInTimeZone(date, browserTz, formatString);
                    } catch {
                        return format(date, formatString);
                    }
                }
                return formatInTimeZone(date, timezone, formatString);
            })
        );
    }

    /**
     * Format time range (start to end) in hotel timezone.
     * @param startUtc UTC start date string or Date object
     * @param endUtc UTC end date string or Date object
     * @returns Observable of formatted time range string (e.g., "03:00 PM - 04:00 PM")
     */
    formatTimeRange(startUtc: string | Date, endUtc: string | Date): Observable<string> {
        const startDate = typeof startUtc === 'string' ? new Date(startUtc) : startUtc;
        const endDate = typeof endUtc === 'string' ? new Date(endUtc) : endUtc;

        return this.hotelTimezone$.pipe(
            map(timezone => {
                const timeFormat = 'hh:mm a';
                let startFormatted: string;
                let endFormatted: string;

                if (!timezone) {
                    // Fallback to browser timezone formatting
                    try {
                        const browserTz = Intl.DateTimeFormat().resolvedOptions().timeZone;
                        startFormatted = formatInTimeZone(startDate, browserTz, timeFormat);
                        endFormatted = formatInTimeZone(endDate, browserTz, timeFormat);
                    } catch {
                        startFormatted = format(startDate, timeFormat);
                        endFormatted = format(endDate, timeFormat);
                    }
                } else {
                    startFormatted = formatInTimeZone(startDate, timezone, timeFormat);
                    endFormatted = formatInTimeZone(endDate, timezone, timeFormat);
                }

                return `${startFormatted} - ${endFormatted}`;
            })
        );
    }

    /**
     * Convert hotel timezone date and time to UTC for server submission.
     * @param hotelDate Date object in hotel timezone (from date picker)
     * @param hotelTime Time string in HH:mm format (from time picker)
     * @param timezone Optional timezone (uses current hotel timezone if not provided)
     * @returns ISO string for server (UTC)
     */
    toUtcForServer(hotelDate: Date, hotelTime: string, timezone?: string): string {
        // Parse time
        const [hours, minutes] = hotelTime.split(':').map(Number);

        // Create date with time in hotel timezone
        const hotelDateTime = new Date(hotelDate);
        hotelDateTime.setHours(hours, minutes || 0, 0, 0);

        // Get timezone (use provided, hotel, or browser fallback)
        const tz = timezone || this.getHotelTimezoneSync();

        // Convert hotel timezone → UTC
        const utcDate = fromZonedTime(hotelDateTime, tz);

        return utcDate.toISOString();
    }

    /**
     * Combine date picker value and time picker value in hotel timezone, then convert to UTC.
     * @param date Date from date picker
     * @param time Time string in HH:mm format
     * @returns ISO string for server (UTC)
     */
    combineDateAndTime(date: Date | string | null, time: string): string {
        if (!date || !time) {
            throw new Error('Date and time are required');
        }

        const dateObj = typeof date === 'string' ? new Date(date) : date;
        const tz = this.getHotelTimezoneSync();

        // Parse time
        const [hours, minutes] = time.split(':').map(Number);

        // Create date with time in hotel timezone
        const hotelDateTime = new Date(dateObj);
        hotelDateTime.setHours(hours, minutes || 0, 0, 0);

        // Convert hotel timezone → UTC
        const utcDate = fromZonedTime(hotelDateTime, tz);

        return utcDate.toISOString();
    }

    /**
     * Convert date-only field (midnight in hotel timezone) to UTC midnight for server.
     * @param hotelDate Date object (date picker value)
     * @param timezone Optional timezone (uses current hotel timezone if not provided)
     * @returns ISO string for server (UTC midnight of the date in hotel timezone)
     */
    toUtcMidnightForServer(hotelDate: Date | string | null, timezone?: string): string {
        if (!hotelDate) {
            throw new Error('Date is required');
        }

        const dateObj = typeof hotelDate === 'string' ? new Date(hotelDate) : hotelDate;
        const tz = timezone || this.getHotelTimezoneSync();

        // Set to midnight in hotel timezone
        const hotelMidnight = new Date(dateObj);
        hotelMidnight.setHours(0, 0, 0, 0);

        // Convert hotel timezone midnight → UTC
        const utcMidnight = fromZonedTime(hotelMidnight, tz);

        return utcMidnight.toISOString();
    }

    /**
     * Extract date and time components from UTC ISO string for display in hotel timezone.
     * Used for populating date and time pickers from server response.
     * @param utcIsoString UTC ISO string from server
     * @returns Observable of { date: Date, time: string } in hotel timezone
     */
    splitUtcToHotelDateTime(utcIsoString: string): Observable<{ date: Date; time: string }> {
        const utcDate = new Date(utcIsoString);

        return this.hotelTimezone$.pipe(
            map(timezone => {
                const tz = timezone || this.getHotelTimezoneSync();

                // Convert UTC → Hotel timezone
                const hotelDate = toZonedTime(utcDate, tz);

                // Extract time components
                const hours = hotelDate.getHours().toString().padStart(2, '0');
                const minutes = hotelDate.getMinutes().toString().padStart(2, '0');

                return {
                    date: hotelDate,
                    time: `${hours}:${minutes}`
                };
            })
        );
    }

    /**
     * Synchronous format method for use in pipes and simple formatting.
     * Formats a UTC date/time in the hotel's timezone.
     * @param utcDate UTC date string or Date object
     * @param formatString Format string (e.g., 'MMM dd, yyyy', 'h:mm a')
     * @returns Formatted string in hotel timezone
     */
    format(utcDate: string | Date, formatString: string): string {
        const date = typeof utcDate === 'string' ? new Date(utcDate) : utcDate;
        const tz = this.getHotelTimezoneSync();

        try {
            return formatInTimeZone(date, tz, formatString);
        } catch {
            // Fallback to basic formatting if timezone conversion fails
            return format(date, formatString);
        }
    }
}

