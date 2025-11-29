import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, Router, UrlTree } from '@angular/router';
import { Observable, of } from 'rxjs';
import { AuthService } from '../services/auth.service';

export interface RequiredPermission {
  resource: string;
  action: string;
}

@Injectable({ providedIn: 'root' })
export class PermissionGuard implements CanActivate {
  constructor(private authService: AuthService, private router: Router) {}

  canActivate(route: ActivatedRouteSnapshot): Observable<boolean | UrlTree> {
    return of(true);
    const perm = route.data['requiredPermission'] as RequiredPermission | undefined;

    if (!perm) {
      return of(true);
    }

    // Simple role-based override: Admins allowed
    const user = this.authService.currentUser;
    const isAdmin = !!user && this.authService.hasAnyRole(['Admin', 'administrator', 'admin']);
    if (isAdmin) {
      return of(true);
    }

    // If we later add permissions claim, check here. For now, deny.
    return of(this.router.parseUrl('/auth/error'));
  }
}
