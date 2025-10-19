

namespace URLHealthMonitor.Domain.Entities;

public class StatusLog
{
    public string? Url { get; set; }
    public string? Status { get; set; }
    public DateTime LastCheck { get; set; }
}