using System;
using EngageTrack.Models;

namespace EngageTrack.Slices.Models
{
    public class JiraActivity
    {
        public int JiraActivityId { get; set; }

        public int UserId { get; set; }
        public User Author { get; set; } = null!;

        public string TaskKey { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string ActivityType { get; set; } = string.Empty;

        public DateTime OccurredAt { get; set; }

        public string Url { get; set; } = string.Empty;
    }
}
