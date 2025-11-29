import {
  Component,
  OnInit,
  Input,
  ChangeDetectorRef,
  OnChanges,
} from '@angular/core';
import { navItems } from './sidebar-data';
import { Router } from '@angular/router';
import { NavService } from '../../../../services/nav.service';
import { MediaMatcher } from '@angular/cdk/layout';
import { AppHorizontalNavItemComponent } from './nav-item/nav-item.component';
import { CommonModule } from '@angular/common';
import { AuthService } from 'src/app/core/services/auth.service';
import { NavItem } from '../../vertical/sidebar/nav-item/nav-item';

@Component({
  selector: 'app-horizontal-sidebar',
  imports: [AppHorizontalNavItemComponent, CommonModule],
  templateUrl: './sidebar.component.html',
})
export class AppHorizontalSidebarComponent {
  navItems: NavItem[] = [];
  parentActive = '';

  mobileQuery: MediaQueryList;
  private _mobileQueryListener: () => void;

  constructor(
    public navService: NavService,
    public router: Router,
    media: MediaMatcher,
    changeDetectorRef: ChangeDetectorRef,
    private authService: AuthService
  ) {
    this.mobileQuery = media.matchMedia('(min-width: 1100px)');
    this._mobileQueryListener = () => changeDetectorRef.detectChanges();
    this.mobileQuery.addListener(this._mobileQueryListener);
    this.router.events.subscribe(
      () => (this.parentActive = this.router.url.split('/')[1])
    );
    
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

}
