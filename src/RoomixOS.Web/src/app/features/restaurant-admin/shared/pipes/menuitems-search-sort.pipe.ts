import { Pipe, PipeTransform } from '@angular/core';

type SortKey = 'name_asc' | 'name_desc' | 'price_asc' | 'price_desc' | 'available_first' | 'available_last';

@Pipe({ name: 'menuItemsSearchSort', standalone: true })
export class MenuItemsSearchSortPipe implements PipeTransform {
  transform(items: any[] | null | undefined, searchTerm: string | null, sortKey: SortKey): any[] {
    if (!items) return [];
    let filtered = items;
    const term = (searchTerm || '').trim().toLowerCase();
    if (term) {
      filtered = filtered.filter(i =>
        (i?.name || '').toLowerCase().includes(term) ||
        (i?.description || '').toLowerCase().includes(term)
      );
    }

    const sorted = [...filtered];
    switch (sortKey) {
      case 'name_asc':
        sorted.sort((a, b) => (a?.name || '').localeCompare(b?.name || ''));
        break;
      case 'name_desc':
        sorted.sort((a, b) => (b?.name || '').localeCompare(a?.name || ''));
        break;
      case 'price_asc':
        sorted.sort((a, b) => (a?.basePrice || 0) - (b?.basePrice || 0));
        break;
      case 'price_desc':
        sorted.sort((a, b) => (b?.basePrice || 0) - (a?.basePrice || 0));
        break;
      case 'available_first':
        sorted.sort((a, b) => (b?.isAvailable === true ? 1 : 0) - (a?.isAvailable === true ? 1 : 0));
        break;
      case 'available_last':
        sorted.sort((a, b) => (a?.isAvailable === true ? 1 : 0) - (b?.isAvailable === true ? 1 : 0));
        break;
      default:
        break;
    }

    return sorted;
  }
}


