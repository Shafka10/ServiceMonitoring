using Microsoft.EntityFrameworkCore;
using ServiceMonitoringAPI.Models;

namespace ServiceMonitoringAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Service> Services { get; set; }
    }
}
