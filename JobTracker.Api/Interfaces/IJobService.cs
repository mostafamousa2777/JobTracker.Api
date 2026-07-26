using JobTracker.Api.Entities;

namespace JobTracker.Api.Interfaces
{
    public interface IJobService
    {
        Task<IEnumerable<Job>> GetAllAsync();

        Task<Job?> GetByIdAsync(int id);

        Task<IEnumerable<Job>> GetLatestAsync(int count);

        Task<IEnumerable<Job>> GetBySourceAsync(string source);

        Task<bool> CreateAsync(Job job);
    }
}
