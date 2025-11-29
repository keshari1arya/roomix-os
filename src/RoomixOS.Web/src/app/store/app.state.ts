import { AuthState } from '../features/auth/store/auth.state';
import { DashboardState } from '../features/dashboard/store/dashboard.state';
import { TenantState } from '../features/tenant-management/store/tenant.reducer';
import { HotelState } from '../features/hotel/store/hotel.reducer';
import { GuestExperienceState } from '../features/guest-experience/store/guest-experience.state';
import { SubscriptionState } from '../features/subscription/store/subscription.state';
import { RoleState } from '../features/auth/roles/store/role.reducer';
import { KitchenState } from '../features/kitchen-dashboard/store/kitchen.state';
import { ProfileState } from '../features/Profile/store/profile.state';
import { SpaState } from '../features/spa/store/spa.reducer';
import { HousekeepingState } from '../features/housekeeping/store/housekeeping.state';
import { GuestSpaState } from '../features/guest-experience/spa/store/guest-spa.reducer';
import { TransportState } from '../features/transport/store/transport.state';
import { TransportAdminState } from '../features/transport-admin/store/transport-admin.state';
import { MaintenanceAdminState } from '../features/maintenance-admin/store/maintenance-admin.state';
import { AppState as AppSliceState } from './app.reducer';

export interface AppState {
    tenant: TenantState;
    auth: AuthState;
    dashboard: DashboardState;
    hotel: HotelState;
    guestExperience: GuestExperienceState;
    guestSpa: GuestSpaState;
    subscription: SubscriptionState;
    roles: RoleState;
    kitchen: KitchenState;
    profile: ProfileState;
    spa: SpaState;
    housekeeping: HousekeepingState;
    transport: TransportState;
    transportAdmin: TransportAdminState;
    maintenanceAdmin: MaintenanceAdminState;
    app: AppSliceState;
}
