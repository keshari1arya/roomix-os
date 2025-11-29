using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RoomixOS.Api.Extensions;
using RoomixOS.Api.Middleware;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Auth.Services;
using RoomixOS.Application.GuestExperience.Interfaces;
using RoomixOS.Application.GuestExperience.Services;
using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Application.Hotels.Services;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Services;
using RoomixOS.Application.Tenant.Interfaces;
using RoomixOS.Application.Tenant.Services;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Application.Tenant.Subscription.Services;
using RoomixOS.Application.Auth.UserPreferences;
using RoomixOS.Application.Profile.Interfaces;
using RoomixOS.Application.Profile.Services;
using RoomixOS.Infrastructure.Assets;
using RoomixOS.Infrastructure.Authorization;
using RoomixOS.Infrastructure.Data.Seeders;
using RoomixOS.Infrastructure.Identity;
using RoomixOS.Infrastructure.Services;
using Serilog;
using System.Text;
using System.Text.Json;
using RoomixOS.Infrastructure.Data.Contexts;
using RoomixOS.Api.Tools;
using RoomixOS.Application.Spa.Interfaces;
using RoomixOS.Application.Spa.Services;
using RoomixOS.Application.Housekeeping.Interfaces;
using RoomixOS.Application.Housekeeping.Services;

// Check if this is a build-time OpenAPI generation request
await OpenApiGenerator.GenerateOpenApiSpecAsync(args);

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

// Add configuration
var configuration = builder.Configuration;

// Add Entity Framework DbContext and register all module-specific contexts
builder.Services.AddDatabaseServices(configuration);

// Register Application Services via extension
builder.Services.AddApplicationServices();

// Register Asset Services
builder.Services.AddAssetServices(configuration);

// Register Background Services
builder.Services.AddHostedService<RoomixOS.Api.Services.AssetCleanupBackgroundService>();

// Register Identity Services (JWT, CurrentUserContext, Caching)
builder.Services.AddIdentityServices();
// Add JWT Authentication
var jwtSettings = configuration.GetSection("JWT");
var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey not found");
var key = Encoding.ASCII.GetBytes(secretKey);

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// Add configuration
builder.Services.Configure<RoomixOS.Application.Common.Configuration.GuestAppConfiguration>(
    configuration.GetSection(RoomixOS.Application.Common.Configuration.GuestAppConfiguration.SectionName));

// Add Authorization with Feature Gates and Permission Policies
builder.Services.AddScoped<FeatureGateHandler>();

// Register permission handler
builder.Services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler, PermissionAuthorizationHandler>();

builder.Services.AddAuthorization(options =>
{
    // Configure all authorization policies via extension method
    options.ConfigureAuthorizationPolicies();
});

builder.Services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler, FeatureGateHandler>();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowedOrigins", policy =>
    {
        var origins = configuration.GetSection("CORS:Origins").Get<string[]>() ?? [];
        policy.WithOrigins(origins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// Add FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssembly(typeof(RoomixOS.Application.Auth.Validators.LoginRequestValidator).Assembly);

// Add Controllers and API documentation
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(new RoomixOS.Api.Converters.TimeOnlyJsonConverter());
    });

// Configure OpenAPI/Swagger
builder.Services.AddSwaggerGeneration();


// Add Health Checks
builder.Services.AddHealthChecks();


// <================================================================================================ Build the app ================================================================================================>

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwaggerDocumentation();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// Add global exception handling
app.UseGlobalExceptionHandler();

app.UseHttpsRedirection();
app.UseCors("AllowedOrigins");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

try
{
    Log.Information("Starting RoomixOS API");

    // Apply database migrations automatically
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        var logger = services.GetRequiredService<ILogger<Program>>();

        try
        {
            Log.Information("Applying database migrations...");
            var context = services.GetRequiredService<RoomixDbContext>();

            // Apply pending migrations
            if (context.Database.GetPendingMigrations().Any())
            {
                Log.Information("Found pending migrations, applying now...");
                await context.Database.MigrateAsync();
                Log.Information("Database migrations applied successfully");
            }
            else
            {
                Log.Information("No pending migrations found");
            }

            // Seed the database if enabled in configuration
            // Defaults to true in development, false in production unless explicitly enabled
            var enableSeeding = app.Configuration.GetValue<bool>("Database:EnableSeeding", app.Environment.IsDevelopment());
            if (enableSeeding)
            {
                Log.Information("Seeding database...");
                await DatabaseSeeder.SeedAsync(services, logger);
            }
            else
            {
                Log.Information("Database seeding is disabled in configuration");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "An error occurred while migrating or seeding the database");
            throw;
        }
    }

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "RoomixOS API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

// Make Program class accessible for integration tests
public partial class Program { }
