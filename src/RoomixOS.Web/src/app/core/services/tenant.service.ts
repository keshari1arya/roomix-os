import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

export interface Tenant {
    id: string;
    name: string;
    domain: string;
    logo?: string;
    primaryColor?: string;
    secondaryColor?: string;
}

@Injectable({
    providedIn: 'root'
})
export class TenantService {
    private currentTenantSubject = new BehaviorSubject<Tenant | null>(null);
    public currentTenant$ = this.currentTenantSubject.asObservable();

    constructor() {
        this.initializeTenant();
    }

    private initializeTenant(): void {
        // For now, we'll use a default tenant
        // In production, this would be determined from the domain or subdomain
        const defaultTenant: Tenant = {
            id: 'default',
            name: 'Roomix Hotel',
            domain: 'localhost',
            primaryColor: '#1976d2',
            secondaryColor: '#424242'
        };

        this.setCurrentTenant(defaultTenant);
    }

    setCurrentTenant(tenant: Tenant): void {
        this.currentTenantSubject.next(tenant);
        localStorage.setItem('current_tenant_id', tenant.id);
    }

    getCurrentTenant(): Tenant | null {
        return this.currentTenantSubject.value;
    }

    getCurrentTenantId(): string | null {
        const tenant = this.currentTenantSubject.value;
        return tenant?.id || localStorage.getItem('current_tenant_id');
    }

    clearCurrentTenant(): void {
        this.currentTenantSubject.next(null);
        localStorage.removeItem('current_tenant_id');
    }
}

