using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Moq;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Infrastructure.Data.Contexts;
using RoomixOS.IntegrationTests.Helpers;
using System.Text;
using Testcontainers.PostgreSql;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace RoomixOS.IntegrationTests.Fixtures;

/// <summary>
/// Web application factory for integration tests with test database
/// </summary>
public sealed class RoomixOSWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer;
    private readonly Guid _testTenantId = Guid.Parse("0f1344e2-6cdd-4a36-ae7c-7ac0b4e9a452");
    private readonly Guid _testUserId = Guid.Parse("12345678-1234-1234-1234-123456789012");

    public RoomixOSWebApplicationFactory()
    {
        _dbContainer = new PostgreSqlBuilder()
            .WithDatabase("roomixos_integration_test")
            .WithUsername("integration_user")
            .WithPassword("integration_password")
            .WithCleanUp(true)
            .Build();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the existing database context registration
            var dbContextDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<RoomixDbContext>));
            if (dbContextDescriptor != null)
                services.Remove(dbContextDescriptor);

            var dbContextServiceDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(RoomixDbContext));
            if (dbContextServiceDescriptor != null)
                services.Remove(dbContextServiceDescriptor);

            // Remove existing ICurrentUserContext registrations
            var currentUserContextDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(ICurrentUserContext));
            if (currentUserContextDescriptor != null)
            {
                services.Remove(currentUserContextDescriptor);
            }

            // Add test-specific ICurrentUserContext that handles both registration and authenticated requests
            services.AddSingleton<ICurrentUserContext>(provider =>
            {
                var httpContextAccessor = provider.GetRequiredService<IHttpContextAccessor>();
                var serviceProvider = provider.GetRequiredService<IServiceProvider>();
                return new TestCurrentUserContext(httpContextAccessor, serviceProvider, _testTenantId);
            });

            // Add test database context
            services.AddDbContext<RoomixDbContext>(options =>
            {
                options.UseNpgsql(_dbContainer.GetConnectionString());
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
            });

            // Add JSON converters for tests
            services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new RoomixOS.Api.Converters.TimeOnlyJsonConverter());
            });

        });

        // Use test environment
        builder.UseEnvironment("Test");

        // Configure JWT settings to match the API configuration
        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JWT:SecretKey"] = "YourSuperSecretKeyForJWTTokenGeneration2024!",
                ["JWT:Issuer"] = "RoomixOS",
                ["JWT:Audience"] = "RoomixOS-API",
                ["JWT:ExpiryInMinutes"] = "60"
            });
        });
    }

    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();

        // Ensure database is created and migrated after container starts
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();
        await context.Database.EnsureCreatedAsync();

        // Seed essential data for tests
        await TestDatabaseSeeder.SeedEssentialDataAsync(context, _testTenantId);
    }

    public new async Task DisposeAsync()
    {
        await _dbContainer.StopAsync();
        await _dbContainer.DisposeAsync();
        await base.DisposeAsync();
    }
}

/// <summary>
/// Test-specific implementation of ICurrentUserContext that handles both registration and authenticated requests
/// </summary>
public class TestCurrentUserContext : ICurrentUserContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IServiceProvider _serviceProvider;
    private readonly Guid _testTenantId;

    public TestCurrentUserContext(IHttpContextAccessor httpContextAccessor, IServiceProvider serviceProvider, Guid testTenantId)
    {
        _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _testTenantId = testTenantId;
    }

    /// <inheritdoc />
    public Guid UserId
    {
        get
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (Guid.TryParse(userIdClaim, out var userId))
                return userId;

            // Fallback for registration (no JWT token)
            return Guid.Empty;
        }
    }

    /// <inheritdoc />
    public string Email
    {
        get
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
        }
    }

    /// <inheritdoc />
    public string FirstName
    {
        get
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.GivenName)?.Value ?? string.Empty;
        }
    }

    /// <inheritdoc />
    public string LastName
    {
        get
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Surname)?.Value ?? string.Empty;
        }
    }

    /// <inheritdoc />
    public string FullName
    {
        get
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;
        }
    }

    /// <inheritdoc />
    public Guid TenantId
    {
        get
        {
            var tenantIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("tenant_id")?.Value;
            if (Guid.TryParse(tenantIdClaim, out var tenantId))
                return tenantId;

            // Fallback for registration (no JWT token) - return test tenant ID
            return _testTenantId;
        }
    }

    /// <inheritdoc />
    public Guid? HotelId
    {
        get
        {
            var hotelIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("hotel_id")?.Value;
            if (string.IsNullOrEmpty(hotelIdClaim))
                return null;
            return Guid.TryParse(hotelIdClaim, out var hotelId) ? hotelId : null;
        }
    }

    /// <inheritdoc />
    public IEnumerable<string> Roles
    {
        get
        {
            return _httpContextAccessor.HttpContext?.User?.FindAll(ClaimTypes.Role)?.Select(c => c.Value) ?? Enumerable.Empty<string>();
        }
    }

    /// <inheritdoc />
    public async Task<IEnumerable<string>> GetPermissionsAsync(CancellationToken cancellationToken = default)
    {
        var roles = Roles.ToList();
        if (roles.Count == 0)
        {
            return [];
        }

        // Get the role permission cache service
        var cacheService = _serviceProvider.GetService<IRolePermissionCacheService>();
        if (cacheService != null)
        {
            return await cacheService.GetRolePermissionsAsync(roles, cancellationToken);
        }

        // No fallback - return empty if cache service unavailable
        return [];
    }

    /// <inheritdoc />
    public bool IsAuthenticated
    {
        get
        {
            return _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
        }
    }

    /// <inheritdoc />
    public bool HasRole(string role)
    {
        return _httpContextAccessor.HttpContext?.User?.IsInRole(role) ?? false;
    }

    /// <inheritdoc />
    public bool HasAnyRole(params string[] roles)
    {
        return roles.Any(role => HasRole(role));
    }
}
