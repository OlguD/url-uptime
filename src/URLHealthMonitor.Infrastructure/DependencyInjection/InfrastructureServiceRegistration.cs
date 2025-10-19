using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using URLHealthMonitor.Application.Interfaces;
using URLHealthMonitor.Infrastructure.Repositories;
using URLHealthMonitor.Infrastructure.Services;

namespace URLHealthMonitor.Infrastructure;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
    services.AddDbContext<Persistence.AppDbContext>(options =>
        options.UseSqlite("Data Source=urls.db"));

    services.AddScoped<IUrlRepository, UrlRepository>();
    services.AddScoped<INotificationService, SmtpNotificationService>();


    // Register HttpUrlCheckerService with HttpClient for DI
    services.AddHttpClient<IUrlCheckerService, HttpUrlCheckerService>();

    // Register UrlMonitorService for background service usage
    services.AddScoped<URLHealthMonitor.Application.Services.UrlMonitorService>();

    return services;
    }
}