import { Injectable } from '@angular/core';
import { CanActivate, Router, UrlTree } from '@angular/router';
import { TokenService } from '../services/token.service';

/**
 * Guard that ensures guest routes are only accessible when the guest session is still valid.
 * Prevents duplicating access-token checks across all guest components.
 */
@Injectable({
    providedIn: 'root'
})
export class GuestAuthGuard implements CanActivate {
    constructor(
        private readonly tokenService: TokenService,
        private readonly router: Router
    ) { }

    canActivate(): boolean | UrlTree {
        // If the current user is not a guest (e.g. staff), allow navigation
        if (!this.tokenService.isGuestUser()) {
            return true;
        }

        const accessToken = this.tokenService.getAccessToken();
        const tokenValid = !!accessToken && !this.tokenService.isTokenExpired();

        if (tokenValid) {
            return true;
        }

        // Guest session is missing or expired – redirect to PIN entry page.
        // Hotel/room/Qr data remain in localStorage so the page can show context.
        return this.router.createUrlTree(['/guest/verify-pin']);
    }
}

