namespace EngageTrack.Models
{
    public class Notification
    {
        public int NotificationId { get; set; }

        public int? RequestId { get; set; }

        public int RecipientId { get; set; }

        public string Type { get; set; } = "SupportRequest";

        public string Message { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsRead { get; set; } = false;
    }
}