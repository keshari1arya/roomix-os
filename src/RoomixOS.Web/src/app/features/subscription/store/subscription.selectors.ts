import { createFeatureSelector, createSelector } from '@ngrx/store';
import { SubscriptionState } from './subscription.state';

// Feature key must match the key used when registering the reducer
export const selectSubscriptionState = createFeatureSelector<SubscriptionState>('subscription');

export const selectNewUser = createSelector(
  selectSubscriptionState,
  (state: SubscriptionState) => state.newUser
);

export const selectSubscriptionLoading = createSelector(
  selectSubscriptionState,
  (state: SubscriptionState) => state.isLoading
);

export const selectSubscriptionError = createSelector(
  selectSubscriptionState,
  (state: SubscriptionState) => state.error
);

export const selectSubscriptionPackages = createSelector(
  selectSubscriptionState,
  (state: SubscriptionState) => state.packages
);

export const selectPackagesLoading = createSelector(
  selectSubscriptionState,
  (state: SubscriptionState) => state.packagesLoading
);

export const selectPackagesError = createSelector(
  selectSubscriptionState,
  (state: SubscriptionState) => state.packagesError
);

export const selectPurchaseLoading = createSelector(
  selectSubscriptionState,
  (state: SubscriptionState) => state.purchaseLoading
);

export const selectPurchaseError = createSelector(
  selectSubscriptionState,
  (state: SubscriptionState) => state.purchaseError
);

export const selectPurchaseResponse = createSelector(
  selectSubscriptionState,
  (state: SubscriptionState) => state.purchaseResponse
);