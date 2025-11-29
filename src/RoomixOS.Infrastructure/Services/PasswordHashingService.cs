using Microsoft.Extensions.Configuration;
using RoomixOS.Application.Auth.Interfaces;

namespace RoomixOS.Infrastructure.Services;

/// <summary>
/// Password hashing service implementation using BCrypt for secure password hashing and verification
/// </summary>
public sealed class PasswordHashingService : IPasswordHashingService
{
    private readonly int _workFactor;

    public PasswordHashingService(IConfiguration configuration)
    {
        // BCrypt work factor (cost) - higher is more secure but slower
        // 12 is a good balance between security and performance in 2024
        var workFactorStr = configuration["Security:BCrypt:WorkFactor"];
        _workFactor = int.TryParse(workFactorStr, out var factor) ? factor : 12;
    }

    /// <inheritdoc />
    public string HashPassword(string password)
    {
        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("Password cannot be null or empty", nameof(password));

        return BCrypt.Net.BCrypt.HashPassword(password, _workFactor);
    }

    /// <inheritdoc />
    public bool VerifyPassword(string password, string hashedPassword)
    {
        if (string.IsNullOrEmpty(password))
            return false;
        
        if (string.IsNullOrEmpty(hashedPassword))
            return false;

        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
        catch
        {
            // BCrypt.Verify can throw exceptions for invalid hashes
            return false;
        }
    }

    /// <inheritdoc />
    public bool NeedsRehashing(string hash)
    {
        if (string.IsNullOrEmpty(hash))
            return true;

        // For now, we'll keep it simple and not rehash unless the hash is invalid
        // In a production environment, you might want to implement proper cost checking
        return false;
    }

    /// <inheritdoc />
    public string RehashPassword(string password, string currentHash)
    {
        if (!VerifyPassword(password, currentHash))
            throw new ArgumentException("Password does not match current hash");

        return HashPassword(password);
    }
}
