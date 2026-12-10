using System;

namespace EngageTrack.Models
{
    public class InactivityFollowUp
    {
        public int InactivityFollowUpId { get; set; }
        public int StudentId { get; set; }
        public int SupervisorId { get; set; }
        public string Note { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsDismissed { get; set; }
    }
}
