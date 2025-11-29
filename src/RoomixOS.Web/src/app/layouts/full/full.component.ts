import { BreakpointObserver, MediaMatcher } from '@angular/cdk/layout';
import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit, ViewChild, ViewEncapsulation, effect } from '@angular/core';
import { MatSidenav, MatSidenavContent } from '@angular/material/sidenav';
import { NavigationEnd, Router, RouterModule } from '@angular/router';
import { TablerIconsModule } from 'angular-tabler-icons';
import { NgScrollbarModule } from 'ngx-scrollbar';
import { Subscription } from 'rxjs';
import { filter } from 'rxjs/operators';
import { AppSettings } from 'src/app/config';
import { MaterialModule } from 'src/app/material.module';
import { CoreService } from 'src/app/services/core.service';
import { NavService } from '../../services/nav.service';
import { AppHorizontalHeaderComponent } from './horizontal/header/header.component';
import { AppHorizontalSidebarComponent } from './horizontal/sidebar/sidebar.component';
import { AppBreadcrumbComponent } from './shared/breadcrumb/breadcrumb.component';
import { CustomizerComponent } from './shared/customizer/customizer.component';
import { HeaderComponent } from './vertical/header/header.component';
import { BrandingComponent } from './vertical/sidebar/branding.component';
import { AppNavItemComponent } from './vertical/sidebar/nav-item/nav-item.component';
import { navItems } from './vertical/sidebar/sidebar-data';
import { SidebarComponent } from './vertical/sidebar/sidebar.component';
import { ProfileDetailsResponse } from 'src/app/api-client/models';
import { Observable } from 'rxjs';
import { Store } from '@ngrx/store';
import { AppState } from 'src/app/store/app.state';
import { selectProfile } from 'src/app/features/Profile/store/profile.selectors';
import * as AuthActions from 'src/app/features/auth/store/auth.actions';
import { AuthService } from 'src/app/core/services/auth.service';
import { NavItem } from './vertical/sidebar/nav-item/nav-item';

const MOBILE_VIEW = 'screen and (max-width: 768px)';
const TABLET_VIEW = 'screen and (min-width: 769px) and (max-width: 1024px)';
const MONITOR_VIEW = 'screen and (min-width: 1024px)';
const BELOWMONITOR = 'screen and (max-width: 1023px)';

// for mobile app sidebar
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
    selector: 'app-full',
    imports: [
        RouterModule,
        AppNavItemComponent,
        MaterialModule,
        CommonModule,
        SidebarComponent,
        NgScrollbarModule,
        TablerIconsModule,
        HeaderComponent,
        AppHorizontalHeaderComponent,
        AppHorizontalSidebarComponent,
        AppBreadcrumbComponent,
        CustomizerComponent,
        BrandingComponent
    ],
    templateUrl: './full.component.html',
    styleUrls: [],
    encapsulation: ViewEncapsulation.None,
})
export class FullComponent implements OnDestroy {
    navItems: NavItem[] = [];

    @ViewChild('leftsidenav')
    public sidenav: MatSidenav;
    resView = false;
    @ViewChild('content', { static: true }) content!: MatSidenavContent;
    //get options from service
    options = this.settings.getOptions();
    private layoutChangesSubscription = Subscription.EMPTY;
    private isMobileScreen = false;
    private isContentWidthFixed = true;
    private isCollapsedWidthFixed = false;
    private htmlElement!: HTMLHtmlElement;

    get isOver(): boolean {
        return this.isMobileScreen;
    }

    get isTablet(): boolean {
        return this.resView;
    }

    // for mobile app sidebar
    apps: apps[] = [
        {
            id: 1,
            img: '/assets/images/svgs/icon-dd-application.svg',
            title: 'User Management',
            subtitle: 'Manage Staff Users',
            link: '/users',
        },
        {
            id: 2,
            img: '/assets/images/svgs/icon-dd-chat.svg',
            title: 'Chat Application',
            subtitle: 'Messages & Emails',
            link: '/apps/chat',
        },
        {
            id: 3,
            img: '/assets/images/svgs/icon-dd-cart.svg',
            title: 'eCommerce App',
            subtitle: 'Buy a Product',
            link: '/apps/email/inbox',
        },
        {
            id: 4,
            img: '/assets/images/svgs/icon-dd-invoice.svg',
            title: 'Invoice App',
            subtitle: 'Get latest invoice',
            link: '/apps/invoice',
        },
        {
            id: 5,
            img: '/assets/images/svgs/icon-dd-date.svg',
            title: 'Calendar App',
            subtitle: 'Get Dates',
            link: '/apps/calendar',
        },
        {
            id: 6,
            img: '/assets/images/svgs/icon-dd-mobile.svg',
            title: 'Contact Application',
            subtitle: '2 Unsaved Contacts',
            link: '/apps/contacts',
        },
        {
            id: 7,
            img: '/assets/images/svgs/icon-dd-lifebuoy.svg',
            title: 'Tickets App',
            subtitle: 'Create new ticket',
            link: '/apps/tickets',
        },
        {
            id: 8,
            img: '/assets/images/svgs/icon-dd-message-box.svg',
            title: 'Email App',
            subtitle: 'Get new emails',
            link: '/apps/email/inbox',
        },
        {
            id: 9,
            img: '/assets/images/svgs/icon-dd-application.svg',
            title: 'Courses',
            subtitle: 'Create new course',
            link: '/apps/courses',
        },
    ];

