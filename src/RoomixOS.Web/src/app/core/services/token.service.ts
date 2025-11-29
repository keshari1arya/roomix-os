import { Injectable } from '@angular/core';

@Injectable({
    providedIn: 'root'
})
export class TokenService {
    private readonly STORAGE_KEYS = {
        ACCESS_TOKEN: 'roomix_access_token',
        REFRESH_TOKEN: 'roomix_refresh_token',
        USER_ID: 'roomix_user_id',
        EMAIL: 'roomix_email',
        EXPIRES_AT: 'roomix_expires_at',
        USER_ROLES: 'roomix_user_roles',
        TENANT_ID: 'roomix_tenant_id',
        // Guest-specific keys
        ROOM_ID: 'roomix_room_id',
        GUEST_ID: 'roomix_guest_id',
        HOTEL_ID: 'roomix_hotel_id'
    };

    // Get access token from localStorage
    getAccessToken(): string | null {
        return this.getStoredToken(this.STORAGE_KEYS.ACCESS_TOKEN);
    }

    // Get refresh token from localStorage
    getRefreshToken(): string | null {
        return this.getStoredToken(this.STORAGE_KEYS.REFRESH_TOKEN);
    }

    // Check if token is expired
    isTokenExpired(): boolean {
        const expiresAt = this.getStoredToken(this.STORAGE_KEYS.EXPIRES_AT);
        if (!expiresAt) return true;

        const expirationDate = new Date(expiresAt);
        const now = new Date();

        return expirationDate <= now;
    }

    // Check if user has valid tokens
    hasValidTokens(): boolean {
        const accessToken = this.getAccessToken();
        const refreshToken = this.getRefreshToken();
        const userId = this.getStoredToken(this.STORAGE_KEYS.USER_ID);
        const email = this.getStoredToken(this.STORAGE_KEYS.EMAIL);
        const expiresAt = this.getStoredToken(this.STORAGE_KEYS.EXPIRES_AT);

        return !!(accessToken && refreshToken && userId && email && expiresAt && !this.isTokenExpired());
    }

    // Get all stored tokens
    getStoredTokens(): { accessToken: string | null; refreshToken: string | null; userId: string | null; email: string | null; expiresAt: string | null; userRoles: string[] | null; tenantId: string | null } {
        return {
            accessToken: this.getStoredToken(this.STORAGE_KEYS.ACCESS_TOKEN),
            refreshToken: this.getStoredToken(this.STORAGE_KEYS.REFRESH_TOKEN),
            userId: this.getStoredToken(this.STORAGE_KEYS.USER_ID),
            email: this.getStoredToken(this.STORAGE_KEYS.EMAIL),
            expiresAt: this.getStoredToken(this.STORAGE_KEYS.EXPIRES_AT),
            userRoles: this.getStoredUserRoles(),
            tenantId: this.getStoredToken(this.STORAGE_KEYS.TENANT_ID)
        };
    }

    // Store token
    storeToken(key: string, value: string): void {
        try {
            localStorage.setItem(key, value);
        } catch (error) {
            console.error('Failed to store token in localStorage:', error);
        }
    }

    // Store all auth data
    storeAuthData(data: { accessToken: string; refreshToken: string; userId: string; email: string; expiresAt: string; userRoles?: string[]; tenantId?: string }): void {
        this.storeToken(this.STORAGE_KEYS.ACCESS_TOKEN, data.accessToken);
        this.storeToken(this.STORAGE_KEYS.REFRESH_TOKEN, data.refreshToken);
        this.storeToken(this.STORAGE_KEYS.USER_ID, data.userId);
        this.storeToken(this.STORAGE_KEYS.EMAIL, data.email);
        this.storeToken(this.STORAGE_KEYS.EXPIRES_AT, data.expiresAt);

        if (data.userRoles) {
            this.storeUserRoles(data.userRoles);
        }

        if (data.tenantId) {
            this.storeToken(this.STORAGE_KEYS.TENANT_ID, data.tenantId);
        }
    }

    // Clear all stored tokens
    clearTokens(): void {
        try {
            localStorage.removeItem(this.STORAGE_KEYS.ACCESS_TOKEN);
            localStorage.removeItem(this.STORAGE_KEYS.REFRESH_TOKEN);
            localStorage.removeItem(this.STORAGE_KEYS.USER_ID);
            localStorage.removeItem(this.STORAGE_KEYS.EMAIL);
            localStorage.removeItem(this.STORAGE_KEYS.EXPIRES_AT);
            localStorage.removeItem(this.STORAGE_KEYS.USER_ROLES);
            localStorage.removeItem(this.STORAGE_KEYS.TENANT_ID);
        } catch (error) {
            console.error('Failed to clear localStorage:', error);
        }
    }

