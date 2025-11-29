using Amazon.S3;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RoomixOS.Application.Assets.Interfaces;
using RoomixOS.Application.Assets.Request;
using RoomixOS.Application.Assets.Services;
using RoomixOS.Infrastructure.Assets.Services;

namespace RoomixOS.Infrastructure.Assets;

/// <summary>
/// Dependency injection configuration for Asset module
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Register Asset module services
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Application configuration</param>
    /// <returns>Service collection for chaining</returns>
    public static IServiceCollection AddAssetServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Manually configure AWS S3 client to read from our appsettings.json structure
        services.AddSingleton<IAmazonS3>(serviceProvider =>
        {
            var awsConfig = configuration.GetSection("AWS:S3");
            var region = awsConfig["Region"];
            var accessKeyId = awsConfig["AccessKeyId"];
            var secretAccessKey = awsConfig["SecretAccessKey"];

            // Create S3 client configuration
            var s3Config = new Amazon.S3.AmazonS3Config();

            // Set region if provided
            if (!string.IsNullOrEmpty(region))
            {
                s3Config.RegionEndpoint = Amazon.RegionEndpoint.GetBySystemName(region);
            }

            // Check if credentials are provided and not placeholder values
            var hasValidCredentials = !string.IsNullOrEmpty(accessKeyId)
                && !string.IsNullOrEmpty(secretAccessKey)
                && !accessKeyId.Contains("YOUR-ACCESS-KEY", StringComparison.OrdinalIgnoreCase)
                && !secretAccessKey.Contains("YOUR-SECRET", StringComparison.OrdinalIgnoreCase);

            // Create S3 client with credentials if provided, otherwise use default credential chain
            if (hasValidCredentials)
            {
                var credentials = new Amazon.Runtime.BasicAWSCredentials(accessKeyId, secretAccessKey);
                return new Amazon.S3.AmazonS3Client(credentials, s3Config);
            }
            else
            {
                // Use default credential chain (AWS CLI, environment variables, IAM roles)
                // For local development: Uses ~/.aws/credentials (AWS CLI)
                // For production: Uses IAM roles/instance profiles
                return new Amazon.S3.AmazonS3Client(s3Config);
            }
        });

        // Register infrastructure services
        services.AddScoped<IS3StorageService, S3StorageService>();

        // Register application services
        services.AddScoped<IAssetService, AssetService>();

        // Register image processing service
        services.AddScoped<IImageProcessingService, ImageProcessingService>();

        // Register validators
        services.AddScoped<IValidator<UploadAssetRequest>, UploadAssetRequestValidator>();

        return services;
    }
}