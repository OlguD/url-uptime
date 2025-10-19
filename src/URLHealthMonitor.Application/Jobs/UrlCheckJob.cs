using URLHealthMonitor.Application.Services;

namespace URLHealthMonitor.Application.Jobs;

public class UrlCheckJob
{
    private readonly UrlMonitorService _monitorService;

    public UrlCheckJob(UrlMonitorService monitorService)
    {
        _monitorService = monitorService;
    }

    public async Task ExecuteAsync()
    {
        await _monitorService.CheckAllUrlsAsync();
    }
}