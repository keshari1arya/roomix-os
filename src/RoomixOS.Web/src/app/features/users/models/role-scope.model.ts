import { RoleSummaryResponse } from '../../../api-client/models';

/**
 * Defines the scope/level of a role in the system hierarchy
 */
export enum RoleScope {
  SYSTEM = 'SYSTEM',           // System-wide access (System Administrator)
  TENANT = 'TENANT',           // Tenant-wide access (Tenant Admin)
  HOTEL = 'HOTEL',             // Hotel-wide access (Hotel Admin, General Manager)
  DEPARTMENT = 'DEPARTMENT'    // Department-specific access (Staff roles)
}

/**
 * Configuration for role scope and department requirements
 */
export interface RoleScopeConfig {
  scope: RoleScope;
  requiresDepartment: boolean;
  description: string;
  departmentAgnostic: boolean;
}

/**
 * Mapping of role names to their scope configuration
 * Based on RoomixOS.Domain.Auth.Constants.RoleNames
 */
export const ROLE_SCOPE_MAP: Record<string, RoleScopeConfig> = {
  // System Level (Department Agnostic)
  'System Administrator': {
    scope: RoleScope.SYSTEM,
    requiresDepartment: false,
    departmentAgnostic: true,
    description: 'Full system access across all tenants and hotels'
  },

  // Tenant Level (Department Agnostic)
  'Tenant Admin': {
    scope: RoleScope.TENANT,
    requiresDepartment: false,
    departmentAgnostic: true,
    description: 'Full access to all hotels within the tenant'
  },

  // Hotel Level (Department Agnostic)
  'Hotel Admin': {
    scope: RoleScope.HOTEL,
    requiresDepartment: false,
    departmentAgnostic: true,
    description: 'Full access to all departments within the hotel'
  },

  // Department Manager Level (Department Specific)
  'Front Desk Manager': {
    scope: RoleScope.DEPARTMENT,
    requiresDepartment: true,
    departmentAgnostic: false,
    description: 'Management access to Front Desk operations'
  },
  'Housekeeping Manager': {
    scope: RoleScope.DEPARTMENT,
    requiresDepartment: true,
    departmentAgnostic: false,
    description: 'Management access to Housekeeping operations'
  },
  'Restaurant Manager': {
    scope: RoleScope.DEPARTMENT,
    requiresDepartment: true,
    departmentAgnostic: false,
    description: 'Management access to Restaurant operations'
  },
  'Maintenance Manager': {
    scope: RoleScope.DEPARTMENT,
    requiresDepartment: true,
    departmentAgnostic: false,
    description: 'Management access to Maintenance operations'
  },
  'Guest Experience Manager': {
    scope: RoleScope.DEPARTMENT,
    requiresDepartment: true,
    departmentAgnostic: false,
    description: 'Management access to Guest Experience operations'
  },
  'Spa Manager': {
    scope: RoleScope.DEPARTMENT,
    requiresDepartment: true,
    departmentAgnostic: false,
    description: 'Management access to Spa operations'
  },

  // Department Staff Level (Department Specific)
  'Front Desk Agent': {
    scope: RoleScope.DEPARTMENT,
    requiresDepartment: true,
    departmentAgnostic: false,
    description: 'Staff access to Front Desk operations'
  },
  'Housekeeping Staff': {
    scope: RoleScope.DEPARTMENT,
    requiresDepartment: true,
    departmentAgnostic: false,
    description: 'Staff access to Housekeeping operations'
  },
  'Kitchen Staff': {
    scope: RoleScope.DEPARTMENT,
    requiresDepartment: true,
    departmentAgnostic: false,
    description: 'Staff access to Kitchen operations'
  },

  // Generic/Legacy Roles (Hotel Level for flexibility)
  'Staff': {
    scope: RoleScope.HOTEL,
    requiresDepartment: true,
    departmentAgnostic: false,
    description: 'General staff access'
  },
  'User': {
    scope: RoleScope.HOTEL,
    requiresDepartment: false,
    departmentAgnostic: true,
    description: 'Basic user access'
  },
  'New User': {
    scope: RoleScope.HOTEL,
    requiresDepartment: false,
    departmentAgnostic: true,
    description: 'Newly registered user'
  },
  'Guest': {
    scope: RoleScope.HOTEL,
    requiresDepartment: false,
    departmentAgnostic: true,
    description: 'Guest access'
  }
};

