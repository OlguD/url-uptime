using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using URLHealthMonitor.Infrastructure.Persistence;

namespace URLHealthMonitor.Infrastructure.Persistence;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        // Update the connection string as needed
        optionsBuilder.UseSqlite("Data Source=urls.db");
        return new AppDbContext(optionsBuilder.Options);
    }
}
