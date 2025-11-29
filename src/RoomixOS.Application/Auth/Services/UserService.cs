using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Extensions;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.Common.Extensions;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Common.Enums;

namespace RoomixOS.Application.Auth.Services;

/// <summary>
/// User management service handling CRUD operations and role assignments
/// </summary>
public sealed class UserService : IUserService
{
    private readonly IAuthReadDbContext _authReadContext;
    private readonly IAuthWriteDbContext _authWriteContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IPasswordHashingService _passwordHashingService;
    private readonly IRoleHierarchyService _roleHierarchyService;
    private readonly IRoleManagementService _roleManagementService;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IAuthReadDbContext authReadContext,
        IAuthWriteDbContext authWriteContext,
        ICurrentUserContext currentUserContext,
        IPasswordHashingService passwordHashingService,
        IRoleHierarchyService roleHierarchyService,
        IRoleManagementService roleManagementService,
        ILogger<UserService> logger)
    {
        _authReadContext = authReadContext ?? throw new ArgumentNullException(nameof(authReadContext));
        _authWriteContext = authWriteContext ?? throw new ArgumentNullException(nameof(authWriteContext));
        _currentUserContext = currentUserContext ?? throw new ArgumentNullException(nameof(currentUserContext));
        _passwordHashingService = passwordHashingService ?? throw new ArgumentNullException(nameof(passwordHashingService));
        _roleHierarchyService = roleHierarchyService ?? throw new ArgumentNullException(nameof(roleHierarchyService));
        _roleManagementService = roleManagementService ?? throw new ArgumentNullException(nameof(roleManagementService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<Result<UserResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting user by ID: {UserId}", id);

        var user = await _authReadContext.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user == null)
        {
            _logger.LogWarning("User not found: {UserId}", id);
            return Result<UserResponse>.NotFound("User not found");
        }

        var userResponse = user.ToDto();
        return Result<UserResponse>.Success(userResponse);
    }

    public async Task<Result<IEnumerable<UserResponse>>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting users by IDs: {UserIds}", string.Join(", ", ids));

        var users = await _authReadContext.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
                .Where(u => ids.Contains(u.Id))
                .ToListAsync(cancellationToken);

        var userResponses = users.ToDto();
        return Result<IEnumerable<UserResponse>>.Success(userResponses);
    }

    /// <inheritdoc />
    public async Task<Result<UserResponse>> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Result<UserResponse>.BadRequest("Email cannot be null or empty");
        }

        _logger.LogInformation("Getting user by email: {Email}", email);

        var user = await _authReadContext.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant(), cancellationToken);

        if (user == null)
        {
            _logger.LogWarning("User not found with email: {Email}", email);
            return Result<UserResponse>.NotFound("User not found");
        }

        var userResponse = user.ToDto();
        return Result<UserResponse>.Success(userResponse);
    }

    /// <inheritdoc />
    public async Task<Result<IEnumerable<UserResponse>>> GetAllAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        _logger.LogInformation("Getting users - Page: {Page}, PageSize: {PageSize}", page, pageSize);

        var users = await _authReadContext.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Where(u => true)
            .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var userResponses = users.ToDto();
        return Result<IEnumerable<UserResponse>>.Success(userResponses);
    }

    /// <inheritdoc />
    public async Task<Result<IEnumerable<UserResponse>>> GetByHotelAsync(Guid hotelId, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        _logger.LogInformation("Getting users for hotel: {HotelId} - Page: {Page}, PageSize: {PageSize}", hotelId, page, pageSize);

        var users = await _authReadContext.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Where(u => u.HotelId == hotelId)
            .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var userResponses = users.ToDto();
        return Result<IEnumerable<UserResponse>>.Success(userResponses);
    }

    /// <inheritdoc />
    public async Task<Result<UserResponse>> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating user with email: {Email} and role ID: {RoleId}", request.Email, request.RoleId);

        // Step 1: Get role by ID to validate it exists and get role information
        var roleResult = await _roleManagementService.GetRoleByIdAsync(request.RoleId, cancellationToken);
        if (!roleResult.IsSuccess)
        {
            _logger.LogError("Role with ID {RoleId} not found", request.RoleId);
            return Result<UserResponse>.BadRequest($"Role with ID '{request.RoleId}' not found");
        }

        var targetRole = roleResult.Value!;

        // Step 2: Validate role assignment permissions using role hierarchy
        var canAssignResult = await _roleHierarchyService.CanUserManageRoleAsync(
            _currentUserContext.UserId,
            request.RoleId,
            cancellationToken: cancellationToken);

        if (!canAssignResult.IsSuccess)
        {
            _logger.LogError("Role permission validation failed for user {UserId} trying to assign role {RoleName} (ID: {RoleId})",
                _currentUserContext.UserId, targetRole.Name, request.RoleId);
            return Result<UserResponse>.Failure(canAssignResult.Error ?? "Role permission validation failed");
        }

        if (!canAssignResult.Value)
        {
            _logger.LogWarning("User {UserId} does not have permission to assign role {RoleName} (ID: {RoleId})",
                _currentUserContext.UserId, targetRole.Name, request.RoleId);
            return Result<UserResponse>.Forbidden("Insufficient permissions to assign this role");
        }

        // Step 3: Check if user already exists
        var existingUser = await _authReadContext.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email.ToLowerInvariant(), cancellationToken);

        if (existingUser != null)
        {
            _logger.LogWarning("User creation failed - Email already exists: {Email}", request.Email);
            return Result<UserResponse>.Conflict("A user with this email address already exists");
        }

        // Step 4: Enforce Spa Therapist gender requirement if applicable
        var isSpaTherapistRole = string.Equals(targetRole.Name, RoleNames.SpaTherapist, StringComparison.OrdinalIgnoreCase)
                                 || string.Equals(targetRole.Name, RoleNames.SpaStaff, StringComparison.OrdinalIgnoreCase);
        if (isSpaTherapistRole)
        {
            if (!request.Gender.HasValue || request.Gender.Value == Domain.Common.Enums.Gender.Unknown)
            {
                return Result<UserResponse>.BadRequest("Gender is required when assigning Spa Therapist role.");
            }
        }

        // Step 5: Create user and assign role atomically

        // Get current context
        var tenantId = _currentUserContext.TenantId != Guid.Empty ? _currentUserContext.TenantId : Guid.NewGuid(); // Fallback for initial setup
        var currentUserId = _currentUserContext.UserId;

        // Create new user
        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email.ToLowerInvariant(),
            PhoneNumber = request.PhoneNumber,
            Department = request.Department,
            HotelId = request.HotelId,
            Gender = request.Gender,
            TenantId = tenantId,
            PasswordHash = _passwordHashingService.HashPassword(request.Password),
            IsActive = true,
            IsEmailVerified = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = currentUserId,
            UpdatedBy = currentUserId
        };

        _authWriteContext.Users.Add(user);

        // Assign role to user
        var userRole = new UserRole
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            RoleId = request.RoleId,
            AssignedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            TenantId = tenantId,
            CreatedBy = currentUserId,
            UpdatedBy = currentUserId
        };

        _authWriteContext.UserRoles.Add(userRole);

        // Create user preferences
        var userPreferences = new UserPreference
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Theme = UserPreferencesThemesConst.Default,
            Language = "en",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            TenantId = tenantId,
            CreatedBy = currentUserId,
            UpdatedBy = currentUserId,
        };
        _authWriteContext.UserPreferences.Add(userPreferences);

        await _authWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User created successfully: {UserId} with role {RoleName} (ID: {RoleId})", user.Id, targetRole.Name, request.RoleId);

        // Return user with role information
        // Instead of querying the database again, construct the response from the entities we just created
        // This avoids potential issues with different context instances or transaction isolation

        // Get the role entity for the response
        var role = await _authReadContext.Roles
            .FirstOrDefaultAsync(r => r.Id == request.RoleId, cancellationToken);

        if (role == null)
        {
            _logger.LogError("Role not found with ID: {RoleId}", request.RoleId);
            return Result<UserResponse>.Failure("Role not found");
        }

        // Create a temporary user object with the role information for the response
        var userForResponse = new User
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Department = user.Department,
            HotelId = user.HotelId,
            TenantId = user.TenantId,
            IsActive = user.IsActive,
            IsEmailVerified = user.IsEmailVerified,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt,
            CreatedBy = user.CreatedBy,
            UpdatedBy = user.UpdatedBy,
            UserRoles = new List<UserRole>
            {
                new UserRole
                {
                    Id = userRole.Id,
                    UserId = userRole.UserId,
                    RoleId = userRole.RoleId,
                    AssignedAt = userRole.AssignedAt,
                    CreatedAt = userRole.CreatedAt,
                    UpdatedAt = userRole.UpdatedAt,
                    TenantId = userRole.TenantId,
                    CreatedBy = userRole.CreatedBy,
                    UpdatedBy = userRole.UpdatedBy,
                    Role = role
                }
            }
        };

        var userResponse = userForResponse.ToDto();
        return Result<UserResponse>.Success(userResponse);

    }

    /// <inheritdoc />
    public async Task<Result<UserResponse>> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating user: {UserId}", id);

        var user = await _authWriteContext.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user == null)
        {
            _logger.LogWarning("Update failed - User not found: {UserId}", id);
            return Result<UserResponse>.NotFound("User not found");
        }

        // Handle role change if specified
        if (request.NewRoleId.HasValue && request.NewRoleId.Value != Guid.Empty)
        {
            _logger.LogInformation("Updating user {UserId} role to role ID: {NewRoleId}", id, request.NewRoleId.Value);

            // Step 1: Get new role by ID to validate it exists and get role information
            var roleResult = await _roleManagementService.GetRoleByIdAsync(request.NewRoleId.Value, cancellationToken);
            if (!roleResult.IsSuccess)
            {
                _logger.LogError("Role with ID {RoleId} not found", request.NewRoleId.Value);
                return Result<UserResponse>.BadRequest($"Role with ID '{request.NewRoleId.Value}' not found");
            }

            var targetRole = roleResult.Value!;

            // Step 2: Check if user already has this role (prevent unnecessary operations)
            var existingUserRoles = user.UserRoles.Where(ur => !ur.DeletedAt.HasValue).ToList();
            var hasTargetRole = existingUserRoles.Any(ur => ur.RoleId == request.NewRoleId.Value);

            if (hasTargetRole)
            {
                _logger.LogInformation("User {UserId} already has role {RoleName} (ID: {RoleId}), skipping role update", id, targetRole.Name, request.NewRoleId.Value);

                // Still update user properties even if role doesn't change
                user.FirstName = request.FirstName;
                user.LastName = request.LastName;
                user.PhoneNumber = request.PhoneNumber;
                user.Department = request.Department;
                user.HotelId = request.HotelId;
                user.IsActive = request.IsActive;
                user.UpdatedAt = DateTime.UtcNow;
                user.UpdatedBy = _currentUserContext.UserId;

                _logger.LogInformation("User {UserId} updated successfully (role unchanged: {RoleName})", id, targetRole.Name);
            }
            else
            {
                // Step 3: Validate role assignment permissions using role hierarchy
                var canAssignResult = await _roleHierarchyService.ValidateRoleAssignmentAsync(
                    _currentUserContext.UserId,
                    id,
                    request.NewRoleId.Value,
                    cancellationToken);

                if (!canAssignResult.IsSuccess)
                {
                    _logger.LogError("Role permission validation failed for user {UserId} trying to assign role {RoleName} (ID: {RoleId}) to user {TargetUserId}",
                        _currentUserContext.UserId, targetRole.Name, request.NewRoleId.Value, id);
                    return Result<UserResponse>.Failure(canAssignResult.Error ?? "Role permission validation failed");
                }

                if (!canAssignResult.Value)
                {
                    _logger.LogWarning("User {UserId} does not have permission to assign role {RoleName} (ID: {RoleId}) to user {TargetUserId}",
                        _currentUserContext.UserId, targetRole.Name, request.NewRoleId.Value, id);
                    return Result<UserResponse>.Forbidden("Insufficient permissions to assign this role");
                }

                // Step 4: Update roles and user properties atomically
                // Remove existing roles (soft delete)
                foreach (var existingRole in existingUserRoles)
                {
                    existingRole.SoftDelete(_currentUserContext.UserId);
                }

                // Add new role
                var newUserRole = new UserRole
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    RoleId = request.NewRoleId.Value,
                    AssignedAt = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    TenantId = user.TenantId ?? (_currentUserContext.TenantId != Guid.Empty ? _currentUserContext.TenantId : Guid.Empty),
                    CreatedBy = _currentUserContext.UserId,
                    UpdatedBy = _currentUserContext.UserId
                };

                _authWriteContext.UserRoles.Add(newUserRole);

                // Update user properties
                user.FirstName = request.FirstName;
                user.LastName = request.LastName;
                user.PhoneNumber = request.PhoneNumber;
                user.Department = request.Department;
                user.HotelId = request.HotelId;
                user.IsActive = request.IsActive;
                user.UpdatedAt = DateTime.UtcNow;
                user.UpdatedBy = _currentUserContext.UserId;

                _logger.LogInformation("User {UserId} updated successfully with new role {RoleName} (ID: {RoleId})", id, targetRole.Name, request.NewRoleId.Value);
            }
        }
        else
        {
            // No role change, just update user properties
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.PhoneNumber = request.PhoneNumber;
            user.Department = request.Department;
            user.HotelId = request.HotelId;
            user.IsActive = request.IsActive;
            user.UpdatedAt = DateTime.UtcNow;
            user.UpdatedBy = _currentUserContext.UserId;

            _logger.LogInformation("User {UserId} updated successfully (no role change)", id);
        }

        await _authWriteContext.SaveChangesAsync(cancellationToken);
        // Return updated user with role information
        var updatedUser = await _authReadContext.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        var userResponse = updatedUser!.ToDto();
        return Result<UserResponse>.Success(userResponse);
    }

    /// <inheritdoc />
    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deleting user: {UserId}", id);

        var user = await _authWriteContext.Users
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user == null)
        {
            _logger.LogWarning("Delete failed - User not found: {UserId}", id);
            return Result.NotFound("User not found");
        }

        // Soft delete using extension method
        user.SoftDelete(Guid.Empty); // TODO: Get from current user context
        user.IsActive = false;

        // Revoke all refresh tokens
        var refreshTokens = await _authWriteContext.RefreshTokens
            .Where(rt => rt.UserId == id && !rt.IsRevoked)
            .ToListAsync(cancellationToken);

        foreach (var token in refreshTokens)
        {
            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow;
        }

        await _authWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User deleted successfully: {UserId}", id);

        return Result.NoContent();
    }

    /// <inheritdoc />
    public async Task<Result<bool>> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var exists = await _authReadContext.Users
            .AnyAsync(u => u.Id == id, cancellationToken);

        return Result<bool>.Success(exists);
    }

    /// <inheritdoc />
    public async Task<Result<bool>> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Result<bool>.Success(false);

        var exists = await _authReadContext.Users
            .AnyAsync(u => u.Email == email.ToLowerInvariant(), cancellationToken);

        return Result<bool>.Success(exists);
    }

    /// <inheritdoc />
    public async Task<Result> ActivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Activating user: {UserId}", id);

        var user = await _authWriteContext.Users
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user == null)
        {
            _logger.LogWarning("Activation failed - User not found: {UserId}", id);
            return Result.NotFound("User not found");
        }

        user.IsActive = true;
        user.UpdatedAt = DateTime.UtcNow;
        user.UpdatedBy = Guid.Empty; // TODO: Get from current user context

        await _authWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User activated successfully: {UserId}", id);

        return Result.Success();
    }

    /// <inheritdoc />
    public async Task<Result> DeactivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deactivating user: {UserId}", id);

        var user = await _authWriteContext.Users
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user == null)
        {
            _logger.LogWarning("Deactivation failed - User not found: {UserId}", id);
            return Result.NotFound("User not found");
        }

        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        user.UpdatedBy = Guid.Empty; // TODO: Get from current user context

        // Revoke all active sessions and tokens
        var refreshTokens = await _authWriteContext.RefreshTokens
            .Where(rt => rt.UserId == id && !rt.IsRevoked)
            .ToListAsync(cancellationToken);

        foreach (var token in refreshTokens)
        {
            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow;
        }

        await _authWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User deactivated successfully: {UserId}", id);

        return Result.NoContent();
    }

    /// <inheritdoc />
    public async Task<Result> AssignRoleAsync(Guid userId, Guid roleId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Assigning role {RoleId} to user {UserId}", roleId, userId);

        // Step 1: Verify user exists
        var user = await _authReadContext.Users
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null)
        {
            _logger.LogWarning("Role assignment failed - User not found: {UserId}", userId);
            return Result.NotFound("User not found");
        }

        // Step 2: Verify role exists and is active
        var role = await _authReadContext.Roles
            .FirstOrDefaultAsync(r => r.Id == roleId && r.IsActive, cancellationToken);

        if (role == null)
        {
            _logger.LogWarning("Role assignment failed - Role not found or inactive: {RoleId}", roleId);
            return Result.NotFound("Role not found or inactive");
        }

        // Step 3: Validate role assignment permissions using role hierarchy
        var canAssignResult = await _roleHierarchyService.ValidateRoleAssignmentAsync(
            _currentUserContext.UserId,
            userId,
            roleId,
            cancellationToken);

        if (!canAssignResult.IsSuccess)
        {
            _logger.LogError("Role permission validation failed for user {UserId} trying to assign role {RoleName} to user {TargetUserId}",
                _currentUserContext.UserId, role.Name, userId);
            return Result.Failure(canAssignResult.Error ?? "Role permission validation failed");
        }

        if (!canAssignResult.Value)
        {
            _logger.LogWarning("User {UserId} does not have permission to assign role {RoleName} to user {TargetUserId}",
                _currentUserContext.UserId, role.Name, userId);
            return Result.Forbidden("Insufficient permissions to assign this role");
        }

        // Step 4: Enforce Spa Therapist gender requirement if applicable
        var isSpaTherapistRole = string.Equals(role.Name, RoleNames.SpaTherapist, StringComparison.OrdinalIgnoreCase)
                                 || string.Equals(role.Name, RoleNames.SpaStaff, StringComparison.OrdinalIgnoreCase);
        if (isSpaTherapistRole)
        {
            if (!user.Gender.HasValue || user.Gender.Value == Gender.Unknown)
            {
                return Result.BadRequest("User gender is required before assigning Spa Therapist role.");
            }
        }

        // Step 5: Check if user already has this role
        var existingUserRole = await _authReadContext.UserRoles
            .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId, cancellationToken);

        if (existingUserRole != null)
        {
            _logger.LogWarning("Role assignment failed - User already has role: {UserId}, {RoleId}", userId, roleId);
            return Result.Conflict("User already has this role");
        }

        // Step 5: Create user role assignment
        var userRole = new UserRole
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            RoleId = roleId,
            AssignedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            TenantId = user.TenantId ?? (_currentUserContext.TenantId != Guid.Empty ? _currentUserContext.TenantId : Guid.Empty),
            CreatedBy = _currentUserContext.UserId,
            UpdatedBy = _currentUserContext.UserId
        };

        _authWriteContext.UserRoles.Add(userRole);
        await _authWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Role assigned successfully: User {UserId}, Role {RoleName} ({RoleId})", userId, role.Name, roleId);

        return Result.Success();
    }

    /// <inheritdoc />
    public async Task<Result> RemoveRoleAsync(Guid userId, Guid roleId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Removing role {RoleId} from user {UserId}", roleId, userId);

        var userRole = await _authWriteContext.UserRoles
            .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId, cancellationToken);

        if (userRole == null)
        {
            _logger.LogWarning("Role removal failed - User role assignment not found: {UserId}, {RoleId}", userId, roleId);
            return Result.NotFound("User role assignment not found");
        }

        // Soft delete the user role using extension method
        userRole.SoftDelete(Guid.Empty); // TODO: Get from current user context

        await _authWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Role removed successfully: User {UserId}, Role {RoleId}", userId, roleId);

        return Result.NoContent();
    }

    /// <inheritdoc />
    public async Task<Result<IEnumerable<RoleResponse>>> GetUserRolesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting roles for user: {UserId}", userId);

        var userRoles = await _authReadContext.UserRoles
            .Include(ur => ur.Role)
                .ThenInclude(r => r.RolePermissions)
                    .ThenInclude(rp => rp.Permission)
            .Where(ur => ur.UserId == userId && ur.Role.IsActive)
            .Select(ur => ur.Role)
            .ToListAsync(cancellationToken);

        var roleResponses = userRoles.ToDto();
        return Result<IEnumerable<RoleResponse>>.Success(roleResponses);
    }

    /// <inheritdoc />
    public async Task<Result<List<RoleResponse>>> GetAssignableRolesAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting assignable roles for user {UserId}", _currentUserContext.UserId);

        var result = await _roleHierarchyService.GetUserManageableRolesAsync(_currentUserContext.UserId, cancellationToken);
        return result;
    }

    /// <inheritdoc />
    public async Task<Result<IEnumerable<UserResponse>>> GetManageableUsersAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting manageable users for current user: {UserId}", _currentUserContext.UserId);

        try
        {
            // Get current user's highest authority role using direct database query
            var currentUserRole = await _authReadContext.UserRoles
                .Include(ur => ur.Role)
                    .ThenInclude(r => r.Department)
                .Where(ur => ur.UserId == _currentUserContext.UserId && ur.Role.IsActive)
                .OrderBy(ur => ur.Role.HierarchyLevel) // Lowest number = highest authority
                .Select(ur => ur.Role)
                .FirstOrDefaultAsync(cancellationToken);

            if (currentUserRole == null)
            {
                _logger.LogWarning("No active roles found for current user: {UserId}", _currentUserContext.UserId);
                return Result<IEnumerable<UserResponse>>.Success(new List<UserResponse>());
            }

            // Get all users with their roles from the same tenant
            var allUsers = await _authReadContext.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.Department)
                .ToListAsync(cancellationToken);

            var manageableUsers = new List<UserResponse>();

            foreach (var user in allUsers)
            {
                // Skip current user
                if (user.Id == _currentUserContext.UserId) continue;

                // Check if current user can manage any of this user's roles
                var userRoles = user.UserRoles.Where(ur => ur.Role.IsActive).Select(ur => ur.Role);
                bool canManageUser = false;

                foreach (var userRole in userRoles)
                {
                    // Use existing role hierarchy validation logic
                    if (await _roleHierarchyService.CanManageRoleAsync(currentUserRole.Id, userRole.Id, cancellationToken))
                    {
                        canManageUser = true;
                        break;
                    }
                }

                if (canManageUser)
                {
                    manageableUsers.Add(user.ToDto());
                }
            }

            _logger.LogInformation("Found {Count} manageable users for current user: {UserId}",
                manageableUsers.Count, _currentUserContext.UserId);

            return Result<IEnumerable<UserResponse>>.Success(manageableUsers);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting manageable users for current user: {UserId}", _currentUserContext.UserId);
            return Result<IEnumerable<UserResponse>>.Failure($"Error getting manageable users: {ex.Message}");
        }
    }
}
