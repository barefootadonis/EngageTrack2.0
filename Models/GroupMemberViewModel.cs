using Microsoft.AspNetCore.Mvc;

namespace EngageTrack.Models
{
    public class GroupMemberViewModel
    {
        public int TotalGroups { get; set; }
        public int GroupsIsActive { get; set; }
        public int GroupsIsInactive { get; set; }
        public int GroupsWithCRFs { get; set; }

        public int StudentId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string StudentJob { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Skills { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public bool HasProfile { get; set; }
        public List<Group> Groups { get; set; } = new List<Group>();
        public List<User> Students { get; set; } = new List<User>(); 
    }
}
