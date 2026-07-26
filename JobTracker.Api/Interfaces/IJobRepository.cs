using JobTracker.Api.Entities;

namespace JobTracker.Api.Interfaces
{
    public interface IJobRepository : IGenericRepository<Job>
    {
        Task<Job?> GetByUrlAsync(string url);

        Task<IEnumerable<Job>> GetLatestJobsAsync(int count);

        Task<IEnumerable<Job>> GetBySourceAsync(string source);
    }
}
