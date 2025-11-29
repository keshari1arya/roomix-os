/**
 * Utility functions for dietary restrictions and allergen handling
 */

import { TranslateService } from '@ngx-translate/core';

/**
 * Dietary restriction types
 */
export enum DietaryType {
  Vegetarian = 'vegetarian',
  Vegan = 'vegan',
  GlutenFree = 'gluten-free',
  DairyFree = 'dairy-free',
  NutFree = 'nut-free'
}

/**
 * Spicy level indicators
 */
export enum SpicyLevel {
  None = 0,
  Mild = 1,
  Medium = 2,
  Hot = 3,
  VeryHot = 4
}

/**
 * Get dietary restriction information from dietary restrictions string
 * @param dietaryRestrictions - Comma-separated dietary restrictions string
 * @param isSpicy - Whether the item is spicy
 * @param translateService - Angular translate service for i18n
 * @returns Array of translated dietary info labels
 */
export function getDietaryInfo(
  dietaryRestrictions: string | null | undefined, 
  isSpicy: boolean, 
  translateService: TranslateService
): string[] {
  const info: string[] = [];

  if (dietaryRestrictions) {
    const restrictions = dietaryRestrictions.toLowerCase();
    
    if (restrictions.includes(DietaryType.Vegetarian)) {
      info.push(translateService.instant('GUEST.ROOM_SERVICE.VEGETARIAN'));
    }
    
    if (restrictions.includes(DietaryType.Vegan)) {
      info.push(translateService.instant('GUEST.ROOM_SERVICE.VEGAN'));
    }
    
    if (restrictions.includes('gluten')) {
      info.push(translateService.instant('GUEST.ROOM_SERVICE.GLUTEN_FREE'));
    }
    
    if (restrictions.includes('dairy')) {
      info.push(translateService.instant('GUEST.ROOM_SERVICE.DAIRY_FREE'));
    }
    
    if (restrictions.includes('nut')) {
      info.push(translateService.instant('GUEST.ROOM_SERVICE.NUT_FREE'));
    }
  }

  if (isSpicy) {
    info.push(translateService.instant('GUEST.ROOM_SERVICE.SPICY'));
  }

  return info;
}

/**
 * Get Material icon for dietary restriction type
 * @param dietaryInfo - Dietary restriction label
 * @returns Material icon name
 */
export function getDietaryIcon(dietaryInfo: string): string {
  const info = dietaryInfo.toLowerCase();
  
  if (info.includes('vegetarian')) return 'eco';
  if (info.includes('vegan')) return 'nature';
  if (info.includes('gluten')) return 'no_meals';
  if (info.includes('dairy')) return 'no_meals_ouline';
  if (info.includes('nut')) return 'block';
  if (info.includes('spicy')) return 'local_fire_department';
  
  return 'info';
}

/**
 * Get CSS color class for dietary chip styling  
 * @param dietaryInfo - Dietary restriction label
 * @returns CSS color class name
 */
export function getDietaryChipColor(dietaryInfo: string): string {
  const info = dietaryInfo.toLowerCase();
  
  if (info.includes('spicy')) return 'warn';
  if (info.includes('vegan') || info.includes('vegetarian')) return 'accent';
  
  return 'primary';
}

/**
 * Get allergen warning text with proper translation
 * @param allergens - Comma-separated allergens string
 * @param translateService - Angular translate service for i18n
 * @returns Translated allergen warning text
 */
export function getAllergenText(allergens: string | null | undefined, translateService: TranslateService): string {
  if (!allergens) {
    return translateService.instant('GUEST.ROOM_SERVICE.ALLERGENS.NO_ALLERGENS');
  }
  
  return translateService.instant('GUEST.ROOM_SERVICE.ALLERGENS.CONTAINS', { allergens });
}

/**
 * Get preparation time text with proper translation
 * @param minutes - Preparation time in minutes
 * @param translateService - Angular translate service for i18n
 * @returns Translated preparation time text
 */
export function getPreparationTimeText(minutes: number | null | undefined, translateService: TranslateService): string {
  if (!minutes || minutes < 5) {
    return translateService.instant('GUEST.ROOM_SERVICE.PREPARATION_TIME.READY_NOW');
  }
  
  if (minutes < 15) {
    return translateService.instant('GUEST.ROOM_SERVICE.PREPARATION_TIME.MINUTES', { minutes });
  }
  
  return translateService.instant('GUEST.ROOM_SERVICE.PREPARATION_TIME.MINUTES_LONG', { minutes });
}

/**
 * Check if an item has specific dietary restriction
 * @param dietaryRestrictions - Dietary restrictions string
 * @param restriction - Restriction type to check
 * @returns True if item has the restriction
 */
export function hasDietaryRestriction(dietaryRestrictions: string | null | undefined, restriction: DietaryType): boolean {
  if (!dietaryRestrictions) return false;
  
  return dietaryRestrictions.toLowerCase().includes(restriction);
}

/**
 * Get spicy level indicator
 * @param spicyLevel - Numeric spicy level (0-4)
 * @returns Spicy level enum value
 */
export function getSpicyLevel(spicyLevel: number): SpicyLevel {
  if (spicyLevel >= 4) return SpicyLevel.VeryHot;
  if (spicyLevel >= 3) return SpicyLevel.Hot;
  if (spicyLevel >= 2) return SpicyLevel.Medium;
  if (spicyLevel >= 1) return SpicyLevel.Mild;
  
  return SpicyLevel.None;
}

/**
 * Get spicy level text with translation
 * @param spicyLevel - Numeric spicy level
 * @param translateService - Angular translate service for i18n
 * @returns Translated spicy level text
 */
export function getSpicyLevelText(spicyLevel: number, translateService: TranslateService): string {
  const level = getSpicyLevel(spicyLevel);
  
  switch (level) {
    case SpicyLevel.VeryHot:
      return translateService.instant('GUEST.ROOM_SERVICE.SPICY_LEVEL.VERY_HOT');
    case SpicyLevel.Hot:
      return translateService.instant('GUEST.ROOM_SERVICE.SPICY_LEVEL.HOT');
    case SpicyLevel.Medium:
      return translateService.instant('GUEST.ROOM_SERVICE.SPICY_LEVEL.MEDIUM');
    case SpicyLevel.Mild:
      return translateService.instant('GUEST.ROOM_SERVICE.SPICY_LEVEL.MILD');
    default:
      return '';
  }
}