    // Clear all localStorage data
    clearAllLocalStorage(): void {
        try {
            localStorage.clear();
        } catch (error) {
            console.error('Failed to clear all localStorage:', error);
        }
    }

    // Guest-specific methods
    getRoomId(): string | null {
        return this.getStoredToken(this.STORAGE_KEYS.ROOM_ID);
    }

    setRoomId(roomId: string): void {
        this.storeToken(this.STORAGE_KEYS.ROOM_ID, roomId);
    }

    getGuestId(): string | null {
        return this.getStoredToken(this.STORAGE_KEYS.GUEST_ID);
    }

    setGuestId(guestId: string): void {
        this.storeToken(this.STORAGE_KEYS.GUEST_ID, guestId);
    }

    getHotelId(): string | null {
        return this.getStoredToken(this.STORAGE_KEYS.HOTEL_ID);
    }

    setHotelId(hotelId: string): void {
        this.storeToken(this.STORAGE_KEYS.HOTEL_ID, hotelId);
    }

    getTenantId(): string | null {
        return this.getStoredToken(this.STORAGE_KEYS.TENANT_ID);
    }

    setTenantId(tenantId: string): void {
        this.storeToken(this.STORAGE_KEYS.TENANT_ID, tenantId);
    }

    // User roles methods
    getStoredUserRoles(): string[] | null {
        const rolesJson = this.getStoredToken(this.STORAGE_KEYS.USER_ROLES);
        if (rolesJson) {
            try {
                return JSON.parse(rolesJson);
            } catch (error) {
                console.error('Failed to parse user roles from localStorage:', error);
                return null;
            }
        }
        return null;
    }

    storeUserRoles(roles: string[]): void {
        try {
            this.storeToken(this.STORAGE_KEYS.USER_ROLES, JSON.stringify(roles));
        } catch (error) {
            console.error('Failed to store user roles in localStorage:', error);
        }
    }

    // User type detection methods
    isGuestUser(): boolean {
        return !!(this.getRoomId() && this.getGuestId());
    }

    isStaffUser(): boolean {
        return !!(this.getAccessToken() && this.getRefreshToken() && this.getStoredToken(this.STORAGE_KEYS.USER_ID));
    }

    getCurrentUserId(): string | null {
        if (this.isGuestUser()) {
            return this.getGuestId();
        }
        if (this.isStaffUser()) {
            return this.getStoredToken(this.STORAGE_KEYS.USER_ID);
        }
        return null;
    }

    getCurrentUserType(): 'staff' | 'guest' | 'none' {
        if (this.isGuestUser()) return 'guest';
        if (this.isStaffUser()) return 'staff';
        return 'none';
    }

    // Store guest session data (replaces GuestSessionService functionality)
    storeGuestSessionData(data: { accessToken: string; refreshToken: string; userId: string; email: string; expiresAt: string; roomId: string; guestId: string; hotelId: string; tenantId: string }): void {
        this.storeAuthData({
            accessToken: data.accessToken,
            refreshToken: data.refreshToken,
            userId: data.userId,
            email: data.email,
            expiresAt: data.expiresAt
        });
        this.setRoomId(data.roomId);
        this.setGuestId(data.guestId);
        this.setHotelId(data.hotelId);
        this.setTenantId(data.tenantId);
    }

    // Clear guest session data
    clearGuestSessionData(): void {
        this.clearTokens();
        this.clearGuestSpecificData();
    }

    // Clear only guest-specific data
    clearGuestSpecificData(): void {
        try {
            localStorage.removeItem(this.STORAGE_KEYS.ROOM_ID);
            localStorage.removeItem(this.STORAGE_KEYS.GUEST_ID);
            localStorage.removeItem(this.STORAGE_KEYS.HOTEL_ID);
            localStorage.removeItem(this.STORAGE_KEYS.TENANT_ID);
        } catch (error) {
            console.error('Failed to clear guest-specific data:', error);
        }
    }

    // Private helper method
    private getStoredToken(key: string): string | null {
        try {
            return localStorage.getItem(key);
        } catch (error) {
            console.error('Failed to retrieve token from localStorage:', error);
            return null;
        }
    }
}
