using URLHealthMonitor.Domain.Entities;

namespace URLHealthMonitor.Application.Interfaces;

public interface IUrlRepository
{
    Task<MonitoredUrl?> GetByIdAsync(Guid id);
    Task<IEnumerable<MonitoredUrl>> GetAllAsync();
    Task AddAsync(MonitoredUrl url);
    Task UpdateAsync(MonitoredUrl url);
    Task DeleteAsync(Guid id);
}