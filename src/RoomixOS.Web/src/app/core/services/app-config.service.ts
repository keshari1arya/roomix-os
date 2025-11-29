import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';
import { tap } from 'rxjs/operators';

export interface AppConfig {
  production: boolean;
  apiBaseUrl: string;
  swaggerUrl: string;
  guestAppUrl: string;
}

@Injectable({
  providedIn: 'root'
})
export class AppConfigService {
  private configSubject = new BehaviorSubject<AppConfig | null>(null);
  public config$ = this.configSubject.asObservable();

  private config: AppConfig | null = null;

  constructor(private http: HttpClient) {}

  loadConfig(): Promise<AppConfig> {
    return new Promise((resolve, reject) => {
      this.http.get<AppConfig>('/assets/config/app-config.json').pipe(
        tap(config => {
          this.config = config;
          this.configSubject.next(config);
        })
      ).subscribe({
        next: (config) => resolve(config),
        error: (error) => {
          console.error('Failed to load app configuration:', error);
          reject(error);
        }
      });
    });
  }

  getConfig(): AppConfig | null {
    return this.config;
  }

  get apiBaseUrl(): string {
    return this.config?.apiBaseUrl || '';
  }

  get swaggerUrl(): string {
    return this.config?.swaggerUrl || '';
  }

  get guestAppUrl(): string {
    return this.config?.guestAppUrl || '';
  }

  get isProduction(): boolean {
    return this.config?.production || false;
  }
}