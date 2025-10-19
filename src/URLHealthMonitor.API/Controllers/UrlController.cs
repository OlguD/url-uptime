
using Microsoft.AspNetCore.Mvc;
using URLHealthMonitor.Application.Interfaces;
using URLHealthMonitor.Domain.Entities;
using URLHealthMonitor.API.DTOs;

[ApiController]
[Route("api/[controller]")]
public class UrlController : ControllerBase
{
    private readonly IUrlRepository _urlRepository;

    public UrlController(IUrlRepository urlRepository)
    {
        _urlRepository = urlRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var urls = await _urlRepository.GetAllAsync();
        return Ok(urls.Select(u => new UrlResponse(u)));
    }

    [HttpPost]
    public async Task<IActionResult> AddUrl([FromBody] UrlRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Url))
        {
            return BadRequest("URL is required");
        }

        if (!Uri.TryCreate(request.Url, UriKind.Absolute, out var uriResult) ||
            (uriResult.Scheme != Uri.UriSchemeHttp && uriResult.Scheme != Uri.UriSchemeHttps))
        {
            return BadRequest("Invalid URL format.");
        }

        var monitoredUrl = new MonitoredUrl(
            new URLHealthMonitor.Domain.ValueObjects.UrlString(request.Url),
            request.NotifyEmail ?? string.Empty
        );

        await _urlRepository.AddAsync(monitoredUrl);
        return Ok(new UrlResponse(monitoredUrl));
    }
}