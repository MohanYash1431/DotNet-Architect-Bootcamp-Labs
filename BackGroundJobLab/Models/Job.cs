namespace BackGroundJobLab.Models
{
    public class Job
    {
        public Guid JobId { get; set; } = Guid.NewGuid();

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string Status { get; set; } = "Pending"; 
    }
}
