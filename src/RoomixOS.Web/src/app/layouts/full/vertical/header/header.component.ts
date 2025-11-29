import {
    Component,
    EventEmitter,
    Input,
    OnInit,
    Output,
    ViewEncapsulation
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialog } from '@angular/material/dialog';
import { RouterModule } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';
import { MaterialModule } from 'src/app/material.module';
import { CoreService } from 'src/app/services/core.service';
import { navItems } from '../sidebar/sidebar-data';
import { Store } from '@ngrx/store';
import * as AuthActions from 'src/app/features/auth/store/auth.actions';
import { Observable } from 'rxjs';
import { map, take } from 'rxjs/operators';
import { ProfileDetailsResponse } from 'src/app/api-client/models';
import { AppState } from 'src/app/store/app.state';
import { NotificationService } from 'src/app/core/services/notification.service';

import { FormsModule } from '@angular/forms';
import { NgScrollbarModule } from 'ngx-scrollbar';
import { AppSettings } from 'src/app/config';
import { selectProfile } from 'src/app/features/Profile/store/profile.selectors';
import { loadProfile } from 'src/app/features/Profile/store/profile.actions';

interface notifications {
    id: number;
    img: string;
    title: string;
    subtitle: string;
}

interface profiledd {
    id: number;
    img: string;
    title: string;
    subtitle: string;
    link: string;
    color: string;
}

interface apps {
    id: number;
    img: string;
    title: string;
    subtitle: string;
    link: string;
}

interface quicklinks {
    id: number;
    title: string;
    link: string;
}

@Component({
    selector: 'app-header',
    imports: [
        CommonModule,
        RouterModule,
        NgScrollbarModule,
        TablerIconsModule,
        MaterialModule
    ],
    templateUrl: './header.component.html',
    encapsulation: ViewEncapsulation.None,
})
export class HeaderComponent implements OnInit {
    @Input() showToggle = true;
    @Input() toggleChecked = false;
    @Output() toggleMobileNav = new EventEmitter<void>();
    @Output() toggleMobileFilterNav = new EventEmitter<void>();
    @Output() toggleCollapsed = new EventEmitter<void>();

    isCollapse: boolean = false; // Initially hidden

    toggleCollpase() {
        this.isCollapse = !this.isCollapse; // Toggle visibility
    }

    showFiller = false;

    public selectedLanguage: any = {
        language: 'English',
        code: 'en',
        type: 'US',
        icon: '/assets/images/flag/icon-flag-en.svg',
    };

    public languages: any[] = [
        {
            language: 'English',
            code: 'en',
            type: 'US',
            icon: '/assets/images/flag/icon-flag-en.svg',
        },
        {
            language: 'Español',
            code: 'es',
            icon: '/assets/images/flag/icon-flag-es.svg',
        },
        {
            language: 'Français',
            code: 'fr',
            icon: '/assets/images/flag/icon-flag-fr.svg',
        },
        {
            language: 'German',
            code: 'de',
            icon: '/assets/images/flag/icon-flag-de.svg',
        },
    ];

    @Output() optionsChange = new EventEmitter<AppSettings>();

    profile$: Observable<ProfileDetailsResponse | null>;

    constructor(
        private settings: CoreService,
        private vsidenav: CoreService,
        public dialog: MatDialog,
        private translate: TranslateService,
        private store: Store<AppState>,
        private notificationService: NotificationService
    ) {
        translate.setDefaultLang('en');

        this.profile$ = this.store.select(selectProfile);
    }

    options = this.settings.getOptions();

    openDialog() {
        const dialogRef = this.dialog.open(AppSearchDialogComponent);

        dialogRef.afterClosed().subscribe((result) => {
            console.log(`Dialog result: ${result}`);
        });
    }

    ngOnInit(): void {
        this.store.dispatch(loadProfile());
    }

    changeLanguage(lang: any): void {
        this.translate.use(lang.code);
        this.selectedLanguage = lang;
    }

    setlightDark(theme: string) {
        this.options.theme = theme;
        this.emitOptions();
    }

    private emitOptions() {
        this.optionsChange.emit(this.options);
    }

    logout() {
        this.store.dispatch(AuthActions.logout());
    }


