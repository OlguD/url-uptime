
using URLHealthMonitor.Domain.Interfaces;
using URLHealthMonitor.Domain.ValueObjects;

namespace URLHealthMonitor.Domain.Entities;

public class MonitoredUrl : IAggregateRoot
{
    public Guid Id { get; private set; }
    public UrlString Url { get; private set; } = default!;
    public UrlStatus Status { get; private set; } = default!;
    public RetryCount FailCount { get; private set; } = default!;
    public DateTime? LastChecked { get; private set; }
    public DateTime NextCheck { get; private set; }
    public string? NotifyEmail { get; private set; }

    // Parameterless constructor for EF Core
    private MonitoredUrl() { }

    public MonitoredUrl(UrlString url, string notifyEmail)
    {
        Id = Guid.NewGuid();
        Url = url;
        NotifyEmail = notifyEmail;
        Status = new URLHealthMonitor.Domain.ValueObjects.UrlStatus(200); // default unknown
        FailCount = new URLHealthMonitor.Domain.ValueObjects.RetryCount(0);
        LastChecked = null;
        NextCheck = DateTime.UtcNow;
    }

    public void UpdateStatus(UrlStatus newStatus)
    {
        Status = newStatus;
        LastChecked = DateTime.UtcNow;

        if (!newStatus.IsSuccess)
        {
            FailCount = FailCount.Increment();
        }
        else
        {
            FailCount = new RetryCount(0);
        }
    }

    public void ScheduleNextCheck(TimeSpan interval)
    {
        NextCheck = DateTime.UtcNow.Add(interval);
    }
}