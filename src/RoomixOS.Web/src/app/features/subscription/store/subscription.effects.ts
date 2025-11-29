import { Injectable } from "@angular/core";
import { Actions, createEffect, ofType } from "@ngrx/effects";
import { Store } from "@ngrx/store";
import { of } from "rxjs";
import { catchError, map, mergeMap, tap } from "rxjs/operators";
import { AuthService } from "src/app/core/services/auth.service";
import { SubscriptionService as SubscriptionApiService } from "src/app/api-client/services/subscription.service";
import * as SubscriptionActions from "./subscription.action";
import { Router } from "@angular/router";
import { NotificationService } from "src/app/core/services/notification.service";
import { MatDialog } from "@angular/material/dialog";
import { SubscriptionPurchaseSuccessDialogComponent, SubscriptionPurchaseSuccessDialogData } from "../components/subscription-purchase-success-dialog/subscription-purchase-success-dialog.component";

@Injectable()
export class SubscriptionEffects {
    constructor(
        private actions$: Actions,
        private store: Store,
        private AuthService: AuthService,
        private subscriptionApi: SubscriptionApiService,
        private router: Router,
        private notificationService: NotificationService,
        private dialog: MatDialog
    ){}

    getUserType$ = createEffect(() =>
        this.actions$.pipe(
            ofType(SubscriptionActions.getUserType),
            mergeMap(({ userRole }) => {
                const hasRole = this.AuthService.hasRole(userRole);                
                return of(hasRole).pipe(
                    map((isNewUser: boolean) => {
                        return SubscriptionActions.getUserTypeSuccess({ newUser: isNewUser });
                    }),
                    catchError((error: unknown) => {
                        return of(
                            SubscriptionActions.getUserTypeFailure({
                                error: (error as { message?: string })?.message ?? 'Unknown error'
                            })
                        );
                    })
                );
            })
        )
    );

    loadSubscriptionPackages$ = createEffect(() =>
        this.actions$.pipe(
            ofType(SubscriptionActions.loadSubscriptionPackages),
            mergeMap(() =>
                this.subscriptionApi.apiTenantSubscriptionPackagesGet$Json().pipe(
                    map((response) =>
                        SubscriptionActions.loadSubscriptionPackagesSuccess({ packages: response })
                    ),
                    catchError((error: any) =>
                        of(
                            SubscriptionActions.loadSubscriptionPackagesFailure({
                                error: error?.message || 'Failed to load subscription packages'
                            })
                        )
                    )
                )
            )
        )
    );

    purchaseSubscription$ = createEffect(() =>
        this.actions$.pipe(
            ofType(SubscriptionActions.purchaseSubscription),
            mergeMap(({ tier }) => {
                // Get current user data for billing information
                const currentUser = this.AuthService.currentUser;
                
                // Create purchase request with default billing information
                const purchaseRequest = {
                    packageTier: tier,
                    startWithTrial: true,
                    trialDays: 14,
                    billingFirstName: 'User',
                    billingLastName: 'Name',
                    billingEmail: currentUser?.email || 'user@example.com',
                    billingAddress: '123 Main Street',
                    billingCity: 'New York',
                    billingState: 'NY',
                    billingCountry: 'USA',
                    billingPostalCode: '10001'
                };

                return this.subscriptionApi.apiTenantSubscriptionPurchasePost$Json({
                    body: purchaseRequest
                }).pipe(
                    map((response) =>
                        SubscriptionActions.purchaseSubscriptionSuccess({ response })
                    ),
                    catchError((error: any) => {
                        // Extract user-friendly error message
                        let errorMessage = 'Failed to purchase subscription';
                        if (error?.error?.message) {
                            errorMessage = error.error.message;
                        } else if (error?.message) {
                            errorMessage = error.message;
                        }
                        
                        // Don't show technical database errors to users
                        if (errorMessage.includes('saving the entity changes') || 
                            errorMessage.includes('See the inner exception')) {
                            errorMessage = 'Failed to purchase subscription. Please try again.';
                        }
                        
                        this.notificationService.error(errorMessage);
                        
                        return of(
                            SubscriptionActions.purchaseSubscriptionFailure({
                                error: errorMessage
                            })
                        );
                    })
                );
            })
        )
    );

    // Effect to show success dialog after successful purchase
    showPurchaseSuccessDialog$ = createEffect(() =>
        this.actions$.pipe(
            ofType(SubscriptionActions.purchaseSubscriptionSuccess),
            tap(({ response }) => {
                if (response?.success) {
                    // Show success notification
                    this.notificationService.success('Subscription purchased successfully!');
                    
                    // Open success dialog
                    const dialogData: SubscriptionPurchaseSuccessDialogData = {
                        message: 'You have successfully purchased subscription. Please login again.'
                    };
                    
                    this.dialog.open(SubscriptionPurchaseSuccessDialogComponent, {
                        width: '500px',
                        data: dialogData,
                        disableClose: true,
                        autoFocus: true,
                        panelClass: 'subscription-purchase-success-dialog-panel'
                    });
                }
            })
        ),
        { dispatch: false } // This effect doesn't dispatch any actions
    );
}