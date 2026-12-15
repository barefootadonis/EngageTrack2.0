namespace EngageTrack.Models
{
    public class SupportRequest
    {
        public int RequestId { get; set; }

        public int StudentId { get; set; }

        public int SupervisorId { get; set; }

        public string Category { get; set; } = "";

        public string Description { get; set; } = "";

        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}