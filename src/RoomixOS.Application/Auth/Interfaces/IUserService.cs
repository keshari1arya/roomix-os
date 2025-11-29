using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Application.Common;

namespace RoomixOS.Application.Auth.Interfaces;

public interface IUserService
{
    /// <summary>
    /// Get a user by their ID
    /// </summary>
    /// <param name="id">The ID of the user</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The user</returns> 
    Task<Result<UserResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get users by their IDs
    /// </summary>
    /// <param name="ids">The IDs of the users</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The users</returns>
    Task<Result<IEnumerable<UserResponse>>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get a user by their email
    /// </summary>
    /// <param name="email">The email of the user</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The user</returns>
    Task<Result<UserResponse>> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all users
    /// </summary>
    /// <param name="page">The page number</param>
    /// <param name="pageSize">The page size</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The users</returns>
    Task<Result<IEnumerable<UserResponse>>> GetAllAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get users by hotel
    /// </summary>
    /// <param name="hotelId">The ID of the hotel</param>
    /// <param name="page">The page number</param>
    /// <param name="pageSize">The page size</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The users</returns>
    Task<Result<IEnumerable<UserResponse>>> GetByHotelAsync(Guid hotelId, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a new user with role assignment
    /// </summary>
    /// <param name="request">The request</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The user</returns>
    Task<Result<UserResponse>> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Update a user
    /// </summary>
    /// <param name="id">The ID of the user</param>
    /// <param name="request">The request</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The user</returns>
    Task<Result<UserResponse>> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete a user
    /// </summary>
    /// <param name="id">The ID of the user</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The result</returns>
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if a user exists
    /// </summary>
    /// <param name="id">The ID of the user</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The result</returns>
    Task<Result<bool>> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if an email exists
    /// </summary>
    /// <param name="email">The email</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The result</returns>
    Task<Result<bool>> EmailExistsAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Activate a user
    /// </summary>
    /// <param name="id">The ID of the user</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The result</returns>
    Task<Result> ActivateAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deactivate a user
    /// </summary>
    /// <param name="id">The ID of the user</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The result</returns>
    Task<Result> DeactivateAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Assign a role to a user (with hierarchy validation)
    /// </summary>
    /// <param name="userId">The ID of the user</param>
    /// <param name="roleId">The ID of the role</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The result</returns>
    Task<Result> AssignRoleAsync(Guid userId, Guid roleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Remove a role from a user
    /// </summary>
    /// <param name="userId">The ID of the user</param>
    /// <param name="roleId">The ID of the role</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The result</returns>
    Task<Result> RemoveRoleAsync(Guid userId, Guid roleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the roles of a user
    /// </summary>
    /// <param name="userId">The ID of the user</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The roles</returns>
    Task<Result<IEnumerable<RoleResponse>>> GetUserRolesAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets roles that the current user can assign to other users
    /// </summary>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>List of role names that can be assigned</returns>
    Task<Result<List<RoleResponse>>> GetAssignableRolesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Get users that the current user can manage based on role hierarchy (subordinates only)
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of manageable users (subordinates only)</returns>
    Task<Result<IEnumerable<UserResponse>>> GetManageableUsersAsync(CancellationToken cancellationToken = default);
}
