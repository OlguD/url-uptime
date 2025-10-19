
namespace URLHealthMonitor.API.DTOs;

public class UrlRequest
{
    public Guid Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? NotifyEmail { get; set; }
}