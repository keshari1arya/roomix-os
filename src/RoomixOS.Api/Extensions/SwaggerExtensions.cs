using Microsoft.OpenApi.Models;

namespace RoomixOS.Api.Extensions;

/// <summary>
/// Extension methods for configuring Swagger/OpenAPI
/// </summary>
public static class SwaggerExtensions
{
    /// <summary>
    /// Adds Swagger generation services to the dependency injection container
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddSwaggerGeneration(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(ConfigureSwaggerGen);

        return services;
    }

    /// <summary>
    /// Configures the Swagger UI middleware for the application
    /// </summary>
    /// <param name="app">The web application</param>
    /// <returns>The web application for chaining</returns>
    public static WebApplication UseSwaggerDocumentation(this WebApplication app)
    {
        // Always enable Swagger JSON endpoint (used by frontend API client generation)
        app.UseSwagger();

        // Only enable Swagger UI in development environment
        if (app.Environment.IsDevelopment())
        {
            app.UseSwaggerUI(ConfigureSwaggerUI);
        }

        return app;
    }

    private static void ConfigureSwaggerGen(Swashbuckle.AspNetCore.SwaggerGen.SwaggerGenOptions options)
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "RoomixOS API",
            Version = "v1",
            Description = "RoomixOS Hotel Management System API - A comprehensive solution for hotel operations management",
            Contact = new OpenApiContact
            {
                Name = "RoomixOS Support",
                Email = "support@roomixos.com",
                Url = new Uri("https://roomixos.com")
            },
            License = new OpenApiLicense
            {
                Name = "MIT License",
                Url = new Uri("https://opensource.org/licenses/MIT")
            }
        });

        // Add JWT Bearer authentication to Swagger
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter 'Bearer' followed by a space and your JWT token. Example: 'Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...'"
        });

        options.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    }

    private static void ConfigureSwaggerUI(Swashbuckle.AspNetCore.SwaggerUI.SwaggerUIOptions options)
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "RoomixOS API v1");
        options.RoutePrefix = "swagger";
        options.DocumentTitle = "RoomixOS API Documentation";
        options.DefaultModelsExpandDepth(-1);
        options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
        options.EnableDeepLinking();
        options.EnableValidator();
        options.EnableFilter();
    }
}
