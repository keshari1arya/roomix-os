using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using RoomixOS.IntegrationTests.Fixtures;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Application.Auth.Request;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.EntityFrameworkCore;
using RoomixOS.Infrastructure.Data.Contexts;
using Microsoft.AspNetCore.Http;
using Moq;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Infrastructure.Data;
using BCrypt.Net;
using RoomixOS.IntegrationTests.Helpers;

namespace RoomixOS.IntegrationTests.Base;

/// <summary>
/// Base class for controller integration tests with authentication and common utilities.
/// Uses the unified IntegrationTestFixture shared across ALL tests.
/// </summary>
[Collection("IntegrationTests")]
public abstract class BaseControllerIntegrationTest : BaseIntegrationTest
{
    protected readonly HttpClient Client;
    protected string? AccessToken { get; private set; }
    protected Guid TestUserId { get; private set; }
    protected Guid TestTenantId { get; private set; }

    protected BaseControllerIntegrationTest(IntegrationTestFixture fixture)
        : base(fixture)
    {
        // TestTenantId and TestUserId will be set after authentication
        TestTenantId = Guid.Empty;
        TestUserId = Guid.Empty;

        // Create client from the shared factory
        Client = fixture.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    /// <summary>
    /// Ensures essential seed data exists in the database before each test.
    /// This guarantees roles, permissions, and tenant data are available.
    /// </summary>
    protected async Task EnsureCleanDatabaseAsync()
    {
        // Ensure essential seed data exists (roles, permissions, tenant)
        // This is fast (~100ms) and ensures tests have the data they need
        await IntegrationFixture.EnsureSeedDataAsync();
    }

    /// <summary>
    /// Authenticates a user and sets the authorization header
    /// </summary>
    protected async Task AuthenticateAsync(string? email = null, string password = "TestPassword123!")
    {
        // Generate unique email if not provided
        email ??= $"test{Guid.NewGuid():N}@example.com";

        var loginRequest = new LoginRequest
        {
            Email = email,
            Password = password,
            RememberMe = false
        };

        var response = await Client.PostAsJsonAsync("/api/Auth/login", loginRequest);

        if (response.IsSuccessStatusCode)
        {
            var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();
            AccessToken = loginResponse?.AccessToken;

            if (!string.IsNullOrEmpty(AccessToken))
            {
                Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AccessToken);
                Console.WriteLine($"DEBUG: Authorization header set to: Bearer {AccessToken[..20]}...");

                // Extract user ID and tenant ID from JWT token
                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtToken = tokenHandler.ReadJwtToken(AccessToken);

                // Debug: Log all claims
                Console.WriteLine($"DEBUG: JWT Token Claims:");
                foreach (var claim in jwtToken.Claims)
                {
                    Console.WriteLine($"  {claim.Type}: {claim.Value}");
                }

                TestUserId = Guid.Parse(jwtToken.Claims.First(x => x.Type == "nameid").Value);

                // Handle case where tenant_id might be empty string
                var tenantIdClaim = jwtToken.Claims.FirstOrDefault(x => x.Type == "tenant_id")?.Value;
                if (!string.IsNullOrEmpty(tenantIdClaim))
                {
                    TestTenantId = Guid.Parse(tenantIdClaim);
                }
                else
                {
                    TestTenantId = Guid.Empty; // Default to empty GUID if no tenant ID
                }

                Console.WriteLine($"DEBUG: Extracted UserId: {TestUserId}, TenantId: {TestTenantId}");
            }
            else
            {
                Console.WriteLine("DEBUG: AccessToken is null or empty");
            }
        }
        else
        {
            Console.WriteLine($"DEBUG: Login failed with status: {response.StatusCode}");
            // If login fails, try to register the user first
            await CreateTestUserAsync(email, password);

            // Try login again
            response = await Client.PostAsJsonAsync("/api/Auth/login", loginRequest);

            if (response.IsSuccessStatusCode)
            {
                var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();
                AccessToken = loginResponse?.AccessToken;

                if (!string.IsNullOrEmpty(AccessToken))
                {
                    Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AccessToken);

                    // Extract user ID and tenant ID from JWT token
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var jwtToken = tokenHandler.ReadJwtToken(AccessToken);

                    TestUserId = Guid.Parse(jwtToken.Claims.First(x => x.Type == "nameid").Value);

                    // Handle case where tenant_id might be empty string
                    var tenantIdClaim = jwtToken.Claims.FirstOrDefault(x => x.Type == "tenant_id")?.Value;
                    if (!string.IsNullOrEmpty(tenantIdClaim))
                    {
                        TestTenantId = Guid.Parse(tenantIdClaim);
                    }
                    else
                    {
                        TestTenantId = Guid.Empty; // Default to empty GUID if no tenant ID
                    }

                    Console.WriteLine($"DEBUG: Extracted UserId: {TestUserId}, TenantId: {TestTenantId}");
                }
            }
        }
    }

    /// <summary>
    /// Creates a test user and returns the user ID
    /// </summary>
    protected async Task<Guid> CreateTestUserAsync(string? email = null, string password = "TestPassword123!")
    {
        // Generate unique email if not provided
        email ??= $"test{Guid.NewGuid():N}@example.com";

        var registerRequest = new RegisterUserRequest
        {
            Email = email,
            Password = password,
            ConfirmPassword = password,
            FirstName = "Test",
            LastName = "User",
            PhoneNumber = "+1234567890"
        };

        var response = await Client.PostAsJsonAsync("/api/Auth/register", registerRequest);
        response.StatusCode.Should().BeOneOf(System.Net.HttpStatusCode.Created, System.Net.HttpStatusCode.Conflict);

        if (response.IsSuccessStatusCode)
        {
            var userResponse = await response.Content.ReadFromJsonAsync<UserResponse>();
            return userResponse?.Id ?? Guid.Empty;
        }

        return Guid.Empty;
    }

    /// <summary>
    /// Creates a test hotel and returns the hotel ID
    /// </summary>
    protected async Task<Guid> CreateTestHotelAsync(string name = "Test Hotel")
    {
        Console.WriteLine("DEBUG: Creating test hotel");

        var hotelRequest = new
        {
            Name = name,
            Description = "A test hotel",
            Code = $"TEST{Guid.NewGuid():N}".Substring(0, 8).ToUpper(),
            Type = 1, // HotelType.Hotel
            StarRating = 4,
            AddressLine1 = "123 Test Street",
            AddressLine2 = "Suite 100",
            City = "Test City",
            State = "Test State",
            Country = "US",
            PostalCode = "12345",
            Latitude = 40.7128m,
            Longitude = -74.0060m,
            Phone = "+1234567890",
            Phone2 = "+1234567891",
            Email = "hotel@test.com",
            Website = "https://test.com",
            CheckInTime = "15:00:00",
            CheckOutTime = "11:00:00",
            Currency = "USD",
            TimeZone = "America/New_York",
            Services = 0, // ServiceDepartments.None
            ManagerName = "Test Manager",
            ManagerEmail = "manager@test.com",
            ManagerPhone = "+1234567892",
            LogoAssetId = (Guid?)null,
            BackgroundAssetId = (Guid?)null
        };

        var response = await Client.PostAsJsonAsync("/api/Hotel", hotelRequest);

        if (response.StatusCode != System.Net.HttpStatusCode.Created)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception($"Hotel creation failed with status {response.StatusCode}: {errorContent}");
        }

        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);

        var hotelResponse = await response.Content.ReadFromJsonAsync<JsonElement>();
        Console.WriteLine($"DEBUG: Hotel response type: {hotelResponse.GetType()}");
        Console.WriteLine($"DEBUG: Hotel response: {hotelResponse}");

        if (hotelResponse.TryGetProperty("id", out var idElement) &&
            Guid.TryParse(idElement.GetString(), out var hotelId))
        {
            Console.WriteLine($"DEBUG: Created hotel with ID: {hotelId}");
            return hotelId;
        }

        Console.WriteLine($"DEBUG: Failed to extract hotel ID from response");
        return Guid.Empty;
    }

    /// <summary>
    /// Creates a test hotel and associates it with the test user, granting access permissions.
    /// This is the preferred method for integration tests to avoid permission errors.
    /// </summary>
    protected async Task<Guid> CreateTestHotelWithPermissionsAsync(string name = "Test Hotel", Guid? userId = null, bool ensureSubscription = false)
    {
        // Ensure subscription if requested (needed for restaurant operations)
        if (ensureSubscription)
        {
            await EnsureTestSubscriptionWithRestaurantServicesAsync();
        }

        // Create the hotel via API
        var hotelId = await CreateTestHotelAsync(name);

        if (hotelId == Guid.Empty)
        {
            throw new InvalidOperationException("Failed to create hotel");
        }

        // Associate the hotel with the test user by setting User.HotelId
        var targetUserId = userId ?? TestUserId;

        if (targetUserId != Guid.Empty)
        {
            using var scope = IntegrationFixture.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

            var user = await context.Users
                .FirstOrDefaultAsync(u => u.Id == targetUserId);

            if (user != null)
            {
                user.HotelId = hotelId;
                user.UpdatedAt = DateTime.UtcNow;
                await context.SaveChangesAsync();

                Console.WriteLine($"DEBUG: Associated hotel {hotelId} with user {targetUserId}");
            }
            else
            {
                Console.WriteLine($"WARNING: User {targetUserId} not found, cannot associate hotel");
            }
        }

        return hotelId;
    }

    /// <summary>
    /// Ensures the current user's tenant has a subscription with RestaurantServices enabled.
    /// This is required for any restaurant-related operations in tests.
    /// </summary>
    protected async Task EnsureTestSubscriptionWithRestaurantServicesAsync()
    {
        if (TestTenantId == Guid.Empty)
        {
            Console.WriteLine("WARNING: TestTenantId is empty, cannot create subscription");
            return;
        }

        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        // Check if subscription already exists for this tenant
        var existingSubscription = await context.TenantSubscriptions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.TenantId == TestTenantId && s.DeletedAt == null);

        if (existingSubscription != null)
        {
            Console.WriteLine($"DEBUG: Subscription already exists for tenant {TestTenantId}");
            return;
        }

        // Create a package with RestaurantServices feature
        var packageId = Guid.NewGuid();
        var package = new RoomixOS.Domain.Tenant.Subscription.Entities.SubscriptionPackage
        {
            Id = packageId,
            Name = $"Test Package {Guid.NewGuid():N}",
            Description = "Test package with restaurant services",
            MonthlyPrice = 99.99m,
            Tier = RoomixOS.Domain.Tenant.Subscription.Enums.PackageTier.Professional,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.SubscriptionPackages.Add(package);

        // Add RestaurantServices feature to the package
        var restaurantFeature = new RoomixOS.Domain.Tenant.Subscription.Entities.PackageFeature
        {
            Id = Guid.NewGuid(),
            PackageId = packageId,
            FeatureType = RoomixOS.Domain.Tenant.Subscription.Enums.FeatureType.RestaurantServices,
            IsEnabled = true,
            CreatedAt = DateTime.UtcNow
        };

        context.PackageFeatures.Add(restaurantFeature);

        // Create subscription for the tenant
        var subscription = new RoomixOS.Domain.Tenant.Entities.TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = TestTenantId,
            PackageId = packageId,
            Status = RoomixOS.Domain.Tenant.Subscription.Enums.SubscriptionStatus.Active,
            StartDate = DateTime.UtcNow,
            EndDate = null,
            TrialEndDate = DateTime.UtcNow.AddDays(30),
            NextBillingDate = DateTime.UtcNow.AddMonths(1),
            MonthlyAmount = 99.99m,
            IsAutoRenewEnabled = true,
            PackageTier = RoomixOS.Domain.Tenant.Subscription.Enums.PackageTier.Professional,
            IsTrial = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = TestUserId != Guid.Empty ? TestUserId : Guid.Empty
        };

        context.TenantSubscriptions.Add(subscription);
        await context.SaveChangesAsync();

        Console.WriteLine($"DEBUG: Created subscription with RestaurantServices for tenant {TestTenantId}");
    }

    /// <summary>
    /// Creates a test restaurant and returns the restaurant ID
    /// </summary>
    protected async Task<Guid> CreateTestRestaurantAsync(Guid hotelId, string name = "Test Restaurant")
    {
        // Ensure subscription with RestaurantServices before creating restaurant
        await EnsureTestSubscriptionWithRestaurantServicesAsync();

        Console.WriteLine($"DEBUG: Creating restaurant for hotelId: {hotelId}");

        var restaurantRequest = new
        {
            Name = name,
            Description = "A test restaurant",
            Code = "TEST",
            Type = 1, // RestaurantType.MainDining = 1
            CuisineType = 1, // CuisineType.International = 1
            IsActive = true,
            OpeningTime = "07:00:00",
            ClosingTime = "22:00:00",
            OperatingDays = "Monday,Tuesday,Wednesday,Thursday,Friday,Saturday,Sunday",
            SeatingCapacity = 100,
            Location = "Ground Floor",
            ContactPhone = "+1234567890",
            ContactEmail = "restaurant@test.com",
            DisplayOrder = 1,
            AcceptsReservations = true,
            AllowsRoomService = true
        };

        var response = await Client.PostAsJsonAsync($"/api/hotels/{hotelId}/restaurants", restaurantRequest);

        if (response.StatusCode != System.Net.HttpStatusCode.Created)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception($"Restaurant creation failed with status {response.StatusCode}: {errorContent}");
        }

        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);

        var restaurantResponse = await response.Content.ReadFromJsonAsync<JsonElement>();
        if (restaurantResponse.TryGetProperty("id", out var idElement) &&
            Guid.TryParse(idElement.GetString(), out var restaurantId))
        {
            return restaurantId;
        }

        return Guid.Empty;
    }

    /// <summary>
    /// Asserts that the response has the expected status code
    /// </summary>
    protected static void AssertStatusCode(System.Net.HttpStatusCode expected, HttpResponseMessage response)
    {
        response.StatusCode.Should().Be(expected,
            $"Expected {expected} but got {response.StatusCode}. Response: {response.Content.ReadAsStringAsync().Result}");
    }

    /// <summary>
    /// Asserts that the response contains an error with the expected code
    /// </summary>
    protected static async Task AssertErrorResponseAsync(HttpResponseMessage response, string expectedErrorCode)
    {
        response.IsSuccessStatusCode.Should().BeFalse();

        var content = await response.Content.ReadAsStringAsync();
        var errorObject = JsonSerializer.Deserialize<JsonElement>(content);

        if (errorObject.TryGetProperty("errorCode", out var errorCodeElement))
        {
            errorCodeElement.GetString().Should().Be(expectedErrorCode);
        }
    }

    /// <summary>
    /// Asserts that the response is a successful JSON response
    /// </summary>
    protected static async Task<T> AssertSuccessResponseAsync<T>(HttpResponseMessage response)
    {
        response.IsSuccessStatusCode.Should().BeTrue();

        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            Converters = { new RoomixOS.Api.Converters.TimeOnlyJsonConverter() }
        });

        result.Should().NotBeNull();
        return result!;
    }

    /// <summary>
    /// Creates a JSON content from an object
    /// </summary>
    protected static StringContent CreateJsonContent<T>(T obj)
    {
        var json = JsonSerializer.Serialize(obj, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    /// <summary>
    /// Clears the authorization header
    /// </summary>
    protected void ClearAuthentication()
    {
        Client.DefaultRequestHeaders.Authorization = null;
        AccessToken = null;
    }

    /// <summary>
    /// Creates a test user and returns user, hotel, and restaurant IDs
    /// </summary>
    protected async Task<(Guid userId, Guid hotelId, Guid restaurantId)> CreateTestUserAndRestaurantAsync(string? email = null, string password = "TestPassword123!")
    {
        // Generate unique email if not provided
        email ??= $"test{Guid.NewGuid():N}@example.com";

        var userId = await CreateTestUserAsync(email, password);
        var hotelId = await CreateTestHotelWithPermissionsAsync(userId: userId);
        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        return (userId, hotelId, restaurantId);
    }

    /// <summary>
    /// Sets up a complete test environment with user, hotel, and restaurant
    /// </summary>
    protected async Task<(Guid userId, Guid hotelId, Guid restaurantId)> SetupCompleteTestEnvironmentAsync()
    {
        // Generate unique email for this test
        var email = $"test{Guid.NewGuid():N}@example.com";
        var password = "TestPassword123!";

        // Create user
        var userId = await CreateTestUserAsync(email, password);

        // Authenticate initially
        await AuthenticateAsync(email, password);

        // Create subscription with RestaurantServices feature (required for restaurant operations)
        await CreateTestSubscriptionViaApiAsync(userEmail: email);

        // Create hotel with permissions (associates hotel with user)
        var hotelId = await CreateTestHotelWithPermissionsAsync(userId: userId);

        // Re-authenticate to get a new token with hotel_id claim
        await AuthenticateAsync(email, password);

        // Create restaurant
        var restaurantId = await CreateTestRestaurantAsync(hotelId);

        return (userId, hotelId, restaurantId);
    }

    /// <summary>
    /// Gets a role ID by name from the database.
    /// Automatically ensures seed data exists before querying.
    /// </summary>
    protected async Task<Guid> GetRoleIdByName(string roleName)
    {
        // Ensure seed data exists before querying (idempotent operation)
        await IntegrationFixture.EnsureSeedDataAsync();

        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        var role = await context.Roles
            .Where(r => r.Name == roleName)
            .FirstOrDefaultAsync();

        if (role == null)
        {
            throw new InvalidOperationException($"Role '{roleName}' not found in database");
        }

        return role.Id;
    }

    /// <summary>
    /// Creates a test user with a specific role
    /// </summary>
    protected async Task<Guid> CreateTestUserWithRoleAsync(Guid roleId, string? email = null, string password = "TestPassword123!", Guid? tenantId = null)
    {
        email ??= $"test{Guid.NewGuid():N}@example.com";

        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        var userId = Guid.NewGuid();
        // Use the provided tenant ID or create a unique tenant for this test
        // This ensures each test has its own tenant, preventing subscription conflicts
        Guid testTenantId;
        if (tenantId.HasValue)
        {
            testTenantId = tenantId.Value;
        }
        else
        {
            // Create a unique tenant for this test
            testTenantId = Guid.NewGuid();
            var tenant = new RoomixOS.Domain.Tenant.Entities.Tenant
            {
                Id = testTenantId,
                Name = $"Test Tenant {testTenantId:N}",
                Domain = $"test-{testTenantId:N}",
                Status = RoomixOS.Domain.Tenant.Enums.TenantStatus.Active,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.Tenants.Add(tenant);
            await context.SaveChangesAsync();
        }
        var user = new User
        {
            Id = userId,
            Email = email,
            FirstName = "Test",
            LastName = "User",
            PhoneNumber = "+1234567890",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            PasswordSalt = "",
            IsActive = true,
            IsEmailVerified = true,
            TenantId = testTenantId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.Empty,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = Guid.Empty
        };

        context.Users.Add(user);

        // Add user role
        var userRole = new UserRole
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            RoleId = roleId,
            TenantId = testTenantId,
            AssignedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.Empty,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = Guid.Empty
        };

        context.UserRoles.Add(userRole);

        // Add user preferences
        var userPreferences = new UserPreference
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TenantId = testTenantId,
            Language = "en",
            Theme = "light",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.Empty,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = Guid.Empty
        };

        context.UserPreferences.Add(userPreferences);

        await context.SaveChangesAsync();
        return userId;
    }

    /// <summary>
    /// Creates a test menu for a restaurant
    /// </summary>
    protected async Task<Guid> CreateTestMenuAsync(Guid restaurantId, string name = "Test Menu")
    {
        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        // Get restaurant to find HotelId
        // Use IgnoreQueryFilters to bypass tenant filter when finding restaurant
        // The restaurant was created via API with the correct TenantId, but we need to find it
        // regardless of the current user context in the test helper
        var restaurant = await context.Restaurants
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.Id == restaurantId);
        
        if (restaurant == null)
        {
            throw new InvalidOperationException($"Restaurant {restaurantId} not found. Cannot create menu without restaurant.");
        }

        var menu = new RoomixOS.Domain.Restaurant.Entities.Menu
        {
            Id = Guid.NewGuid(),
            HotelId = restaurant.HotelId, // Menu requires HotelId
            RestaurantId = restaurantId,
            Name = name,
            Description = "Test menu description",
            Type = RoomixOS.Domain.Restaurant.Enums.MenuType.Breakfast,
            IsActive = true,
            DisplayOrder = 1,
            CreatedAt = DateTime.UtcNow,
            TenantId = TestTenantId != Guid.Empty ? TestTenantId : restaurant.TenantId // Use TestTenantId if set, otherwise restaurant's TenantId
        };

        context.Menus.Add(menu);
        await context.SaveChangesAsync();
        return menu.Id;
    }

    /// <summary>
    /// Creates a test menu item for a menu
    /// </summary>
    protected async Task<Guid> CreateTestMenuItemAsync(Guid menuId, string name = "Test Item")
    {
        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        // Get menu to find HotelId and RestaurantId
        // Use IgnoreQueryFilters to bypass tenant filter when finding menu
        var menu = await context.Menus
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(m => m.Id == menuId);
        
        if (menu == null)
        {
            throw new InvalidOperationException($"Menu {menuId} not found. Cannot create menu item without menu.");
        }

        // Get or create a default category for the menu
        var category = await context.MenuCategories
            .FirstOrDefaultAsync(c => c.MenuId == menuId && c.DeletedAt == null);
        
        Guid categoryId;
        if (category == null)
        {
            // Create a default category
            category = new RoomixOS.Domain.Restaurant.Entities.MenuCategory
            {
                Id = Guid.NewGuid(),
                MenuId = menuId,
                HotelId = menu.HotelId,
                RestaurantId = menu.RestaurantId,
                Name = "Default Category",
                DisplayOrder = 1,
                CreatedAt = DateTime.UtcNow,
                TenantId = menu.TenantId
            };
            context.MenuCategories.Add(category);
            await context.SaveChangesAsync();
            categoryId = category.Id;
        }
        else
        {
            categoryId = category.Id;
        }

        var menuItem = new RoomixOS.Domain.Restaurant.Entities.MenuItem
        {
            Id = Guid.NewGuid(),
            MenuId = menuId,
            MenuCategoryId = categoryId,
            HotelId = menu.HotelId, // MenuItem requires HotelId
            RestaurantId = menu.RestaurantId, // MenuItem requires RestaurantId
            Name = name,
            Description = "Test item description",
            BasePrice = 10.00m,
            RoomServicePrice = 12.00m,
            IsAvailable = true,
            StockQuantity = 100,
            DisplayOrder = 1,
            CreatedAt = DateTime.UtcNow,
            TenantId = TestTenantId != Guid.Empty ? TestTenantId : menu.TenantId // Use TestTenantId if set, otherwise menu's TenantId
        };

        context.MenuItems.Add(menuItem);
        await context.SaveChangesAsync();
        return menuItem.Id;
    }

    /// <summary>
    /// Creates a test order
    /// </summary>
    protected async Task<Guid> CreateTestOrderAsync(Guid hotelId, Guid restaurantId, Guid menuId)
    {
        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        // Get restaurant to find TenantId
        // Use IgnoreQueryFilters to bypass tenant filter when finding restaurant
        var restaurant = await context.Restaurants
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.Id == restaurantId);
        
        if (restaurant == null)
        {
            throw new InvalidOperationException($"Restaurant {restaurantId} not found. Cannot create order without restaurant.");
        }

        var order = new RoomixOS.Domain.Restaurant.Entities.RestaurantOrder
        {
            Id = Guid.NewGuid(),
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            Notes = $"Test order {DateTime.UtcNow:yyyyMMddHHmmss}",
            OrderType = RoomixOS.Domain.Restaurant.Enums.OrderType.RoomService,
            Status = RoomixOS.Domain.Restaurant.Enums.OrderStatus.Pending,
            TotalAmount = 25.00m,
            CurrencyCode = "USD",
            PlacedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            TenantId = TestTenantId != Guid.Empty ? TestTenantId : restaurant.TenantId // Use TestTenantId if set, otherwise restaurant's TenantId
        };

        context.RestaurantOrders.Add(order);
        await context.SaveChangesAsync();
        return order.Id;
    }

    /// <summary>
    /// Updates an order status
    /// </summary>
    protected async Task UpdateOrderStatusAsync(Guid orderId, RoomixOS.Domain.Restaurant.Enums.OrderStatus status)
    {
        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        var order = await context.RestaurantOrders.FindAsync(orderId);
        if (order != null)
        {
            order.Status = status;
            order.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Gets role ID by name (alias for GetRoleIdByName)
    /// </summary>
    protected async Task<Guid> GetRoleIdAsync(string roleName)
    {
        return await GetRoleIdByName(roleName);
    }

    /// <summary>
    /// Creates a test role
    /// </summary>
    protected async Task<Guid> CreateTestRoleAsync(string name = "Test Role")
    {
        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        // Make role name unique to avoid duplicate key violations
        var uniqueName = $"{name}_{Guid.NewGuid():N}";

        var role = new Role
        {
            Id = Guid.NewGuid(),
            Name = uniqueName,
            Description = "Test role description",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Roles.Add(role);
        await context.SaveChangesAsync();
        return role.Id;
    }

    /// <summary>
    /// Gets test tenant ID (returns the current TestTenantId)
    /// </summary>
    protected Task<Guid> GetTestTenantIdAsync()
    {
        return Task.FromResult(TestTenantId);
    }

    /// <summary>
    /// Creates a test room for a hotel
    /// </summary>
    protected async Task<Guid> CreateTestRoomAsync(Guid hotelId, string roomNumber = "101")
    {
        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        var room = new RoomixOS.Domain.Hotels.Entities.Room
        {
            Id = Guid.NewGuid(),
            HotelId = hotelId,
            Number = roomNumber,
            Type = RoomixOS.Domain.Hotels.Enums.RoomType.Standard,
            BaseRate = 100.00m,
            IsActive = true,
            AmenitiesFlags = RoomixOS.Domain.Hotels.Enums.RoomAmenity.WiFi,
            CreatedAt = DateTime.UtcNow,
            TenantId = TestTenantId
        };

        context.Rooms.Add(room);
        await context.SaveChangesAsync();
        return room.Id;
    }

    /// <summary>
    /// Creates a test QR code for a room
    /// </summary>
    protected async Task<Guid> CreateTestQRCodeAsync(Guid roomId, string pin = "1234")
    {
        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        var qrAccess = new RoomixOS.Domain.GuestExperience.Entities.QRAccess
        {
            Id = Guid.NewGuid(),
            HotelId = TestTenantId, // Using TestTenantId as HotelId for simplicity
            RoomId = roomId,
            RoomNumber = "101",
            QRCodeId = Guid.NewGuid().ToString(),
            QRCodeData = Guid.NewGuid().ToString(),
            QRCodeUrl = $"https://roomixos.com/qr/{Guid.NewGuid()}",
            SecretKey = Guid.NewGuid().ToString(),
            GeneratedAt = DateTime.UtcNow,
            Status = RoomixOS.Domain.GuestExperience.Enums.QRCodeStatus.Active,
            CreatedAt = DateTime.UtcNow,
            TenantId = TestTenantId
        };

        context.QRAccess.Add(qrAccess);
        await context.SaveChangesAsync();
        return qrAccess.Id;
    }

    /// <summary>
    /// Creates a test guest session
    /// </summary>
    protected async Task<Guid> CreateTestGuestSessionAsync(Guid guestId, Guid roomId, Guid? hotelId = null)
    {
        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        // Get hotel ID from room if not provided
        if (!hotelId.HasValue)
        {
            var room = await context.Rooms.FindAsync(roomId);
            hotelId = room?.HotelId;
        }

        var session = new RoomixOS.Domain.GuestExperience.Entities.GuestLoginSession
        {
            Id = Guid.NewGuid(),
            GuestId = guestId,
            RoomId = roomId,
            HotelId = hotelId ?? Guid.Empty,
            Status = RoomixOS.Domain.GuestExperience.Enums.SessionStatus.Active,
            ExpiresAt = DateTime.UtcNow.AddHours(24),
            CreatedAt = DateTime.UtcNow,
            TenantId = TestTenantId
        };

        context.GuestLoginSessions.Add(session);
        await context.SaveChangesAsync();
        return session.Id;
    }

    /// <summary>
    /// Creates a test guest
    /// </summary>
    protected async Task<Guid> CreateTestGuestAsync(Guid? guestId = null, string firstName = "Test", string lastName = "Guest")
    {
        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        var guest = new RoomixOS.Domain.GuestExperience.Entities.Guest
        {
            Id = guestId ?? Guid.NewGuid(),
            FirstName = firstName,
            LastName = lastName,
            Email = $"{firstName.ToLower()}.{lastName.ToLower()}@example.com",
            PhoneNumber = "+1234567890",
            IsCheckedIn = true,
            CreatedAt = DateTime.UtcNow,
            TenantId = TestTenantId
        };

        context.Guests.Add(guest);
        await context.SaveChangesAsync();
        return guest.Id;
    }

    /// <summary>
    /// Creates a test menu category
    /// </summary>
    protected async Task<Guid> CreateTestMenuCategoryAsync(Guid menuId, string name = "Test Category")
    {
        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        var category = new RoomixOS.Domain.Restaurant.Entities.MenuCategory
        {
            Id = Guid.NewGuid(),
            MenuId = menuId,
            Name = name,
            Description = "Test category description",
            DisplayOrder = 1,
            CreatedAt = DateTime.UtcNow,
            TenantId = TestTenantId
        };

        context.MenuCategories.Add(category);
        await context.SaveChangesAsync();
        return category.Id;
    }

    /// <summary>
    /// Gets test package ID
    /// </summary>
    protected async Task<Guid> GetTestPackageIdAsync()
    {
        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        var package = new RoomixOS.Domain.Tenant.Subscription.Entities.SubscriptionPackage
        {
            Id = Guid.NewGuid(),
            Name = $"Test Package {Guid.NewGuid():N}",
            Description = "Test package description",
            MonthlyPrice = 99.99m,
            Tier = RoomixOS.Domain.Tenant.Subscription.Enums.PackageTier.Enterprise,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.SubscriptionPackages.Add(package);
        await context.SaveChangesAsync();
        return package.Id;
    }

    /// <summary>
    /// Creates a test package with specified tier
    /// </summary>
    protected async Task<Guid> CreateTestPackageAsync(RoomixOS.Domain.Tenant.Subscription.Enums.PackageTier tier)
    {
        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        // Check if a package with this tier already exists
        var existingPackage = await context.SubscriptionPackages
            .FirstOrDefaultAsync(p => p.Tier == tier);

        if (existingPackage != null)
        {
            return existingPackage.Id;
        }

        var package = new RoomixOS.Domain.Tenant.Subscription.Entities.SubscriptionPackage
        {
            Id = Guid.NewGuid(),
            Name = $"Test Package {Guid.NewGuid():N}",
            Description = "Test package description",
            MonthlyPrice = 99.99m,
            Tier = tier,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            context.SubscriptionPackages.Add(package);
            await context.SaveChangesAsync();
            return package.Id;
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException pgEx && pgEx.SqlState == "23505")
        {
            // Unique constraint violation - package was created by another test
            // Retry getting the existing package
            var retryPackage = await context.SubscriptionPackages
                .FirstOrDefaultAsync(p => p.Tier == tier);
            if (retryPackage != null)
            {
                return retryPackage.Id;
            }
            throw; // Re-throw if we can't find it
        }
    }

    /// <summary>
    /// Creates a mock IFormFile for testing
    /// </summary>
    protected IFormFile CreateMockFormFile(string fileName = "test-image.jpg", string contentType = "image/jpeg")
    {
        var fileContent = new byte[] { 1, 2, 3, 4, 5 };
        var stream = new MemoryStream(fileContent);

        var mockFile = new Mock<IFormFile>();
        mockFile.Setup(f => f.FileName).Returns(fileName);
        mockFile.Setup(f => f.ContentType).Returns(contentType);
        mockFile.Setup(f => f.Length).Returns(fileContent.Length);
        mockFile.Setup(f => f.OpenReadStream()).Returns(stream);

        return mockFile.Object;
    }

    /// <summary>
    /// Creates an expired guest session for testing
    /// </summary>
    protected async Task<Guid> CreateTestExpiredGuestSessionAsync(Guid guestId, Guid roomId)
    {
        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        var session = new RoomixOS.Domain.GuestExperience.Entities.GuestLoginSession
        {
            Id = Guid.NewGuid(),
            GuestId = guestId,
            RoomId = roomId,
            ExpiresAt = DateTime.UtcNow.AddHours(-1), // Expired
            CreatedAt = DateTime.UtcNow,
            TenantId = TestTenantId
        };

        context.GuestLoginSessions.Add(session);
        await context.SaveChangesAsync();
        return session.Id;
    }

    /// <summary>
    /// Gets guest ID from session
    /// </summary>
    protected async Task<Guid> GetGuestIdFromSessionAsync(Guid sessionId)
    {
        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        var session = await context.GuestLoginSessions
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        return session?.GuestId ?? Guid.Empty;
    }

    /// <summary>
    /// Creates a test asset
    /// </summary>
    protected async Task<Guid> CreateTestAssetAsync(string type = "hotel-logo", string category = "hotel", Guid? entityId = null)
    {
        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        var asset = new RoomixOS.Domain.Assets.Entities.Asset
        {
            Id = Guid.NewGuid(),
            TenantId = TestTenantId,
            FileName = "test-asset.jpg",
            StorageKey = $"test/{Guid.NewGuid()}/test-asset.jpg",
            ContentType = "image/jpeg",
            SizeInBytes = 1024,
            Type = type,
            Category = category,
            EntityId = entityId ?? Guid.NewGuid(),
            AltText = "Test asset",
            IsPublic = true,
            Status = "Active",
            HasThumbnail = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = TestUserId,
            UpdatedBy = TestUserId
        };

        context.Assets.Add(asset);
        await context.SaveChangesAsync();
        return asset.Id;
    }

    /// <summary>
    /// Creates a test guest order
    /// </summary>
    protected async Task<Guid> CreateTestGuestOrderAsync(Guid guestId)
    {
        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        // Note: This method creates entities directly in the database
        // It should only be used when you don't need API-level validation
        // For integration tests, prefer creating via API after proper authentication

        // Get hotel and restaurant from database or create them with permissions
        var hotelId = await CreateTestHotelWithPermissionsAsync();

        // Re-authenticate to get hotel_id claim if needed
        // Note: This method is typically called after authentication is already set up

        var restaurantId = await CreateTestRestaurantAsync(hotelId);
        var menuId = await CreateTestMenuAsync(restaurantId);
        var orderId = await CreateTestOrderAsync(hotelId, restaurantId, menuId);

        // Create a GuestCart that has been ordered (IsOrdered = true)
        var guestCart = new RoomixOS.Domain.GuestExperience.Entities.GuestCart
        {
            Id = Guid.NewGuid(),
            GuestId = guestId,
            HotelId = hotelId,
            MenuId = menuId,
            RestaurantOrderId = orderId,
            OrderNumber = $"ORD-{orderId:N}",
            IsOrdered = true,
            OrderedAt = DateTime.UtcNow,
            SpecialInstructions = "Test order",
            TenantId = TestTenantId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.GuestCarts.Add(guestCart);
        await context.SaveChangesAsync();

        return orderId;
    }

    /// <summary>
    /// Gets test subscription ID
    /// </summary>
    protected async Task<Guid> GetTestSubscriptionIdAsync()
    {
        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        var packageId = await GetTestPackageIdAsync();
        var subscription = new RoomixOS.Domain.Tenant.Entities.TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = TestTenantId,
            PackageId = packageId,
            Status = RoomixOS.Domain.Tenant.Subscription.Enums.SubscriptionStatus.Active,
            StartDate = DateTime.UtcNow,
            EndDate = null,
            TrialEndDate = DateTime.UtcNow.AddDays(30),
            NextBillingDate = DateTime.UtcNow.AddMonths(1),
            MonthlyAmount = 99.99m,
            IsAutoRenewEnabled = true,
            PackageTier = RoomixOS.Domain.Tenant.Subscription.Enums.PackageTier.Enterprise,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.Empty
        };

        context.TenantSubscriptions.Add(subscription);
        await context.SaveChangesAsync();
        return subscription.Id;
    }

    /// <summary>
    /// Gets the email address for a user ID
    /// </summary>
    protected async Task<string> GetUserEmailAsync(Guid userId)
    {
        using var scope = IntegrationFixture.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();
        var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        return user?.Email ?? $"test{Guid.NewGuid():N}@example.com";
    }

    /// <summary>
    /// Creates a test subscription for the current tenant via the API
    /// </summary>
    protected async Task<Guid> CreateTestSubscriptionViaApiAsync(RoomixOS.Domain.Tenant.Subscription.Enums.PackageTier tier = RoomixOS.Domain.Tenant.Subscription.Enums.PackageTier.Professional, string? userEmail = null)
    {
        // Ensure package exists
        await CreateTestPackageAsync(tier);

        var purchaseRequest = new
        {
            PackageTier = tier,
            BillingFirstName = "Test",
            BillingLastName = "User",
            BillingEmail = $"billing{Guid.NewGuid():N}@example.com",
            BillingAddress = "123 Test Street",
            BillingCity = "Test City",
            BillingState = "TS",
            BillingCountry = "USA",
            BillingPostalCode = "12345",
            StartWithTrial = true,
            TrialDays = 30
        };

        var response = await Client.PostAsJsonAsync("/api/Tenant/Subscription/purchase", purchaseRequest);
        
        if (response.IsSuccessStatusCode)
        {
            var subscriptionResponse = await response.Content.ReadFromJsonAsync<RoomixOS.Application.Tenant.Subscription.Response.SubscriptionPurchaseResponse>();
            var subscriptionId = subscriptionResponse?.Subscription?.Id ?? Guid.Empty;
            if (subscriptionId != Guid.Empty)
            {
                // Re-authenticate to get a new token with the updated tenant ID
                // The purchase creates a new tenant and updates the user's TenantId,
                // so we need a fresh token to access the subscription
                var currentEmail = userEmail ?? (TestUserId != Guid.Empty ? 
                    (await GetUserEmailAsync(TestUserId)) : 
                    $"test{Guid.NewGuid():N}@example.com");
                await AuthenticateAsync(currentEmail, "TestPassword123!");
                
                return subscriptionId;
            }
        }
        else
        {
            // If purchase failed, check if subscription already exists
            var errorContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"DEBUG: Purchase subscription failed with status {response.StatusCode}: {errorContent}");
            
            // If it's a conflict (subscription already exists), try to get the current one
            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                // Re-authenticate first to ensure we have the correct tenant ID
                var currentEmail = userEmail ?? (TestUserId != Guid.Empty ? 
                    (await GetUserEmailAsync(TestUserId)) : 
                    $"test{Guid.NewGuid():N}@example.com");
                await AuthenticateAsync(currentEmail, "TestPassword123!");
                
                var getResponse = await Client.GetAsync("/api/Tenant/Subscription/current");
                if (getResponse.IsSuccessStatusCode)
                {
                    var currentSubscription = await getResponse.Content.ReadFromJsonAsync<RoomixOS.Application.Tenant.Subscription.Response.TenantSubscriptionResponse>();
                    return currentSubscription?.Id ?? Guid.Empty;
                }
            }
        }

        // Last resort: try to get current subscription (re-authenticate first)
        var currentEmail2 = userEmail ?? (TestUserId != Guid.Empty ? 
            (await GetUserEmailAsync(TestUserId)) : 
            $"test{Guid.NewGuid():N}@example.com");
        await AuthenticateAsync(currentEmail2, "TestPassword123!");
        
        var finalGetResponse = await Client.GetAsync("/api/Tenant/Subscription/current");
        if (finalGetResponse.IsSuccessStatusCode)
        {
            var currentSubscription = await finalGetResponse.Content.ReadFromJsonAsync<RoomixOS.Application.Tenant.Subscription.Response.TenantSubscriptionResponse>();
            return currentSubscription?.Id ?? Guid.Empty;
        }

        // If we get here, subscription creation failed
        throw new InvalidOperationException($"Failed to create subscription. Purchase response: {response.StatusCode}, Get current response: {finalGetResponse.StatusCode}");
    }

    public new void Dispose()
    {
        Client?.Dispose();
        base.Dispose();
    }
}
