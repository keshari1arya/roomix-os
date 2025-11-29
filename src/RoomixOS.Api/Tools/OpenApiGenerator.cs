using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Extensions;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Swagger;
using System.Text.Json;

namespace RoomixOS.Api.Tools;

/// <summary>
/// Build-time OpenAPI specification generator
/// </summary>
public static class OpenApiGenerator
{
    /// <summary>
    /// Generates OpenAPI specification without starting the web server
    /// Usage: dotnet run --project RoomixOS.Api.csproj -- generate-openapi [output-path]
    /// </summary>
    /// <param name="args">Command line arguments</param>
    /// <param name="outputPath">Output file path for the OpenAPI JSON</param>
    /// <returns>Task representing the async operation</returns>
    public static async Task GenerateOpenApiSpecAsync(string[] args, string? outputPath = null)
    {
        // Parse arguments
        if (args.Length > 0 && args[0] == "generate-openapi")
        {
            outputPath = args.Length > 1 ? args[1] : outputPath;
            await GenerateSpecificationAsync(outputPath);
            Environment.Exit(0);
        }
    }
    
    private static async Task GenerateSpecificationAsync(string? outputPath)
    {
        // Create a minimal host builder with same configuration as main app
        var builder = WebApplication.CreateBuilder();
        
        // Configure services (minimal configuration for OpenAPI generation)
        ConfigureServicesForGeneration(builder.Services, builder.Configuration);
        
        var app = builder.Build();
        
        // Configure minimal pipeline
        app.UseRouting();
        app.MapControllers();
        
        // Generate OpenAPI document
        var swaggerProvider = app.Services.GetRequiredService<ISwaggerProvider>();
        var openApiDocument = swaggerProvider.GetSwagger("v1");
        
        // Determine output path
        outputPath ??= Path.Combine(
            Directory.GetCurrentDirectory(),
            "..", "RoomixOS.Web", "src", "assets", "api-specs", "openapi.json"
        );
        
        // Ensure directory exists
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
        
        // Write OpenAPI specification to file
        var json = openApiDocument.SerializeAsJson(OpenApiSpecVersion.OpenApi3_0);
        await File.WriteAllTextAsync(outputPath, json);
        
        Console.WriteLine($"✅ OpenAPI specification generated successfully at: {outputPath}");
        Console.WriteLine($"📄 Document title: {openApiDocument.Info.Title} v{openApiDocument.Info.Version}");
        Console.WriteLine($"🛣️  Paths count: {openApiDocument.Paths.Count}");
        Console.WriteLine($"📋 Components schemas: {openApiDocument.Components?.Schemas?.Count ?? 0}");
    }
    
    private static void ConfigureServicesForGeneration(IServiceCollection services, IConfiguration configuration)
    {
        // Add minimal services required for OpenAPI generation
        services.AddControllers();
        
        // Add Swagger generation
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "RoomixOS API",
                Version = "v1",
                Description = "RoomixOS Hotel Management System API - Generated at build time"
            });
        });
        
        // Add minimal authentication (required for some controllers)
        services.AddAuthentication("Bearer")
            .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, DummyAuthHandler>(
                "Bearer", options => { });
        
        services.AddAuthorization();
        
        // Add logging
        services.AddLogging();
    }
    
    /// <summary>
    /// Dummy authentication handler for build-time generation
    /// </summary>
    private class DummyAuthHandler : Microsoft.AspNetCore.Authentication.AuthenticationHandler<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions>
    {
        public DummyAuthHandler(Microsoft.Extensions.Options.IOptionsMonitor<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions> options, 
            Microsoft.Extensions.Logging.ILoggerFactory logger, 
            System.Text.Encodings.Web.UrlEncoder encoder) 
            : base(options, logger, encoder)
        {
        }

        protected override Task<Microsoft.AspNetCore.Authentication.AuthenticateResult> HandleAuthenticateAsync()
        {
            return Task.FromResult(Microsoft.AspNetCore.Authentication.AuthenticateResult.NoResult());
        }
    }
}