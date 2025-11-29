import { Injectable } from '@angular/core';
import { ApiConfiguration } from '../../api-client/api-configuration';
import { AppConfigService } from '../services/app-config.service';

@Injectable({
  providedIn: 'root'
})
export class ApiConfigInitializer {

  constructor(
    private apiConfiguration: ApiConfiguration,
    private appConfigService: AppConfigService
  ) { }

  async initializeApiConfig(): Promise<void> {
    // Wait for app config to be loaded
    const config = await this.appConfigService.loadConfig();

    // Update API configuration with runtime config
    // Note: Empty string is valid (means relative paths, API client paths already include /api)
    if (config.apiBaseUrl !== undefined && config.apiBaseUrl !== null) {
      this.apiConfiguration.rootUrl = config.apiBaseUrl;
      console.log('🔧 API Configuration updated to:', config.apiBaseUrl || '(empty - using relative paths)');
    } else {
      console.warn('⚠️ No API base URL found in runtime config');
      // Fallback to empty string for relative paths
      this.apiConfiguration.rootUrl = '';
    }
  }
}