import { Pipe, PipeTransform } from '@angular/core';
import { DateTimeService } from '../core/services/date-time.service';

/**
 * Formats a UTC date/time to hotel's local date and time.
 * Usage: {{ utcDate | hotelDateTime }} or {{ utcDate | hotelDateTime:'MMM dd, yyyy hh:mm a' }}
 */
@Pipe({
    name: 'hotelDateTime',
    standalone: true
})
export class HotelDateTimePipe implements PipeTransform {
    constructor(private dateTimeService: DateTimeService) {}

    transform(value: string | Date | null | undefined, format: string = 'MMM dd, yyyy h:mm a'): string {
        if (!value) return 'N/A';
        return this.dateTimeService.format(value, format);
    }
}
