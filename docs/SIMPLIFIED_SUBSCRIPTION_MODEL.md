# RoomixOS Simplified Subscription Model

## 🎯 **Overview**

The RoomixOS Subscription Module provides **feature-based access control** without quota tracking complexity. Each tenant (hotel group) subscribes to a package that determines what features they can access.

## 🏗️ **Architecture**

### **Core Principle**
```
┌─────────────────────────────────────────────────────────────┐
│                 SIMPLIFIED SUBSCRIPTION FLOW               │
├─────────────────────────────────────────────────────────────┤
│ 1. User tries to access a feature                          │
│ 2. Check: Does tenant have active subscription?            │
│ 3. Check: Does their plan include this feature?            │
│ 4. Result: Allow access OR Block with upgrade message      │
└─────────────────────────────────────────────────────────────┘
```

### **Tenant-Based Model**
- **Tenant** = Hotel Group/Organization (the paying entity)
- **Subscription** = Directly linked to tenant (1:1 relationship)  
- **Hotels** = Properties under that tenant
- **Users** = Staff members (inherit access from tenant's subscription)

## 📦 **Subscription Packages**

### **Package Tiers & Features**
```
┌─────────────┬─────────────┬─────────────┬─────────────┐
│   Starter   │Professional │ Enterprise  │  Premium    │
│   $49.99    │   $99.99    │  $199.99    │  $299.99    │
├─────────────┼─────────────┼─────────────┼─────────────┤
│✓ Basic Staff│✓ Everything│✓ Everything│✓ Everything │
│✓ Housekeep. │  in Starter │  in Prof.   │  in Ent.    │
│✓ Analytics  │+ Restaurant │+ Spa        │+ Multi-Hotel│
│             │+ Laundry    │+ Transport  │+ Branding   │
│             │+ Maintenance│+ Minibar    │+ Priority   │
│             │+ Adv. Staff │+ Adv. Analytics│ Support  │
└─────────────┴─────────────┴─────────────┴─────────────┘
```

### **Progressive Feature Access**
- **Starter**: 3 basic features
- **Professional**: Starter + 4 additional features (7 total)
- **Enterprise**: Professional + 6 additional features (13 total)  
- **Premium**: Enterprise + 3 premium features (16 total)

## 🔒 **Access Control**

### **Subscription States**
```
┌─────────────┐    ┌─────────────┐    ┌─────────────┐
│   TRIAL     │───▶│   ACTIVE    │───▶│  EXPIRED    │
│ (30 days)   │    │ (paying)    │    │  (blocked)  │
└─────────────┘    └─────────────┘    └─────────────┘
       │                   │                   │
       ▼                   ▼                   ▼
✅ Full Access      ✅ Full Access      ❌ No Access
✅ All Features     ✅ All Features     ❌ Blocked
```

### **Feature Gating Logic**
```csharp
public async Task<bool> HasFeatureAsync(Guid tenantId, FeatureType feature)
{
    // 1. Check subscription is active (not expired/cancelled)
    if (!await IsSubscriptionActiveAsync(tenantId))
        return false;
    
    // 2. Check if tenant's package includes this feature
    var subscription = await GetActiveSubscriptionAsync(tenantId);
    return await PackageIncludesFeature(subscription.PackageId, feature);
}
```

## 🚪 **API Endpoints**

### **Subscription Status**
```bash
GET /api/subscription/current
```
```json
{
  "id": "guid",
  "packageName": "Professional", 
  "tier": "Professional",
  "status": "Trial",
  "isActive": true,
  "isInTrial": true,
  "trialEndDate": "2024-09-28T00:00:00Z",
  "monthlyAmount": 99.99
}
```

### **Feature Access Check**
```bash
POST /api/subscription/features/check
Content-Type: application/json

["RestaurantServices", "SpaServices", "MultiHotelManagement"]
```
```json
[
  {
    "feature": "RestaurantServices",
    "isEnabled": true,
    "displayName": "Restaurant Services"
  },
  {
    "feature": "SpaServices", 
    "isEnabled": false,
    "displayName": "Spa Services"
  },
  {
    "feature": "MultiHotelManagement",
    "isEnabled": false,
    "displayName": "Multi-Hotel Management"
  }
]
```

### **Get Available Features**
```bash
GET /api/subscription/features
```
```json
[
  {
    "feature": "BasicStaffManagement",
    "isEnabled": true,
    "displayName": "Basic Staff Management"
  },
  {
    "feature": "RestaurantServices",
    "isEnabled": true, 
    "displayName": "Restaurant Services"
  }
]
```

## 🛡️ **Authorization Usage**

### **Controller-Level Protection**
```csharp
[Authorize(Policy = "RestaurantServices")]
[HttpGet("menu")]
public async Task<IActionResult> GetRestaurantMenu()
{
    // Automatically blocked if tenant lacks RestaurantServices
    return Ok(menu);
}
```

### **Programmatic Checks**
```csharp
public class RestaurantService 
{
    public async Task<bool> CreateMenuItem(CreateMenuItemRequest request)
    {
        var tenantId = _currentUserContext.TenantId;
        
        if (!await _subscriptionService.HasFeatureAsync(tenantId, FeatureType.RestaurantServices))
        {
            throw new UnauthorizedAccessException("Restaurant feature not available in your plan");
        }
        
        // Feature available - proceed with creation
        return await CreateMenuItemInternal(request);
    }
}
```

## 🔧 **Implementation Details**

### **Core Service Methods**
- `HasFeatureAsync()` - Check feature access (includes subscription validation)
- `IsSubscriptionActiveAsync()` - Verify subscription not expired/cancelled
- `GetTenantSubscriptionAsync()` - Get current subscription details  
- `GetTenantFeaturesAsync()` - List all available features
- `GetSubscriptionStatusAsync()` - Get detailed status with reason

### **Subscription Validation**
```csharp
private static bool IsSubscriptionCurrentlyActive(TenantSubscription subscription)
{
    // Blocked states
    if (subscription.Status is SubscriptionStatus.Cancelled or 
                              SubscriptionStatus.Suspended or
                              SubscriptionStatus.PaymentFailed)
        return false;
    
    // Trial period check
    if (subscription.Status == SubscriptionStatus.Trial)
        return subscription.TrialEndDate > DateTime.UtcNow;
    
    // Active subscription check  
    if (subscription.Status == SubscriptionStatus.Active)
        return !subscription.EndDate.HasValue || subscription.EndDate > DateTime.UtcNow;
        
    return false;
}
```

## ✅ **Key Benefits**

1. **Simplified Logic**: No quota tracking complexity
2. **Clear Access Control**: Binary feature access (yes/no)
3. **Automatic Enforcement**: Authorization middleware handles blocking
4. **Scalable Revenue**: Clear upgrade paths between tiers
5. **Expiry Protection**: Automatic blocking when subscriptions expire
6. **Tenant Isolation**: Each hotel group operates independently

## 🎭 **Example Scenarios**

### **Scenario 1: Feature Access**
- Tenant has Professional plan ($99/month)
- User tries to access Spa Services (Enterprise feature)
- Result: **Blocked** with upgrade message

### **Scenario 2: Trial Expiry**  
- Tenant trial expires after 30 days
- User tries to access any feature
- Result: **All features blocked** until payment

### **Scenario 3: Successful Access**
- Tenant has Enterprise plan ($199/month)  
- User tries to access Restaurant Services
- Result: **Full access** granted

This simplified model focuses purely on **what you can access** based on **what you pay for**, making it easy to understand and implement! 🚀
