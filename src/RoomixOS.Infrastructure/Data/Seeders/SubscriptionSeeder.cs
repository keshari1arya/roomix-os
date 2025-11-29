using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RoomixOS.Domain.Tenant.Entities;
using RoomixOS.Domain.Tenant.Subscription.Entities;
using RoomixOS.Domain.Tenant.Subscription.Enums;
using RoomixOS.Infrastructure.Data.Contexts;
using System.Collections.Generic;
using System.Linq;

namespace RoomixOS.Infrastructure.Data.Seeders;

/// <summary>
/// Seeds subscription packages and features
/// </summary>
public static class SubscriptionSeeder
{
    /// <summary>
    /// Seeds subscription data
    /// </summary>
    public static async Task SeedAsync(IServiceProvider services, ILogger logger)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        try
        {
            logger.LogInformation("Starting subscription data seeding...");

            await using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                var packageDefinitions = CreatePackages();
                var existingPackages = await context.SubscriptionPackages.ToDictionaryAsync(p => p.Tier);
                var ensuredPackages = new List<SubscriptionPackage>();

                foreach (var definition in packageDefinitions)
                {
                    if (!existingPackages.TryGetValue(definition.Tier, out var package))
                    {
                        package = new SubscriptionPackage
                        {
                            Id = Guid.NewGuid(),
                            Tier = definition.Tier,
                            Name = definition.Name,
                            MonthlyPrice = definition.MonthlyPrice,
                            Description = definition.Description,
                            IsActive = definition.IsActive,
                            IsDefault = definition.IsDefault
                        };

                        await context.SubscriptionPackages.AddAsync(package);
                        existingPackages[definition.Tier] = package;
                        logger.LogInformation("Added subscription package {Tier}", definition.Tier);
                    }

                    package.Name = definition.Name;
                    package.MonthlyPrice = definition.MonthlyPrice;
                    package.Description = definition.Description;
                    package.IsActive = definition.IsActive;
                    package.IsDefault = definition.IsDefault;

                    ensuredPackages.Add(package);
                }

                await context.SaveChangesAsync();

                var featureDefinitions = GetFeatureDefinitions();
                var packageIds = ensuredPackages.Select(p => p.Id).ToList();

                var existingFeatures = await context.PackageFeatures
                    .Where(f => packageIds.Contains(f.PackageId))
                    .ToListAsync();

                var featureLookup = existingFeatures.ToDictionary(f => (f.PackageId, f.FeatureType));

                foreach (var package in ensuredPackages)
                {
                    if (!featureDefinitions.TryGetValue(package.Tier, out var featureTypes))
                    {
                        continue;
                    }

                    foreach (var featureType in featureTypes)
                    {
                        if (!featureLookup.TryGetValue((package.Id, featureType), out var feature))
                        {
                            feature = new PackageFeature
                            {
                                PackageId = package.Id,
                                FeatureType = featureType,
                                IsEnabled = true
                            };

                            await context.PackageFeatures.AddAsync(feature);
                            featureLookup[(package.Id, featureType)] = feature;
                            logger.LogInformation("Added feature {Feature} to package {Tier}", featureType, package.Tier);
                        }
                        else if (!feature.IsEnabled)
                        {
                            feature.IsEnabled = true;
                            featureLookup[(package.Id, featureType)] = feature;
                            logger.LogInformation("Re-enabled feature {Feature} for package {Tier}", featureType, package.Tier);
                        }
                    }
                }

                await context.SaveChangesAsync();

                await transaction.CommitAsync();

                logger.LogInformation("Subscription data seeded or updated successfully");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error seeding subscription data");
            throw;
        }
    }

    private static List<SubscriptionPackage> CreatePackages()
    {
        return new List<SubscriptionPackage>
        {
            new SubscriptionPackage
            {
                Name = "Starter",
                Tier = PackageTier.Starter,
                MonthlyPrice = 49.99m,
                Description = "Perfect for small hotels and B&Bs with essential features",
                IsActive = true,
                IsDefault = false
            },
            new SubscriptionPackage
            {
                Name = "Professional",
                Tier = PackageTier.Professional,
                MonthlyPrice = 99.99m,
                Description = "Great for medium-sized hotels with enhanced service management",
                IsActive = true,
                IsDefault = true
            },
            new SubscriptionPackage
            {
                Name = "Enterprise",
                Tier = PackageTier.Enterprise,
                MonthlyPrice = 199.99m,
                Description = "Advanced features for large hotels and hotel chains",
                IsActive = true,
                IsDefault = false
            },
            new SubscriptionPackage
            {
                Name = "Premium",
                Tier = PackageTier.Premium,
                MonthlyPrice = 299.99m,
                Description = "Complete solution for international chains and luxury properties",
                IsActive = true,
                IsDefault = false
            }
        };
    }

    private static Dictionary<PackageTier, FeatureType[]> GetFeatureDefinitions()
    {
        // Starter Package Features (including restaurant services as core functionality)
        var starterFeatures = new[]
        {
            FeatureType.BasicStaffManagement,
            FeatureType.HousekeepingServices,
            FeatureType.BasicAnalytics,
            FeatureType.RestaurantServices
        };

        // Professional Package Features (includes Starter + more)
        var professionalFeatures = starterFeatures.Concat(new[]
        {
            FeatureType.LaundryServices,
            FeatureType.MaintenanceServices,
            FeatureType.AdvancedStaffManagement
        }).ToArray();

        // Enterprise Package Features (includes Professional + more)
        var enterpriseFeatures = professionalFeatures.Concat(new[]
        {
            FeatureType.SpaServices,
            FeatureType.TransportServices,
            FeatureType.MinibarServices,
            FeatureType.AdvancedAnalytics,
            FeatureType.ApiAccess,
            FeatureType.PremiumAudioAlerts
        }).ToArray();

        // Premium Package Features (includes all features)
        var premiumFeatures = enterpriseFeatures.Concat(new[]
        {
            FeatureType.MultiHotelManagement,
            FeatureType.WhiteLabelBranding,
            FeatureType.PrioritySupport
        }).ToArray();

        return new Dictionary<PackageTier, FeatureType[]>
        {
            { PackageTier.Starter, starterFeatures },
            { PackageTier.Professional, professionalFeatures },
            { PackageTier.Enterprise, enterpriseFeatures },
            { PackageTier.Premium, premiumFeatures }
        };
    }


    /// <summary>
    /// Seeds demo subscription for tenant (for testing purposes)
    /// </summary>
    public static async Task SeedDemoSubscriptionAsync(IServiceProvider services, Guid tenantId, ILogger logger)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();

        try
        {
            // Get Enterprise package (for demo with all features)
            var enterprisePackage = await context.SubscriptionPackages.FirstOrDefaultAsync(p => p.Tier == PackageTier.Enterprise);
            if (enterprisePackage == null)
            {
                logger.LogWarning("No Enterprise package found for demo subscription");
                return;
            }

            var subscription = await context.TenantSubscriptions
                .FirstOrDefaultAsync(s => s.TenantId == tenantId);

            if (subscription == null)
            {
                subscription = new TenantSubscription
                {
                    TenantId = tenantId,
                    StartDate = DateTime.UtcNow,
                    TrialEndDate = DateTime.UtcNow.AddDays(30),
                    NextBillingDate = DateTime.UtcNow.AddDays(30),
                    IsAutoRenewEnabled = true
                };

                await context.TenantSubscriptions.AddAsync(subscription);
                logger.LogInformation("Created demo subscription for tenant {TenantId}", tenantId);
            }
            else
            {
                logger.LogInformation("Updating demo subscription for tenant {TenantId}", tenantId);
            }

            subscription.PackageId = enterprisePackage.Id;
            subscription.Status = SubscriptionStatus.Trial;
            subscription.MonthlyAmount = enterprisePackage.MonthlyPrice;
            subscription.IsAutoRenewEnabled = true;

            await context.SaveChangesAsync();

            logger.LogInformation("Demo subscription prepared for tenant {TenantId} with package {PackageName}",
                tenantId, enterprisePackage.Name);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating demo subscription for tenant {TenantId}", tenantId);
            throw;
        }
    }
}