    quicklinks: quicklinks[] = [
        {
            id: 1,
            title: 'User Management',
            link: '/users',
        },
        {
            id: 2,
            title: 'Create User',
            link: '/users/create',
        },
        {
            id: 3,
            title: 'Pricing Page',
            link: '/theme-pages/pricing',
        },
        {
            id: 4,
            title: 'Authentication Design',
            link: '/auth/login',
        },
        {
            id: 5,
            title: 'Register Now',
            link: '/auth/side-register',
        },
        {
            id: 6,
            title: '404 Error Page',
            link: '/auth/error',
        },
        {
            id: 7,
            title: 'Notes App',
            link: '/apps/notes',
        },
        {
            id: 8,
            title: 'Employee App',
            link: '/apps/employee',
        },
        {
            id: 9,
            title: 'Todo Application',
            link: '/apps/todo',
        },
        {
            id: 10,
            title: 'Treeview',
            link: '/theme-pages/treeview',
        },
    ];

    profile$: Observable<ProfileDetailsResponse | null>;
    constructor(
        private settings: CoreService,
        private mediaMatcher: MediaMatcher,
        private router: Router,
        private breakpointObserver: BreakpointObserver,
        private navService: NavService,
        private store: Store<AppState>,
        private authService: AuthService
    ) {
        this.htmlElement = document.querySelector('html')!;
        this.layoutChangesSubscription = this.breakpointObserver
            .observe([MOBILE_VIEW, TABLET_VIEW, MONITOR_VIEW, BELOWMONITOR])
            .subscribe((state) => {
                // SidenavOpened must be reset true when layout changes
                this.options.sidenavOpened = true;
                this.isMobileScreen = state.breakpoints[BELOWMONITOR];
                if (this.options.sidenavCollapsed == false) {
                    this.options.sidenavCollapsed = state.breakpoints[TABLET_VIEW];
                }
                this.isContentWidthFixed = state.breakpoints[MONITOR_VIEW];
                this.resView = state.breakpoints[BELOWMONITOR];
            });

        // Create an effect to listen to CoreService changes
        effect(() => {
            const currentOptions = this.settings.getOptions();
            this.options = currentOptions;
            this.receiveOptions(currentOptions);
        });

        // This is for scroll to top
        this.router.events
            .pipe(filter((event) => event instanceof NavigationEnd))
            .subscribe((e) => {
                this.content.scrollTo({ top: 0 });
            });

        this.profile$ = this.store.select(selectProfile);

        // Filter nav items based on user permissions
        this.navItems = this.filterNavItemsByRole(navItems);
    }

    /**
     * Filters navigation items based on user roles
     * Items without a roles property are shown to everyone (admins, navCap items, etc.)
     * Items with a roles property are only shown if the user has one of the required roles
     */
    private filterNavItemsByRole(items: NavItem[]): NavItem[] {
        return items.filter(item => {
            // If it's a navCap (section header), check if there are any valid items after it
            if (item.navCap) {
                return true; // Keep section headers for now, we'll handle them below
            }

            // If no roles specified, allow everyone (admin functions, etc.)
            if (!item.roles || item.roles.length === 0) {
                return true;
            }

            // Check if user has any of the required roles
            return this.authService.hasAnyRole(item.roles);
        }).map(item => {
            // Filter children if they exist
            if (item.children && item.children.length > 0) {
                const filteredChildren = this.filterNavItemsByRole(item.children);
                return {
                    ...item,
                    children: filteredChildren
                };
            }
            return item;
        });
    }

    ngOnDestroy() {
        this.layoutChangesSubscription.unsubscribe();
    }

    toggleCollapsed() {
        this.isContentWidthFixed = false;
        this.options.sidenavCollapsed = !this.options.sidenavCollapsed;
        this.resetCollapsedState();
    }

    resetCollapsedState(timer = 400) {
        setTimeout(() => this.settings.setOptions(this.options), timer);
    }

    onSidenavClosedStart() {
        this.isContentWidthFixed = false;
    }

    onSidenavOpenedChange(isOpened: boolean) {
        this.isCollapsedWidthFixed = !this.isOver;
        this.options.sidenavOpened = isOpened;
        this.settings.setOptions(this.options);
    }

    receiveOptions(options: AppSettings): void {
        //this.options = options;

        this.toggleDarkTheme(options);
        this.toggleColorsTheme(options);
    }

    toggleDarkTheme(options: AppSettings) {
        if (options.theme === 'dark') {
            this.htmlElement.classList.add('dark-theme');
            this.htmlElement.classList.remove('light-theme');
        } else {
            this.htmlElement.classList.remove('dark-theme');
            this.htmlElement.classList.add('light-theme');
        }
    }

    toggleColorsTheme(options: AppSettings) {
        // Remove any existing theme class dynamically
        this.htmlElement.classList.forEach((className) => {
            if (className.endsWith('_theme')) {
                this.htmlElement.classList.remove(className);
            }
        });

        // Add the selected theme class
        this.htmlElement.classList.add(options.activeTheme);
    }

    logout() {
        this.store.dispatch(AuthActions.logout());
    }
}
