import { Component, OnInit, Input } from '@angular/core';
import { Router } from '@angular/router';
import { NavService } from '../../../../../services/nav.service';
import { TablerIconsModule } from 'angular-tabler-icons';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { TranslateModule } from '@ngx-translate/core';
import { Store } from '@ngrx/store';
import { take } from 'rxjs/operators';
import { selectCurrentHotelId } from 'src/app/store/app.selectors';

@Component({
  selector: 'app-horizontal-nav-item',
  imports: [TablerIconsModule, CommonModule, MatIconModule, TranslateModule],
  templateUrl: './nav-item.component.html',
})
export class AppHorizontalNavItemComponent {
  @Input() depth: any;
  @Input() item: any;

  constructor(
    public navService: NavService, 
    public router: Router,
    private store: Store
  ) {
    if (this.depth === undefined) {
      this.depth = 0;
    }
  }
 
  onItemSelected(item: any) {
    if (!item.children || !item.children.length) {
      // Special handling for guest administration - navigate to current hotel with guests tab
      if (item.route === 'hotel/guests') {
        this.store.select(selectCurrentHotelId).pipe(take(1)).subscribe(hotelId => {
          if (hotelId) {
            this.router.navigate(['/hotel', hotelId], { queryParams: { tab: 'guests' } });
          } else {
            // No current hotel, go to hotel list
            this.router.navigate(['/hotel']);
          }
        });
      } else {
        this.router.navigate([item.route]);
      }
    }
  }
}
