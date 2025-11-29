import { PackageResponse } from 'src/app/api-client/models/package-response';
import { SubscriptionPurchaseResponse } from 'src/app/api-client/models/subscription-purchase-response';

export interface SubscriptionState {
    newUser: boolean;
    isLoading: boolean;
    error: string | null;
    packages: PackageResponse[];
    packagesLoading: boolean;
    packagesError: string | null;
    purchaseLoading: boolean;
    purchaseError: string | null;
    purchaseResponse: SubscriptionPurchaseResponse | null;
}

export const initialState: SubscriptionState = {
    newUser: false,
    isLoading: false,
    error: null,
    packages: [],
    packagesLoading: false,
    packagesError: null,
    purchaseLoading: false,
    purchaseError: null,
    purchaseResponse: null
};