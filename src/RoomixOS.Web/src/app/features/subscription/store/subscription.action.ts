import { createAction, props } from "@ngrx/store";
import { CurrentUserInfoResponse } from "src/app/api-client/models/current-user-info-response";
import { PackageResponse } from "src/app/api-client/models/package-response";
import { PackageTier } from "src/app/api-client/models/package-tier";
import { SubscriptionPurchaseResponse } from "src/app/api-client/models/subscription-purchase-response";

export const getUserType = createAction(
    '[Subscription] Get User Type',
    props<{ userRole: string }>()
);

export const getUserTypeSuccess = createAction(
    '[Subscription] Get User Type Success',
    props<{newUser : boolean}>()
);

export const getUserTypeFailure = createAction(
    '[Subscription] Get User Type Failure',
    props<{error : string}>()
);

export const loadSubscriptionPackages = createAction(
    '[Subscription] Load Subscription Packages'
);

export const loadSubscriptionPackagesSuccess = createAction(
    '[Subscription] Load Subscription Packages Success',
    props<{ packages: PackageResponse[] }>()
);

export const loadSubscriptionPackagesFailure = createAction(
    '[Subscription] Load Subscription Packages Failure',
    props<{ error: string }>()
);

export const purchaseSubscription = createAction(
    '[Subscription] Purchase Subscription',
    props<{ tier: PackageTier }>()
);

export const purchaseSubscriptionSuccess = createAction(
    '[Subscription] Purchase Subscription Success',
    props<{ response: SubscriptionPurchaseResponse }>()
);

export const purchaseSubscriptionFailure = createAction(
    '[Subscription] Purchase Subscription Failure',
    props<{ error: string }>()
);