/**
 * Utility class for role scope operations
 */
/**
 * Department structure for organizing roles
 */
export interface DepartmentGroup {
  id: string;
  name: string;
  icon: string;
  description: string;
  roles: RoleSummaryResponse[];
}

/**
 * Role hierarchy mapping - managers to their subordinate roles
 */
export const ROLE_HIERARCHY: Record<string, string[]> = {
  // Management roles that override staff roles
  'Hotel Admin': [
    'Front Desk Manager', 'Front Desk Agent',
    'Restaurant Manager', 'Kitchen Staff', 
    'Housekeeping Manager', 'Housekeeping Staff',
    'Maintenance Manager', 'Guest Experience Manager',
    'Spa Manager', 'Staff'
  ],
  'Front Desk Manager': ['Front Desk Agent'],
  'Restaurant Manager': ['Kitchen Staff'],
  'Housekeeping Manager': ['Housekeeping Staff'],
  'Maintenance Manager': [],
  'Guest Experience Manager': [],
  'Spa Manager': []
};

/**
 * Department configuration interface
 */
export interface DepartmentConfig {
  id: string;
  name: string;
  icon: string;
  description: string;
  roleNames: string[];
}

/**
 * Department configuration for role organization
 */
export const DEPARTMENT_CONFIG: Record<string, DepartmentConfig> = {
  // System & Administrative (Department Agnostic)
  SYSTEM: {
    id: 'system',
    name: 'System & Administrative',
    icon: 'settings',
    description: 'System-wide and administrative roles',
    roleNames: ['System Administrator', 'Tenant Admin', 'Hotel Admin']
  },
  
  // Front Office Operations
  FRONT_OFFICE: {
    id: 'front-office', 
    name: 'Front Office',
    icon: 'home',
    description: 'Guest check-in, reservations, and front desk operations',
    roleNames: ['Front Desk Manager', 'Front Desk Agent', 'Guest Experience Manager']
  },
  
  // Food & Beverage
  RESTAURANT: {
    id: 'restaurant',
    name: 'Food & Beverage', 
    icon: 'chef-hat',
    description: 'Restaurant, kitchen, and dining operations',
    roleNames: ['Restaurant Manager', 'Kitchen Staff']
  },
  
  // Housekeeping & Maintenance
  OPERATIONS: {
    id: 'operations',
    name: 'Housekeeping & Facilities',
    icon: 'tool',
    description: 'Cleaning, maintenance, and facility management', 
    roleNames: ['Housekeeping Manager', 'Housekeeping Staff', 'Maintenance Manager']
  },
  
  // Wellness & Recreation
  WELLNESS: {
    id: 'wellness',
    name: 'Wellness & Spa',
    icon: 'leaf',
    description: 'Spa services and wellness programs',
    roleNames: ['Spa Manager']
  },
  
  // General/Legacy
  GENERAL: {
    id: 'general',
    name: 'General',
    icon: 'users',
    description: 'General staff and legacy roles',
    roleNames: ['Staff', 'User', 'New User', 'Guest']
  }
};

export class RoleScopeHelper {
  /**
   * Checks if a role requires department selection
   */
  static requiresDepartment(roleName: string | null): boolean {
    if (!roleName) return false;
    const config = ROLE_SCOPE_MAP[roleName];
    return config?.requiresDepartment ?? false;
  }

  /**
   * Checks if a role is department agnostic (has access to all departments)
   */
  static isDepartmentAgnostic(roleName: string | null): boolean {
    if (!roleName) return false;
    const config = ROLE_SCOPE_MAP[roleName];
    return config?.departmentAgnostic ?? false;
  }

  /**
   * Gets the scope of a role
   */
  static getRoleScope(roleName: string | null): RoleScope | undefined {
    if (!roleName) return undefined;
    return ROLE_SCOPE_MAP[roleName]?.scope;
  }

