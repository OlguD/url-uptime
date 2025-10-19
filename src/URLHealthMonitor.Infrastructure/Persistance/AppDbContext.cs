
using Microsoft.EntityFrameworkCore;
using URLHealthMonitor.Domain.Entities;
using URLHealthMonitor.Infrastructure.Persistence.Configurations;
namespace URLHealthMonitor.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<MonitoredUrl> MonitoredUrls { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    modelBuilder.ApplyConfiguration(new UrlRecordConfiguration());
    }
}