using BackGroundJobLab.Services;
using BackGroundJobLab.Models;
using Microsoft.AspNetCore.Mvc;


namespace BackGroundJobLab.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobController : ControllerBase
    {
        private readonly JobQueueService _jobQueue;

        public JobController(JobQueueService jobQueue)
        {
            _jobQueue = jobQueue;
        }

        // Submit a new job
        [HttpPost("submit")]
        public IActionResult Submit(
            [FromBody] string description)
        {
            var job = new Job
            {
                Description = description
            };

            _jobQueue.EnqueueJob(job);

            return Ok(new
            {
                job.JobId,
                status = job.Status
            });
        }

        // Get job status
        [HttpGet("status/{jobId}")]
        public IActionResult GetJobStatus(Guid jobId)
        {
            var job = _jobQueue.GetJob(jobId);

            if (job == null)
            {
                return NotFound();
            }

            return Ok(new
            {
                job.JobId,
                job.Description,
                job.Status
            });
        }
    }
}
