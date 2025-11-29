import { Pipe, PipeTransform } from '@angular/core';
import { DateTimeService } from '../core/services/date-time.service';

/**
 * Formats a UTC date/time to hotel's local time.
 * Usage: {{ utcDate | hotelTime }} or {{ utcDate | hotelTime:'HH:mm' }}
 */
@Pipe({
    name: 'hotelTime',
    standalone: true
})
export class HotelTimePipe implements PipeTransform {
    constructor(private dateTimeService: DateTimeService) {}

    transform(value: string | Date | null | undefined, format: string = 'h:mm a'): string {
        if (!value) return 'N/A';
        return this.dateTimeService.format(value, format);
    }
}
