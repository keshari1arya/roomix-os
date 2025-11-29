import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MaterialModule } from 'src/app/material.module';
import { IconModule } from 'src/app/icon/icon.module';
import { Router, RouterModule } from '@angular/router';
import settingsData from './settings-data.json';

interface SettingOption {
  id: string;
  title: string;
  description: string;
  icon: string;
  action: 'navigate' | 'toggle';
  navigate?: string; // Optional navigate for routing
  status: 'active' | 'enabled' | 'disabled';
  lastUpdated: string;
}

interface SettingSection {
  title: string;
  icon: string;
  description: string;
  options: SettingOption[];
}

interface ProfileSummary {
  user: {
    name: string;
    email: string;
    avatar: string;
    role: string;
    department: string;
    lastLogin: string;
  };
  stats: {
    accountAge: string;
    totalLogins: string;
    lastPasswordChange: string;
    securityScore: number;
  };
  quickActions: Array<{
    title: string;
    icon: string;
    action: string;
    route: string;
  }>;
}

@Component({
  selector: 'app-profile-settings',
  templateUrl: './profile-settings.component.html',
  imports: [
    CommonModule,
    MaterialModule,
    IconModule,
    RouterModule
  ],
  standalone: true
})
export class ProfileSettingsComponent implements OnInit {
  settingsSections: SettingSection[] = [];
  profileSummary: ProfileSummary | null = null;
  selectedSection: string = 'security';

  constructor(public router: Router) {}

  ngOnInit(): void {
    this.loadSettingsData();
  }

  private loadSettingsData(): void {
    const data = settingsData as any;
    this.settingsSections = Object.values(data.profileSettings) as SettingSection[];
    this.profileSummary = data.profileSummary as ProfileSummary;
  }

  onSettingClick(option: SettingOption): void {
    if (option.action === 'navigate' && option.navigate) {
      console.log('Navigating to:', option.navigate);
      this.router.navigate([option.navigate]);
    } else if (option.action === 'toggle') {
      console.log('Toggle:', option.id);
      // Implement toggle logic
    }
  }

  onQuickAction(action: string): void {
    console.log('Quick action:', action);
    // Implement quick action logic
  }

  formatDate(dateString: string): string {
    return new Date(dateString).toLocaleDateString();
  }

  getStatusClass(status: string): string {
    switch (status) {
      case 'enabled':
        return 'text-success';
      case 'disabled':
        return 'text-danger';
      default:
        return 'text-primary';
    }
  }
}