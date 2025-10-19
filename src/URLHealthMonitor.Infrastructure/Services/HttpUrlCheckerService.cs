using URLHealthMonitor.Application.Interfaces;
using URLHealthMonitor.Domain.ValueObjects;

namespace URLHealthMonitor.Infrastructure.Services;

public class HttpUrlCheckerService : IUrlCheckerService
{
    private readonly HttpClient _httpClient;

    public HttpUrlCheckerService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<UrlStatus> CheckUrlAsync(string url)
    {
        try
        {
            var response = await _httpClient.GetAsync(url);
            return new UrlStatus((int)response.StatusCode);
        }
        catch
        {
            return new UrlStatus(500); // fail status
        }
    }
}