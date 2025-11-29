import { Component, OnInit } from "@angular/core";
import { CommonModule } from "@angular/common";
import { MaterialModule } from "src/app/material.module";
import { Store } from "@ngrx/store";
import { selectNewUser, selectSubscriptionPackages, selectPurchaseLoading, selectPurchaseError, selectPurchaseResponse } from "../../store/subscription.selectors";
import * as SubscriptionActions from "../../store/subscription.action";
import { IconModule } from "src/app/icon/icon.module";
import { AuthService } from "src/app/core/services/auth.service";
import { PackageTier } from "src/app/api-client/models/package-tier";
import { Router } from "@angular/router";

interface rules {
  title: string;
  limit: boolean;
}

interface pricecards {
  id: number;
  imgSrc: string;
  plan: string;
  btnText: string;
  free: boolean;
  planPrice?: Number;
  popular?: boolean;
  rules: rules[];
}

@Component({
    selector:'app-subscription-plan',
    standalone:true,
    imports: [CommonModule, MaterialModule, IconModule],
    templateUrl:'./subscription-plan.component.html',
})
export class SubscriptionPlanComponent implements OnInit{

  show = false;
  yearlyPrice(a: any) {
    return a * 12;
  }

  features = [
    { id:0,
      title: '3 Members',
      limit: true,
    },
    { id:1,
      title: 'Single Device',
      limit: true,
    },
    { id:2,
      title: '50GB Storage',
      limit: false,
    },
    { id:3,
      title: 'Monthly Backups',
      limit: false,
    },
    { id:4,
      title: 'Permissions & workflows',
      limit: false,
    },
  ];
      
  // payment logos 
  paymentLogos = [
    { src: 'assets/images/front-end/icon-visa.svg', alt: 'visa', tooltip: 'Visa' },
    {
      src: 'assets/images/front-end/icon-mastercard.svg',
      alt: 'mastercard',
      tooltip: 'Master Card',
    },
    {
      src: 'assets/images/front-end/icon-american-express.svg',
      alt: 'american express',
      tooltip: 'American Express',
    },
    {
      src: 'assets/images/front-end/icon-discover.svg',
      alt: 'discover',
      tooltip: 'Discover',
    },
    {
      src: 'assets/images/front-end/icon-paypal.svg',
      alt: 'paypal',
      tooltip: 'Paypal',
    },
    {
      src: 'assets/images/front-end/icon-masetro.svg',
      alt: 'maestro',
      tooltip: 'Maestro',
    },
    { src: 'assets/images/front-end/icon-jcb.svg', alt: 'jcb', tooltip: 'JCB' },
    {
      src: 'assets/images/front-end/icon-diners.svg',
      alt: 'diners',
      tooltip: 'Diners',
    },
  ];

  constructor(
    private store: Store,
    public authService: AuthService,
    private router: Router
  ){}
  newUser$ = this.store.select(selectNewUser);
  packages$ = this.store.select(selectSubscriptionPackages);
  purchaseLoading$ = this.store.select(selectPurchaseLoading);
  purchaseError$ = this.store.select(selectPurchaseError);
  purchaseResponse$ = this.store.select(selectPurchaseResponse);

  async ngOnInit(): Promise<void> {
    // Get user data directly from auth service (no API call needed)
    const currentUser = this.authService.currentUser;
    if (currentUser && currentUser.roles) {
      this.checkUserRoleAndDispatch(currentUser.roles);
    } else {
      console.log('Component: No user data available in auth service');
    }

    // Subscribe to newUser state changes
    this.newUser$.subscribe(newUser => {
      if (newUser) {
        this.store.dispatch(SubscriptionActions.loadSubscriptionPackages());
      } 
    });
  }

  private checkUserRoleAndDispatch(roles: string[]): void {
    if (roles.includes('New User')) {
      this.store.dispatch(SubscriptionActions.getUserType({ userRole: 'New User' }));
    } else {
      const userRole = roles[0] || 'User';
      this.store.dispatch(SubscriptionActions.getUserType({ userRole }));
    }
  }

  // Simple method for template - checks if user is new user
  isNewUser(): boolean {
    const currentUser = this.authService.currentUser;
    return currentUser ? currentUser.roles.includes('New User') : false;
  }

  public purchaseSubscription(tier: number): void {
    console.log('Purchase subscription:', tier);
    
    // Convert number to PackageTier enum
    const packageTier = tier as PackageTier;
    
    // Dispatch the purchase action
    this.store.dispatch(SubscriptionActions.purchaseSubscription({ tier: packageTier }));
  }
  
  // Navigation methods for template
  public navigateToDashboard(): void {
    this.router.navigate(['/dashboard']);
  }

  public navigateToHotels(): void {
    this.router.navigate(['/hotels']);
  }
}