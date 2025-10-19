namespace URLHealthMonitor.Application.Interfaces;

public interface INotificationService
{
    Task NotifyAsync(string email, string message);
}