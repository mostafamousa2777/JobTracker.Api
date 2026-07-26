using JobTracker.Api.DTOs.Request;
using JobTracker.Api.Entities;
using JobTracker.Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly IJobService _jobService;

        public JobsController(IJobService jobService)
        {
            _jobService = jobService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _jobService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var job = await _jobService.GetByIdAsync(id);

            if (job == null)
                return NotFound();

            return Ok(job);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateJobRequest request)
        {
            var job = new Job
            {
                Title = request.Title,
                Company = request.Company,
                Location = request.Location,
                Url = request.Url,
                Source = request.Source,
                PostedDate = request.PostedDate
            };

            var created = await _jobService.CreateAsync(job);

            if (!created)
                return BadRequest("Job already exists.");

            return Ok(job);
        }
    }
}