  /**
   * Gets role configuration
   */
  static getRoleConfig(roleName: string | null): RoleScopeConfig | undefined {
    if (!roleName) return undefined;
    return ROLE_SCOPE_MAP[roleName];
  }

  /**
   * Checks if any of the selected roles require department
   */
  static anyRoleRequiresDepartment(roles: RoleSummaryResponse[]): boolean {
    return roles.some(role => this.requiresDepartment(role.name));
  }

  /**
   * Checks if all selected roles are department agnostic
   */
  static allRolesDepartmentAgnostic(roles: RoleSummaryResponse[]): boolean {
    return roles.length > 0 && roles.every(role => this.isDepartmentAgnostic(role.name));
  }

  /**
   * Filters roles by scope
   */
  static filterRolesByScope(roles: RoleSummaryResponse[], scope: RoleScope): RoleSummaryResponse[] {
    return roles.filter(role => this.getRoleScope(role.name) === scope);
  }

  /**
   * Groups roles by their scope
   */
  static groupRolesByScope(roles: RoleSummaryResponse[]): Record<RoleScope, RoleSummaryResponse[]> {
    const groups: Record<RoleScope, RoleSummaryResponse[]> = {
      [RoleScope.SYSTEM]: [],
      [RoleScope.TENANT]: [],
      [RoleScope.HOTEL]: [],
      [RoleScope.DEPARTMENT]: []
    };

    roles.forEach(role => {
      const scope = this.getRoleScope(role.name);
      if (scope) {
        groups[scope].push(role);
      }
    });

    return groups;
  }

  /**
   * Groups roles by department for organized display
   */
  static groupRolesByDepartment(roles: RoleSummaryResponse[]): DepartmentGroup[] {
    const departments: DepartmentGroup[] = [];
    
    Object.values(DEPARTMENT_CONFIG).forEach(deptConfig => {
      const departmentRoles = roles.filter(role => 
        role.name && deptConfig.roleNames.includes(role.name)
      );
      
      if (departmentRoles.length > 0) {
        departments.push({
          id: deptConfig.id,
          name: deptConfig.name,
          icon: deptConfig.icon,
          description: deptConfig.description,
          roles: departmentRoles
        });
      }
    });
    
    return departments;
  }

  /**
   * Gets roles that should be hidden when a manager role is selected
   */
  static getSubordinateRoles(managerRoleName: string | null): string[] {
    if (!managerRoleName) return [];
    return ROLE_HIERARCHY[managerRoleName] || [];
  }

  /**
   * Checks if a role should be hidden due to manager selection
   */
  static isRoleHiddenByHierarchy(roleName: string | null, selectedRoles: RoleSummaryResponse[]): boolean {
    if (!roleName) return false;
    
    // Check if any selected role is a manager that hides this role
    return selectedRoles.some(selectedRole => {
      if (!selectedRole.name) return false;
      const subordinates = this.getSubordinateRoles(selectedRole.name);
      return subordinates.includes(roleName);
    });
  }

  /**
   * Filters roles to show only those not hidden by hierarchy
   */
  static filterVisibleRoles(roles: RoleSummaryResponse[], selectedRoles: RoleSummaryResponse[]): RoleSummaryResponse[] {
    return roles.filter(role => 
      !this.isRoleHiddenByHierarchy(role.name, selectedRoles)
    );
  }

  /**
   * Gets department information for a role
   */
  static getRoleDepartment(roleName: string | null): string | null {
    if (!roleName) return null;
    
    for (const dept of Object.values(DEPARTMENT_CONFIG)) {
      if (dept.roleNames.includes(roleName)) {
        return dept.name;
      }
    }
    return null;
  }

  /**
   * Checks if a role is a manager role
   */
  static isManagerRole(roleName: string | null): boolean {
    if (!roleName) return false;
    return Object.keys(ROLE_HIERARCHY).includes(roleName) && 
           roleName.toLowerCase().includes('manager') || 
           roleName.toLowerCase().includes('admin');
  }
}