using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;

namespace EngageTrack.Models
{
    public class StudentProfile
    {
        [Key]
        public int ProfileId { get; set; }
        public int UserId { get; set; }
        public int StudentId { get; set; }
        public int? GroupId { get; set; }

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Skills { get; set; } = string.Empty;
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(GroupId))]
        public Group? Group { get; set; }
    }
}
