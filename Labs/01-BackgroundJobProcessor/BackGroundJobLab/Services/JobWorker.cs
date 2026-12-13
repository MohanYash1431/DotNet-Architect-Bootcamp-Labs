using BackGroundJobLab.Models;
using Microsoft.Extensions.Hosting;

namespace BackGroundJobLab.Services
{
    public class JobWorker : BackgroundService
    {
        private readonly JobQueueService _jobQueue;

        public JobWorker(JobQueueService jobQueue)
        {
            _jobQueue = jobQueue;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            Console.WriteLine(
                "[Worker] Background worker started");

            while (!stoppingToken.IsCancellationRequested)
            {
                if (_jobQueue.TryDequeue(out Job? job) && job != null)
                {
                    job.Status = "Processing";

                    Console.WriteLine(
                        $"[Worker] Processing job {job.JobId}");

                    await Task.Delay(
                        TimeSpan.FromSeconds(2),
                        stoppingToken);

                    job.Status = "Completed";

                    Console.WriteLine(
                        $"[Worker] Completed job {job.JobId}");
                }
                else
                {
                    await Task.Delay(
                        TimeSpan.FromMilliseconds(500),
                        stoppingToken);
                }
            }
        }
    }
}
