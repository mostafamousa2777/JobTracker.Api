using JobTracker.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Job> Jobs => Set<Job>();
    }
}
