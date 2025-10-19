
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using URLHealthMonitor.Application.Interfaces;

namespace URLHealthMonitor.API.BackgroundServices;

public class UrlMonitorBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<UrlMonitorBackgroundService> _logger;

    public UrlMonitorBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<UrlMonitorBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("URL monitor background service started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    // Use UrlMonitorService to check all URLs
                    var monitorService = scope.ServiceProvider.GetRequiredService<URLHealthMonitor.Application.Services.UrlMonitorService>();
                    await monitorService.CheckAllUrlsAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured while monitoring URLs.");
            }

            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }

        _logger.LogInformation("URL monitor background service stopped.");
    }
}