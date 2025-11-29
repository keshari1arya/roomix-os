import { Pipe, PipeTransform } from '@angular/core';
import { DateTimeService } from '../core/services/date-time.service';

/**
 * Formats a UTC date/time to hotel's local date.
 * Usage: {{ utcDate | hotelDate }} or {{ utcDate | hotelDate:'EEEE, MMMM dd, yyyy' }}
 */
@Pipe({
    name: 'hotelDate',
    standalone: true
})
export class HotelDatePipe implements PipeTransform {
    constructor(private dateTimeService: DateTimeService) {}

    transform(value: string | Date | null | undefined, format: string = 'MMM dd, yyyy'): string {
        if (!value) return 'N/A';
        return this.dateTimeService.format(value, format);
    }
}
