using RoomixOS.Application.Assets.Interfaces;

namespace RoomixOS.Api.Services;

/// <summary>
/// Background service for cleaning up expired temporary assets
/// </summary>
public class AssetCleanupBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<AssetCleanupBackgroundService> _logger;
    private readonly TimeSpan _cleanupInterval = TimeSpan.FromHours(8); // Run every 8 hours

    public AssetCleanupBackgroundService(IServiceProvider serviceProvider, ILogger<AssetCleanupBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Asset cleanup background service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await PerformCleanupAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during asset cleanup");
            }

            // Wait for the next cleanup interval
            await Task.Delay(_cleanupInterval, stoppingToken);
        }

        _logger.LogInformation("Asset cleanup background service stopped");
    }

    private async Task PerformCleanupAsync(CancellationToken cancellationToken)
    {
        _logger.LogDebug("Starting scheduled asset cleanup");

        using var scope = _serviceProvider.CreateScope();
        var assetService = scope.ServiceProvider.GetRequiredService<IAssetService>();

        var result = await assetService.CleanupExpiredAssetsAsync(cancellationToken);

        if (result.IsSuccess && result.Value > 0)
        {
            _logger.LogInformation("Cleaned up {Count} expired assets", result.Value);
        }
        else if (result.IsSuccess)
        {
            _logger.LogDebug("No expired assets found to cleanup");
        }
        else
        {
            _logger.LogWarning("Asset cleanup failed: {Error}", result.Error);
        }
    }
}