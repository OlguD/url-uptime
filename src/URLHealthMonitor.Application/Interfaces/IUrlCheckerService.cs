using URLHealthMonitor.Domain.ValueObjects;

namespace URLHealthMonitor.Application.Interfaces;

public interface IUrlCheckerService
{
    Task<UrlStatus> CheckUrlAsync(string url);
}