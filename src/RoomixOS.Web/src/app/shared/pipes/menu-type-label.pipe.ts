import { Pipe, PipeTransform } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { getMenuTypeI18nKey, getMenuTypeLabel } from '../utils/menu-type.utils';

@Pipe({
    name: 'menuTypeLabel',
    standalone: true
})
export class MenuTypeLabelPipe implements PipeTransform {
    constructor(private translate: TranslateService) { }

    transform(value: number | string | null | undefined, useI18n: boolean = true): string {
        if (value === null || value === undefined) {
            return '';
        }

        const menuType = typeof value === 'string' ? parseInt(value, 10) : value;

        if (isNaN(menuType)) {
            return String(value);
        }

        if (useI18n) {
            const key = getMenuTypeI18nKey(menuType);
            const translated = this.translate.instant(key);
            // If translation doesn't exist, fall back to English label
            return translated === key ? getMenuTypeLabel(menuType) : translated;
        }

        return getMenuTypeLabel(menuType);
    }
}

