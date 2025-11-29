# Project Overview

RoomixOS is a QR-code-based hotel guest services platform. It uses a modular, multi-tenant architecture with an ASP.NET Core API backend and an Angular frontend.

## 💻 Technology Stack

- **Backend**: C#, ASP.NET Core
- **Frontend**: TypeScript, Angular, NgRx

## 📦 Project Structure

The project uses a Clean Architecture pattern with the following core projects:
- `RoomixOS.Domain`: Pure domain logic.
- `RoomixOS.Application`: Application services and business logic.
- `RoomixOS.Infrastructure`: Data access and external services.
- `RoomixOS.Contracts`: Public API contracts (DTOs, requests, responses).
- `RoomixOS.Api`: The main Web API entry point.

## 🛠️ Build and Test Commands

All commands must be executed from the solution root directory.

- **Build Solution**: `dotnet build`
  > Builds all projects and validates the codebase for compilation errors.
- **Run API**: `dotnet run --project src/RoomixOS.Api/RoomixOS.Api.csproj`
  > Starts the main Web API for local development.
- **Run All Tests**: `dotnet test`
  > Executes all unit, integration, and API tests to validate correctness and prevent regressions.

---

## 📜 Backend Standards (CRITICAL)

### ❌ Prohibited Actions
- **DO NOT** use `try-catch` blocks unless for specific, exceptional cases. Ask for permission before implementing.
- **DO NOT** use `IActionResult`. Use `ActionResult<T>` for all API endpoints.
- **DO NOT** use `object` or anonymous types. All C# code must be strongly typed.
- **DO NOT** hardcode secrets. Use `appsettings.json` and environment variables.
- **DO NOT** allow controllers to directly access the database. They must use services.
- **DO NOT** create cross-schema relationships (no foreign key relations between module schemas). Keep schemas isolated.
- **DO NOT** bypass feature gates with direct database access or service calls.
- **DO NOT** implement module logic without subscription feature validation.
- **DO NOT** expose module functionality when feature is disabled in subscription.
- **DO NOT** Drop database ever

### ✅ Required Actions
- **ALWAYS** use strong typing for methods, parameters, and properties.
- **ALWAYS** validate every request DTO with a corresponding FluentValidation validator and keep it same dto file.
- **ALWAYS** centralize mapping logic in `Mappers/` extension classes.
- **ALWAYS** implement tenant isolation. Every tenant-aware entity must have a `TenantId` property, and global query filters must be used.
- **ALWAYS** inject `ICurrentUserContext` to access user and tenant information.
- **ALWAYS** use `IReadDbContext` to read and `IWriteDbContext` to write data to database.
- **ALWAYS** ensure every endpoint is secured with Role/Permission/Policy unlike anonymous endpoints.
- **ALWAYS** organize files in corresponding module folders (modular monolith pattern).
- **ALWAYS** check feature access using `ISubscriptionService.HasFeatureAsync()` before serving module content.
- **ALWAYS** use `[Authorize(Policy = "FeatureName")]` attributes on all module controllers.

---

## 🖥️ Frontend Standards (CRITICAL)

### ❌ Prohibited Actions
- **DO NOT** make direct API calls from components. Use NgRx Effects.
- **DO NOT** subscribe to observables directly in components.
- **DO NOT** mutate state directly. NgRx state must be immutable.
- **DO NOT** hardcode user-facing text. Use the internationalization (`i18n`) system.
- **DO NOT** use `any` types. All TypeScript code must be strongly typed.
- **DO NOT** leave `console.log` statements in committed code.

### ✅ Required Actions
- **ALWAYS** use NgRx for all state management.
- **ALWAYS** use NgRx selectors to extract state.
- **ALWAYS** use the `OnPush` change detection strategy for all components.
- **ALWAYS** lazy-load feature modules.

---

## 🎫 **Feature-Based Module Development**

### 📦 **Service Department Module Standards**

#### ✅ Required Module Structure
Each service department (Restaurant, Spa, Transport, Housekeeping, Maintenance, Laundry, Minibar) must implement:

**Domain Layer (`RoomixOS.Domain/[Module]/`):**
- Entities with proper tenant isolation (`ITenantEntity`)
- Enums for service-specific statuses and types
- Value objects for complex data types
- No foreign key references to other module entities

**Application Layer (`RoomixOS.Application/[Module]/`):**
- Service interface and implementation
- Request/Response DTOs with FluentValidation
- Mapping extensions for entity↔DTO conversion
- Feature access validation in service methods

**API Layer (`RoomixOS.Api/Controllers/[Module]/`):**
- Controller with feature gate authorization
- Proper HTTP methods and status codes
- Swagger documentation for all endpoints
- Error handling for disabled features

