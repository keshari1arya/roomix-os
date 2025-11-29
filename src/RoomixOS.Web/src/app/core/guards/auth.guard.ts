import { Injectable } from '@angular/core';
import { CanActivate, Router, UrlTree } from '@angular/router';
import { Observable, map } from 'rxjs';
import { AuthService } from '../services/auth.service';

@Injectable({
    providedIn: 'root'
})
export class AuthGuard implements CanActivate {
    constructor(
        private authService: AuthService,
        private router: Router
    ) { }

    canActivate(): Observable<boolean | UrlTree> | Promise<boolean | UrlTree> | boolean | UrlTree {
        return this.authService.isAuthenticated$.pipe(
            map(isAuthenticated => {
                if (isAuthenticated) {
                    return true;
                } else {
                    // Store the attempted URL for redirecting after login
                    const currentUrl = this.router.url;
                    if (currentUrl !== '/auth/login') {
                        this.router.navigate(['/auth/login'], {
                            queryParams: { returnUrl: currentUrl }
                        });
                    }
                    return false;
                }
            })
        );
    }
}
