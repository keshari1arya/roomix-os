import { AsyncPipe, CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { TranslateModule } from '@ngx-translate/core';
import { TablerIconsModule } from 'angular-tabler-icons';
import { Subject } from 'rxjs';
import { MaterialModule } from '../../../../material.module';
import { AppState } from '../../../../store/app.state';
import * as TenantActions from '../../store/tenant.actions';
import * as TenantSelectors from '../../store/tenant.selectors';
import { TenantDetailsComponent } from '../tenant-details/tenant-details.component';

@Component({
    selector: 'app-tenant-smart',
    standalone: true,
    imports: [
        CommonModule,
        MaterialModule,
        AsyncPipe,
        TranslateModule,
        TablerIconsModule,
        TenantDetailsComponent
    ],
    templateUrl: './tenant-smart.component.html'
})
export class TenantSmartComponent implements OnInit, OnDestroy {
    tenant$ = this.store.select(TenantSelectors.selectTenant);
    hasTenant$ = this.store.select(TenantSelectors.selectHasTenant);
    isLoading$ = this.store.select(TenantSelectors.selectIsLoading);
    error$ = this.store.select(TenantSelectors.selectError);

    private destroy$ = new Subject<void>();

    constructor(
        private store: Store<AppState>,
        private router: Router
    ) { }

    ngOnInit(): void {
        // Check if user has a tenant
        this.store.dispatch(TenantActions.checkMyTenantExists());
    }

    ngOnDestroy(): void {
        this.destroy$.next();
        this.destroy$.complete();
    }

    onEditTenant(): void {
        this.router.navigate(['/tenant-management/edit']);
    }

    onBackToDashboard(): void {
        this.router.navigate(['/dashboard']);
    }
}
