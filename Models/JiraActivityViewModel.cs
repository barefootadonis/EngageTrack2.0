using System.Collections.Generic;

namespace EngageTrack.Slices.Models
{
    public class JiraActivityViewModel
    {
        public IEnumerable<JiraActivity> Activities { get; set; } = new List<JiraActivity>();

        public JiraSyncStatus? SyncStatus { get; set; }

        public int AssignedTaskCount { get; set; }

        public int CompletedTaskCount { get; set; }
    }
}