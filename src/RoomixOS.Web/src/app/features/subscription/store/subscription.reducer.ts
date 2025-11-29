import { createReducer, on } from "@ngrx/store";
import * as SubscriptionActions from "./subscription.action";
import { initialState } from "./subscription.state";

export const subscriptionReducer = createReducer(
    initialState,
    on(SubscriptionActions.getUserType, (state) => ({
        ...state,
        isLoading: true,
    })),

    on(SubscriptionActions.getUserTypeSuccess, (state, { newUser }) => ({
        ...state,
        newUser,
        isLoading: false,
    })),

    on(SubscriptionActions.getUserTypeFailure, (state, { error }) => ({
        ...state,
        error,
    })),

    on(SubscriptionActions.loadSubscriptionPackages, (state) => ({
        ...state,
        packagesLoading: true,
        packagesError: null,
    })),

    on(SubscriptionActions.loadSubscriptionPackagesSuccess, (state, { packages }) => ({
        ...state,
        packages,
        packagesLoading: false,
        packagesError: null,
    })),

    on(SubscriptionActions.loadSubscriptionPackagesFailure, (state, { error }) => ({
        ...state,
        packagesLoading: false,
        packagesError: error,
    })),

    on(SubscriptionActions.purchaseSubscription, (state) => ({
        ...state,
        purchaseLoading: true,
        purchaseError: null,
        purchaseResponse: null,
    })),

    on(SubscriptionActions.purchaseSubscriptionSuccess, (state, { response }) => ({
        ...state,
        purchaseLoading: false,
        purchaseError: null,
        purchaseResponse: response,
    })),

    on(SubscriptionActions.purchaseSubscriptionFailure, (state, { error }) => ({
        ...state,
        purchaseLoading: false,
        purchaseError: error,
        purchaseResponse: null,
    }))
);