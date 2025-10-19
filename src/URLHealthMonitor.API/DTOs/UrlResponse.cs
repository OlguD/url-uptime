
using URLHealthMonitor.Domain.Entities;

namespace URLHealthMonitor.API.DTOs;

public class UrlResponse
{
    public Guid Id { get; set; }
    public string Url { get; set; }
    public string? NotifyEmail { get; set; }
    public int StatusCode { get; set; }

    public UrlResponse(MonitoredUrl url)
    {
        Id = url.Id;
        Url = url.Url.Value;
        NotifyEmail = url.NotifyEmail;
        StatusCode = url.Status.StatusCode;
    }
}