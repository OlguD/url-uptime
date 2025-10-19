using URLHealthMonitor.Application.Interfaces;

namespace URLHealthMonitor.Application.Services;

public class UrlMonitorService
{
    private readonly IUrlRepository _repository;
    private readonly IUrlCheckerService _checker;
    private readonly INotificationService _notifier;

    public UrlMonitorService(IUrlRepository repository, IUrlCheckerService checker, INotificationService notifier)
    {
        _repository = repository;
        _checker = checker;
        _notifier = notifier;
    }

    public async Task CheckAllUrlsAsync()
    {
        var urls = await _repository.GetAllAsync();

        foreach (var url in urls)
        {
            var newStatus = await _checker.CheckUrlAsync(url.Url.Value);

            if (newStatus.StatusCode != url.Status.StatusCode)
            {
                url.UpdateStatus(newStatus);

                if (!newStatus.IsSuccess && !string.IsNullOrWhiteSpace(url.NotifyEmail))
                {
                    await _notifier.NotifyAsync(url.NotifyEmail, $"URL {url.Url.Value} is down. Status: {newStatus.StatusCode}");
                }
            }

            url.ScheduleNextCheck(TimeSpan.FromMinutes(newStatus.IsSuccess ? 30 : 5));

            await _repository.UpdateAsync(url);
        }
    }
}