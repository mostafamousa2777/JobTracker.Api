using JobTracker.Api.Entities;
using JobTracker.Api.Interfaces;

namespace JobTracker.Api.Services
{
    public class JobService : IJobService
    {
        private readonly IJobRepository _jobRepository;

        public JobService(IJobRepository jobRepository)
        {
            _jobRepository = jobRepository;
        }

        public async Task<IEnumerable<Job>> GetAllAsync()
        {
            return await _jobRepository.GetAllAsync();
        }

        public async Task<Job?> GetByIdAsync(int id)
        {
            return await _jobRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Job>> GetLatestAsync(int count)
        {
            return await _jobRepository.GetLatestJobsAsync(count);
        }

        public async Task<IEnumerable<Job>> GetBySourceAsync(string source)
        {
            return await _jobRepository.GetBySourceAsync(source);
        }

        public async Task<bool> CreateAsync(Job job)
        {
            var exists = await _jobRepository.GetByUrlAsync(job.Url);

            if (exists != null)
                return false;

            await _jobRepository.AddAsync(job);
            await _jobRepository.SaveChangesAsync();

            return true;
        }
    }
}
