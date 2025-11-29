# RoomixOS Role Permissions Matrix

## Overview
This document outlines the default role-based access control (RBAC) permissions for RoomixOS. The system supports multi-tenant architecture with hotel-specific role customization.

## Permission Architecture

### Multi-Tenancy Support
- **Tenant Level**: Complete data isolation between different hotel chains/organizations
- **Hotel Level**: Within a tenant, different hotels can have customized roles and permissions
- **Global vs Hotel-Specific**: Roles can be either tenant-wide or hotel-specific

### Default Roles

| Role | Description | Scope | System Role |
|------|-------------|-------|-------------|
| System Administrator | Full system access with all permissions | Tenant-wide | Yes |
| Hotel Manager | Hotel operations management | Tenant-wide* | No |
| Staff | Basic operational access | Tenant-wide* | No |

*Can be customized to be hotel-specific

## Permissions Matrix

### User Management
| Permission | System Administrator | Hotel Manager | Staff |
|------------|---------------------|---------------|-------|
| Users.View | ✅ | ✅ | ❌ |
| Users.Create | ✅ | ❌ | ❌ |
| Users.Update | ✅ | ✅ | ❌ |
| Users.Delete | ✅ | ❌ | ❌ |
| Users.ManageRoles | ✅ | ❌ | ❌ |

### Role Management
| Permission | System Administrator | Hotel Manager | Staff |
|------------|---------------------|---------------|-------|
| Roles.View | ✅ | ❌ | ❌ |
| Roles.Create | ✅ | ❌ | ❌ |
| Roles.Update | ✅ | ❌ | ❌ |
| Roles.Delete | ✅ | ❌ | ❌ |
| Roles.ManagePermissions | ✅ | ❌ | ❌ |

### Permission Management
| Permission | System Administrator | Hotel Manager | Staff |
|------------|---------------------|---------------|-------|
| Permissions.View | ✅ | ❌ | ❌ |

### Hotel Management
| Permission | System Administrator | Hotel Manager | Staff |
|------------|---------------------|---------------|-------|
| Hotels.View | ✅ | ✅ | ❌ |
| Hotels.Create | ✅ | ✅ | ❌ |
| Hotels.Update | ✅ | ✅ | ❌ |
| Hotels.Delete | ✅ | ✅ | ❌ |

### Room Management
| Permission | System Administrator | Hotel Manager | Staff |
|------------|---------------------|---------------|-------|
| Rooms.View | ✅ | ✅ | ✅ |
| Rooms.Create | ✅ | ✅ | ❌ |
| Rooms.Update | ✅ | ✅ | ❌ |
| Rooms.Delete | ✅ | ✅ | ❌ |

### Dashboard & Analytics
| Permission | System Administrator | Hotel Manager | Staff |
|------------|---------------------|---------------|-------|
| Dashboard.View | ✅ | ✅ | ✅ |

### Reporting
| Permission | System Administrator | Hotel Manager | Staff |
|------------|---------------------|---------------|-------|
| Reports.View | ✅ | ✅ | ❌ |
| Reports.Export | ✅ | ✅ | ❌ |

## Permission Summary by Role

### System Administrator (19 permissions)
- **Complete system access** - All available permissions
- Can manage users, roles, permissions, hotels, and rooms
- Full reporting and export capabilities
- Tenant-wide administrative control

### Hotel Manager (11 permissions)
- **Hotel operations focus** - Hotel and room management
- Limited user management (view and update only)
- Dashboard access and reporting capabilities
- Cannot manage system roles or permissions

### Staff (2 permissions)  
- **Basic operational access** - View-only for essential functions
- Can view dashboard and rooms
- No management or administrative capabilities

## Customization Capabilities

### Hotel-Specific Roles
The system supports creating hotel-specific versions of roles by setting the `HotelId` field:

```csharp
// Global role (applies to all hotels in tenant)
Role globalManager = new Role { Name = "Hotel Manager", HotelId = null };

// Hotel-specific role (applies only to specific hotel)
Role hotelSpecificManager = new Role { Name = "Hotel Manager", HotelId = specificHotelId };
```

### Permission Customization
Permissions can be customized per tenant and potentially per hotel by:
1. Creating tenant-specific permission sets during seeding
2. Implementing hotel-specific role variations
3. Using the flexible Role-Permission many-to-many relationship

## Implementation Notes

### Authorization Enforcement
- Permissions are enforced at the **controller level** using `[RequirePermission]` attributes
- All API endpoints must have appropriate permission attributes
- Background jobs and internal operations have separate security mechanisms

### Database Structure
- All entities use `TenantId` for multi-tenant isolation
- Roles can have optional `HotelId` for hotel-specific access
- Users can be assigned to specific hotels via `HotelId`
- Many-to-many relationships between Roles and Permissions allow flexible assignment

### Default Admin Account
- **Email**: admin@roomixos.com  
- **Password**: Admin123!
- **Role**: System Administrator
- **Scope**: Tenant-wide access

---

*This matrix reflects the default seeded permissions. Actual permissions may vary based on tenant-specific customizations and hotel-specific role configurations.*