    notifications: notifications[] = [
        {
            id: 1,
            img: '/assets/images/profile/user-1.jpg',
            title: 'Roman Joined the Team!',
            subtitle: 'Congratulate him sf',
        },
        {
            id: 2,
            img: '/assets/images/profile/user-2.jpg',
            title: 'New message received',
            subtitle: 'Salma sent you new message',
        },
        {
            id: 3,
            img: '/assets/images/profile/user-3.jpg',
            title: 'New Payment received',
            subtitle: 'Check your earnings',
        },
        {
            id: 4,
            img: '/assets/images/profile/user-4.jpg',
            title: 'Jolly completed tasks',
            subtitle: 'Assign her new tasks',
        },
        {
            id: 5,
            img: '/assets/images/profile/user-5.jpg',
            title: 'Hitesh Joined thed Team!',
            subtitle: 'Congratulate him',
        },
    ];

    profiledd: profiledd[] = [
        {
            id: 1,
            img: 'wallet',
            color: 'primary',
            title: 'My Profile',
            subtitle: 'Account Settings',
            link: '/profile',
        },
        {
            id: 2,
            img: 'shield',
            color: 'success',
            title: 'My Inbox',
            subtitle: 'Messages & Email',
            link: '/',
        },
        {
            id: 3,
            img: 'credit-card',
            color: 'error',
            title: 'My Tasks',
            subtitle: 'To-do and Daily Tasks',
            link: '/',
        },
    ];

    apps: apps[] = [
        {
            id: 1,
            img: '/assets/images/svgs/icon-dd-building.svg',
            title: 'Hotel Management',
            subtitle: 'Manage hotel operations',
            link: '/dashboard',
        },
        {
            id: 2,
            img: '/assets/images/svgs/icon-dd-cart.svg',
            title: 'Restaurant Admin',
            subtitle: 'Manage restaurant services',
            link: '/admin/restaurant',
        },
        {
            id: 3,
            img: '/assets/images/svgs/icon-dd-application.svg',
            title: 'Kitchen Dashboard',
            subtitle: 'Monitor kitchen operations',
            link: '/kitchen',
        },
        {
            id: 4,
            img: '/assets/images/svgs/icon-dd-chat.svg',
            title: 'Guest Check-in',
            subtitle: 'Check in guests',
            link: '/hotel/guest-checkin',
        },
        {
            id: 5,
            img: '/assets/images/svgs/icon-dd-mobile.svg',
            title: 'User Management',
            subtitle: 'Manage system users',
            link: '/users',
        },
        {
            id: 6,
            img: '/assets/images/svgs/icon-dd-building.svg',
            title: 'Tenant Management',
            subtitle: 'Manage hotel chains',
            link: '/tenant-management',
        },
    ];

    quicklinks: quicklinks[] = [
        {
            id: 1,
            title: 'Hotel Dashboard',
            link: '/dashboard',
        },
        {
            id: 2,
            title: 'Guest Check-in',
            link: '/hotel/guest-checkin',
        },
        {
            id: 3,
            title: 'Restaurant Admin',
            link: '/admin/restaurant',
        },
        {
            id: 4,
            title: 'Kitchen Dashboard',
            link: '/kitchen',
        },
        {
            id: 5,
            title: 'User Management',
            link: '/users',
        },
        {
            id: 6,
            title: 'Tenant Management',
            link: '/tenant-management',
        },
        {
            id: 7,
            title: 'Create User',
            link: '/users/create',
        },
        {
            id: 8,
            title: 'Hotel Rooms',
            link: '/hotel/rooms',
        },
        {
            id: 9,
            title: 'Roles & Permissions',
            link: '/roles',
        },
    ];
}

@Component({
    selector: 'search-dialog',
    imports: [RouterModule, MaterialModule, TablerIconsModule, FormsModule],
    templateUrl: 'search-dialog.component.html',
})
export class AppSearchDialogComponent {
    searchText: string = '';
    navItems = navItems;

    navItemsData = navItems.filter((navitem) => navitem.displayName);

    // filtered = this.navItemsData.find((obj) => {
    //   return obj.displayName == this.searchinput;
    // });
}
