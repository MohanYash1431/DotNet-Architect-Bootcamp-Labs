using BackGroundJobLab.Models;
using System.Collections.Concurrent;

namespace BackGroundJobLab.Services
{
    public class JobQueueService
    {
        private readonly ConcurrentQueue<Job> _jobQueue = new();
        private readonly ConcurrentDictionary<Guid, Job> _jobStatus = new();

        public void EnqueueJob(Job job)
        {
            _jobQueue.Enqueue(job);
            _jobStatus[job.JobId] = job;

            Console.WriteLine($"[Queue] Job {job.JobId} enqueued");
        }

        public bool TryDequeue(out Job? job)
        {
            return _jobQueue.TryDequeue(out job);
        }

        public Job? GetJobStatus(Guid jobId)
        {
            _jobStatus.TryGetValue(jobId, out var job);

            return job;
        }

        public Job? GetJob(Guid jobId)
        {
            _jobStatus.TryGetValue(jobId, out var job);

            return job;
        }
    }
}
