import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, Router, UrlTree } from '@angular/router';
import { Observable } from 'rxjs';
import { AuthService } from '../services/auth.service';

@Injectable({
    providedIn: 'root'
})
export class RoleGuard implements CanActivate {
    constructor(
        private authService: AuthService,
        private router: Router
    ) { }

    canActivate(route: ActivatedRouteSnapshot): Observable<boolean | UrlTree> | Promise<boolean | UrlTree> | boolean | UrlTree {
        const allowedRoles = route.data['allowedRoles'] as string[];

        if (!allowedRoles || allowedRoles.length === 0) {
            return true; // No role restrictions
        }

        // Check if user has any of the allowed roles
        const hasRequiredRole = this.authService.hasAnyRole(allowedRoles);

        if (hasRequiredRole) {
            return true;
        } else {
            // Redirect based on user role
            const userRoles = this.authService.currentUser?.roles || [];

            if (this.isGuest(userRoles)) {
                this.router.navigate(['/guest/dashboard']);
            } else if (this.isStaff(userRoles)) {
                this.router.navigate(['/staff/dashboard']);
            } else if (this.isAdmin(userRoles)) {
                this.router.navigate(['/admin/dashboard']);
            } else {
                this.router.navigate(['/dashboard']);
            }

            return false;
        }
    }

    // Helper methods to check user roles
    private isGuest(roles: string[]): boolean {
        return roles.length === 0 || roles.includes('Guest') || roles.includes('guest');
    }

    private isStaff(roles: string[]): boolean {
        return roles.includes('Staff') || roles.includes('staff') || roles.includes('Employee') || roles.includes('employee');
    }

    private isAdmin(roles: string[]): boolean {
        return roles.includes('Admin') || roles.includes('admin') || roles.includes('Administrator') || roles.includes('administrator');
    }
}
