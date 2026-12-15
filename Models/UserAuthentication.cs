using System.ComponentModel.DataAnnotations;

namespace EngageTrack.Models
{
    public class UserAuthentication
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public User User { get; set; } = null!;
    }
}