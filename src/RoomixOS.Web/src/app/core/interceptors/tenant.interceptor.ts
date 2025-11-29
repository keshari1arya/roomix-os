import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { TenantService } from '../services/tenant.service';

export const TenantInterceptor: HttpInterceptorFn = (req, next) => {
    const tenantService = inject(TenantService);

    // Skip tenant header for auth endpoints
    if (req.url.includes('/auth/') || req.url.includes('/tenants/')) {
        return next(req);
    }

    const tenantId = tenantService.getCurrentTenantId();

    if (tenantId) {
        const modifiedRequest = req.clone({
            setHeaders: {
                'Tenant-ID': tenantId
            }
        });
        return next(modifiedRequest);
    }

    return next(req);
};