#### 🔗 Inter-Module Communication Rules
- **Direct Service Injection**: Use constructor injection for cross-module service calls
- **No Database Cross-References**: Maintain complete schema isolation
- **Feature Validation**: Check subscription access before cross-module operations
- **Type Safety**: All inter-module calls must be strongly typed
- **Transaction Support**: Use shared database context for cross-module transactions

#### 🎯 Feature Gate Implementation
```csharp
// Controller Level - Protect entire module
[Authorize(Policy = "RestaurantServices")]
public class RestaurantController : ControllerBase
{
    // All endpoints automatically gated
}

// Service Level - Runtime checks
public async Task<MenuResponse> GetMenuAsync()
{
    var tenantId = _currentUserContext.TenantId;
    if (!await _subscriptionService.HasFeatureAsync(tenantId, FeatureType.RestaurantServices))
    {
        throw new UnauthorizedAccessException("Restaurant services not available in your plan");
    }
    // Proceed with service logic
}
```

#### 📋 Module Development Checklist
For each new service department module:
- [ ] Domain entities created with `ITenantEntity`
- [ ] EF Core configuration added to Infrastructure
- [ ] Application service with feature validation
- [ ] Controller with `[Authorize(Policy = "FeatureName")]`
- [ ] Request/Response DTOs with validation
- [ ] Mapping extensions implemented
- [ ] Integration tests written
- [ ] Feature gate policies registered in `Program.cs`

---

## 📊 **Current Module Implementation Status**

### ✅ **Implemented Modules (80% Foundation Complete)**
| Module | Domain | Application | API | Feature Gates | Status |
|--------|--------|-------------|-----|---------------|--------|
| 🔐 Auth | ✅ | ✅ | ✅ | ✅ | **COMPLETE** |
| 🏨 Hotels | ✅ | ✅ | ✅ | ✅ | **COMPLETE** |  
| 🏢 Tenants | ✅ | ✅ | ✅ | ✅ | **COMPLETE** |
| 👔 Staff | ✅ | ✅ | ✅ | ✅ | **BASIC** |
| 🎫 Subscriptions | ✅ | ✅ | ✅ | ✅ | **COMPLETE** |

### ❌ **Pending Service Department Modules (0% Core Business Logic)**
| Module | Priority | Business Impact | Technical Complexity |
|--------|----------|----------------|---------------------|
| 👥 GuestExperience | 🔴 Critical | Guest QR access | Medium |
| 🍽️ Restaurant | 🔴 Critical | Revenue generator | High |
| 🧷 Housekeeping | 🔵 High | Operations core | Medium |
| 💆 Spa | 🔵 High | Premium revenue | Medium |
| 🚗 Transport | 🔵 Medium | Guest convenience | Medium |
| 🔧 Maintenance | 🔵 Medium | Operations | Low |
| 👔 Laundry | 🟢 Low | Guest convenience | Low |
| 🍷 Minibar | 🟢 Low | Automated revenue | Low |
| 🔔 Notifications | 🔴 Critical | Real-time coord | High |

## 🚀 **Next Development Milestones**

### **Milestone 1: MVP Guest Experience (4 weeks)**
1. ✅ Foundation modules complete
2. ❌ Guest Services module (QR code access system)
3. ❌ Restaurant Services module (first service department)
4. ❌ Basic notification system (staff alerts)

### **Milestone 2: Full Service Suite (8 weeks)**  
1. ❌ Remaining 6 service department modules
2. ❌ Cross-department coordination workflows
3. ❌ Real-time WebSocket integration
4. ❌ Staff dashboard with all departments

### **Milestone 3: Advanced Features (12 weeks)**
1. ❌ Advanced analytics and reporting
2. ❌ Multi-hotel chain management
3. ❌ Third-party integrations (PMS, payment)
4. ❌ Mobile app development

## 🔧 **Current Technical Debt & TODOs**

### **Authentication Module**
- ❌ Email verification system (`AuthService.cs` lines 277, 284, 291)
- ❌ Password reset functionality (forgot password flow)
- ❌ Current user context issues (missing user IDs for audit trails)

### **Infrastructure Gaps**
- ❌ Database transaction support in services
- ❌ Email/SMS service implementations  
- ❌ WebSocket/SignalR real-time infrastructure
- ❌ File upload/storage system (for service photos)

### **Business Logic Gaps**
- ❌ Guest session management (QR code validation)
- ❌ Order management system (cross-department coordination)
- ❌ Real-time task assignment and tracking
- ❌ Analytics and reporting services

---

## 🤖 Agent-Specific Guidelines

### 🔒 Security Audit Agent
- Focus on `src/RoomixOS.Api` and `src/RoomixOS.Application`.
- Verify that authorization is handled at the route level using `[Authorize]` and not in the business logic.
- Ensure all database queries include the `TenantId` global filter.

### 🐛 Bug Fix Agent
- The primary goal is to pass the existing test suite.
- Use `dotnet test` to confirm the bug is reproducible.
- After fixing, use `dotnet test` again to ensure all tests pass.