using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EngageTrack.Models
{
    public class Group
    {
        public int GroupId { get; set; }

        [Required]
        public string GroupName { get; set; } = string.Empty;

        [Required]
        public string ProjectName { get; set; } = string.Empty;

        public string? ProjectSummary { get; set; }

        public int MaxMembers { get; set; } = 5;
        public int CurrentMembers { get; set; }

        public int? SupervisorId { get; set; }
        public User? Supervisor { get; set; }

        public bool GroupIsActive { get; set; } = true;
        public bool GroupChangeRequest { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        [Required]
        public string ModuleName { get; set; } = "Advanced Software Engineering";
        [NotMapped]
        public object? SupervisorName { get; set; }
        public List<StudentProfile> Members { get; set; } = new List<StudentProfile>();
    }
}
