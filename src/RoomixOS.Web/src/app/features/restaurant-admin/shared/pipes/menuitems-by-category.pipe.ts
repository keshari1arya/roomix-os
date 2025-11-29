import { Pipe, PipeTransform } from '@angular/core';

@Pipe({ name: 'menuItemsByCategory', standalone: true })
export class MenuItemsByCategoryPipe implements PipeTransform {
  transform(items: any[] | null | undefined, categoryId: string | null): any[] {
    if (!items) return [];
    if (!categoryId) return items;
    return items.filter(i => i?.menuCategoryId === categoryId);
  }
}
