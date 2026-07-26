using JobTracker.Api.Data;
using JobTracker.Api.Entities;
using JobTracker.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Api.Repositories
{
    public class JobRepository : GenericRepository<Job>, IJobRepository
    {
        public JobRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<Job?> GetByUrlAsync(string url)
        {
            return await _context.Jobs
                .FirstOrDefaultAsync(x => x.Url == url);
        }

        public async Task<IEnumerable<Job>> GetLatestJobsAsync(int count)
        {
            return await _context.Jobs
                .OrderByDescending(x => x.PostedDate)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<Job>> GetBySourceAsync(string source)
        {
            return await _context.Jobs
                .Where(x => x.Source == source)
                .ToListAsync();
        }
    }
}
