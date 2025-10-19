namespace URLHealthMonitor.Application.DTOs;

public class UrlDto
{
    public Guid Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public int FailCount { get; set; }
    public DateTime LastChecked { get; set; }
    public DateTime NextCheck { get; set; }
    public string NotifyEmail { get; set; } = string.Empty;
}