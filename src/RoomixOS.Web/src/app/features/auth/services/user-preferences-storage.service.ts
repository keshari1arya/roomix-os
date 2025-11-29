import { Injectable } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { UserPreferencesResponse } from '../../../api-client/models';

/**
 * Service for managing user preferences in local storage
 * Handles theme and language application to the UI
 * Following RoomixOS naming conventions (renamed from PreferencesStorageService)
 */
@Injectable({ providedIn: 'root' })
export class UserPreferencesStorageService {
  private readonly STORAGE_KEY = 'roomixos_user_preferences';
  private readonly themeSubject = new BehaviorSubject<string>('light');
  private readonly languageSubject = new BehaviorSubject<string>('en');

  constructor(private translate: TranslateService) {
    this.initializeFromStorage();
  }

  /**
   * Observable for theme changes
   */
  get theme$(): Observable<string> {
    return this.themeSubject.asObservable();
  }

  /**
   * Observable for language changes
   */
  get language$(): Observable<string> {
    return this.languageSubject.asObservable();
  }

  /**
   * Current theme value
   */
  get currentTheme(): string {
    return this.themeSubject.value;
  }

  /**
   * Current language value
   */
  get currentLanguage(): string {
    return this.languageSubject.value;
  }

  /**
   * Save preferences to local storage and apply to UI
   */
  savePreferences(preferences: UserPreferencesResponse): void {
    try {
      // Save to localStorage
      localStorage.setItem(this.STORAGE_KEY, JSON.stringify(preferences));

      // Apply to UI
      this.applyPreferences(preferences);

      console.log('✅ User preferences saved and applied');
    } catch (error) {
      console.error('❌ Failed to save user preferences:', error);
    }
  }

  /**
   * Load preferences from local storage
   */
  loadPreferences(): UserPreferencesResponse | null {
    try {
      const stored = localStorage.getItem(this.STORAGE_KEY);
      if (stored) {
        const preferences = JSON.parse(stored) as UserPreferencesResponse;
        this.applyPreferences(preferences);
        return preferences;
      }
    } catch (error) {
      console.error('❌ Failed to load user preferences:', error);
      this.clearStoredPreferences();
    }
    return null;
  }

  /**
   * Apply theme only
   */
  applyTheme(theme: string): void {
    // TODO: This implementation is wrong. Expand theme options and implement dark mode properly
    if (this.isValidTheme(theme)) {
      // Remove existing theme classes
      document.body.classList.remove('theme-light', 'theme-dark', 'theme-system');

      // Add new theme class
      document.body.classList.add(`theme-${theme}`);

      // Handle system theme detection
      if (theme === 'system') {
        const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
        document.body.classList.add(prefersDark ? 'theme-dark' : 'theme-light');
      }

      // Update subject
      this.themeSubject.next(theme);

      // Store in sessionStorage for immediate persistence
      sessionStorage.setItem('roomixos_current_theme', theme);
    }
  }

  /**
   * Apply language only
   */
  applyLanguage(language: string): void {
    // TODO: This language and RTL support implemented wrongly. Find the proper way from theme and setup.

    if (this.isValidLanguage(language)) {
      // Set language in translation service
      this.translate.use(language);

      // Set document language
      document.documentElement.lang = language;

      // Set direction for RTL languages (future feature)
      const isRTL = ['ar', 'he', 'fa'].includes(language);
      document.documentElement.dir = isRTL ? 'rtl' : 'ltr';

      // Update subject
      this.languageSubject.next(language);

      // Store in sessionStorage for immediate persistence
      sessionStorage.setItem('roomixos_current_language', language);
    }
  }

  /**
   * Clear stored preferences
   */
  clearStoredPreferences(): void {
    try {
      localStorage.removeItem(this.STORAGE_KEY);
      sessionStorage.removeItem('roomixos_current_theme');
      sessionStorage.removeItem('roomixos_current_language');

      // Reset to defaults
      this.applyTheme('light');
      this.applyLanguage('en');

      console.log('🗑️ User preferences cleared');
    } catch (error) {
      console.error('❌ Failed to clear user preferences:', error);
    }
  }

  /**
   * Initialize from storage on service startup
   */
  private initializeFromStorage(): void {
    // Try to load from localStorage first
    const storedPreferences = this.loadPreferences();

    if (!storedPreferences) {
      // Fallback to sessionStorage for theme/language only
      const sessionTheme = sessionStorage.getItem('roomixos_current_theme');
      const sessionLanguage = sessionStorage.getItem('roomixos_current_language');

      if (sessionTheme) {
        this.applyTheme(sessionTheme);
      }

      if (sessionLanguage) {
        this.applyLanguage(sessionLanguage);
      }
    }

    // Listen for system theme changes when using system preference
    this.watchSystemThemeChanges();
  }

  /**
   * Apply all preferences to UI
   */
  private applyPreferences(preferences: UserPreferencesResponse): void {
    this.applyTheme(preferences.theme || 'light');
    this.applyLanguage(preferences.language || 'en');
  }

  /**
   * Watch for system theme changes
   */
  private watchSystemThemeChanges(): void {
    const mediaQuery = window.matchMedia('(prefers-color-scheme: dark)');

    mediaQuery.addEventListener('change', (e) => {
      if (this.currentTheme === 'system') {
        // Re-apply system theme when system preference changes
        this.applyTheme('system');
      }
    });
  }

  /**
   * Validate theme value
   */
  private isValidTheme(theme: string): boolean {
    return ['light', 'dark', 'system'].includes(theme);
  }

  /**
   * Validate language value
   */
  private isValidLanguage(language: string): boolean {
    return ['en', 'es', 'fr', 'de', 'pt'].includes(language);
  }

  /**
   * Get theme preference from system
   */
  getSystemThemePreference(): 'light' | 'dark' {
    return window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
  }
}