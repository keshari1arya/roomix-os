import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ProfileDetailsComponent } from '../profile-details/profile-details.component';
import { MaterialModule } from 'src/app/material.module';
import { IconModule } from 'src/app/icon/icon.module';
import { Store } from '@ngrx/store';
import { loadProfile, updateProfile } from '../../store/profile.actions';
import { AppState } from 'src/app/store/app.state';
import { selectProfile, selectProfileLoading, selectProfileError } from '../../store/profile.selectors';
import { Observable } from 'rxjs';
import { HotelResponse, ProfileDetailsRequest, ProfileDetailsResponse } from 'src/app/api-client';
import { ProfileSettingsComponent } from '../profile-settings/profile-settings.component';
import * as AppSelectors from 'src/app/store/app.selectors';
import * as AppActions from 'src/app/store/app.actions';
import { NotificationService } from 'src/app/core/services/notification.service';

@Component({
  selector: 'app-staff-profile',
  templateUrl: './staff-profile.component.html',
  styleUrls: ['./staff-profile.component.scss'],
  imports: [
    CommonModule,
    MaterialModule,
    IconModule,
    ProfileDetailsComponent,
    ProfileSettingsComponent,
  ],
  standalone: true
})
export class StaffProfileComponent implements OnInit {
    pageTitle = 'Staff Profile';
    selectedTab = 0;
    profile$: Observable<ProfileDetailsResponse | null>;
    isLoading$: Observable<boolean>;
    error$: Observable<string | null>;
    // Hotel management 
    currentHotel$: Observable<HotelResponse | null>;
    availableHotels$: Observable<HotelResponse[]>;
    isHotelLoading = false;

    constructor(
      private store: Store<AppState>,
      private notificationService: NotificationService
    ) {
      this.profile$ = this.store.select(selectProfile);
      this.isLoading$ = this.store.select(selectProfileLoading);
      this.error$ = this.store.select(selectProfileError);
      // Hotel Management 
      this.currentHotel$ = this.store.select(AppSelectors.selectCurrentHotel);
      this.availableHotels$ = this.store.select(AppSelectors.selectHotels);
    }

    ngOnInit() {
        this.store.dispatch(loadProfile());
        this.profile$.subscribe((profile) => {
            console.log(profile);
        });
    }

    onProfileUpdated(profileUpdate: ProfileDetailsRequest): void {
        console.log('Profile update:', profileUpdate);
        // Dispatch update action with only the ProfileDetailsRequest data
        this.store.dispatch(updateProfile({ profile: profileUpdate }));
    }

    // Hotel management methods
    switchToHotel(hotel: HotelResponse): void {
      if (!hotel.id || this.isHotelLoading) {
          return;
      }
  
      this.isHotelLoading = true;
  
      // Dispatch action to set default hotel
      this.store.dispatch(AppActions.setDefaultHotel({ request: { defaultHotelId: hotel.id } }));
  
      // Simple success notification
      this.notificationService.success(`Switched to ${hotel.name}`);
      this.isHotelLoading = false;
    }
}