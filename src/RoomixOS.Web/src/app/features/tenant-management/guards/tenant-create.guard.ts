import { Injectable } from '@angular/core';
import { CanActivate, Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Observable, map, take } from 'rxjs';
import { AppState } from '../../../store/app.state';
import * as TenantSelectors from '../store/tenant.selectors';

@Injectable({
    providedIn: 'root'
})
export class TenantCreateGuard implements CanActivate {
    constructor(
        private store: Store<AppState>,
        private router: Router
    ) { }

    canActivate(): Observable<boolean> {
        return this.store.select(TenantSelectors.selectHasTenant).pipe(
            take(1),
            map(hasTenant => {
                if (hasTenant) {
                    // User already has a tenant, redirect to tenant details
                    this.router.navigate(['/tenant-management/details']);
                    return false;
                }
                return true;
            })
        );
    }
}
