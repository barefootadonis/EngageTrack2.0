using Microsoft.AspNetCore.Mvc;

namespace EngageTrack.Models
{
    public class View_MLDashboard
    {
        public int TotalGroups { get; set; }
        public int GroupsIsActive { get; set; }
        public int GroupsIsInactive { get; set; }
        public int GroupsWithCRFs { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public List<Group> Groups { get; set; } = new List<Group>();
        public List<User> Students { get; set; } = new List<User>(); 
    }
}
