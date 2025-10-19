using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using URLHealthMonitor.Domain.Entities;
using URLHealthMonitor.Domain.ValueObjects;

namespace URLHealthMonitor.Infrastructure.Persistence.Configurations
{
	public class UrlRecordConfiguration : IEntityTypeConfiguration<MonitoredUrl>
	{
		public void Configure(EntityTypeBuilder<MonitoredUrl> builder)
		{
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Id).ValueGeneratedOnAdd();
			builder.Property(x => x.NotifyEmail);
			builder.Property(x => x.NextCheck);
			builder.Property(x => x.LastChecked);

			// Value object mapping for UrlString
			builder.OwnsOne(x => x.Url).Property(u => u.Value).HasColumnName("Url").IsRequired();
			builder.OwnsOne(x => x.Status).Property(s => s.StatusCode).HasColumnName("StatusCode");
			builder.OwnsOne(x => x.FailCount).Property(f => f.Value).HasColumnName("FailCount");
		}
	}
}
