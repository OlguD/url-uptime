using Microsoft.EntityFrameworkCore;
using URLHealthMonitor.Application.Interfaces;
using URLHealthMonitor.Domain.Entities;
using URLHealthMonitor.Infrastructure.Persistence;

namespace URLHealthMonitor.Infrastructure.Repositories;

public class UrlRepository : IUrlRepository
{
    private readonly AppDbContext _dbContext;

    public UrlRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(MonitoredUrl url)
    {
        await _dbContext.MonitoredUrls.AddAsync(url);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await _dbContext.MonitoredUrls.FindAsync(id);
        if (entity != null)
        {
            _dbContext.MonitoredUrls.Remove(entity);
            await _dbContext.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<MonitoredUrl>> GetAllAsync()
    {
        return await _dbContext.MonitoredUrls.ToListAsync();
    }

    public async Task<MonitoredUrl?> GetByIdAsync(Guid id)
    {
        return await _dbContext.MonitoredUrls.FindAsync(id);
    }

    public async Task UpdateAsync(MonitoredUrl url)
    {
        _dbContext.MonitoredUrls.Update(url);
        await _dbContext.SaveChangesAsync();
    }
}