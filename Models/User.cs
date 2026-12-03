using System.ComponentModel.DataAnnotations;
namespace EngageTrack.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [RegularExpression(
            @"^[a-zA-Z0-9._%+-]+@([sS][tT][uU][dD][eE][nN][tT]\.|[eE][xX][cC][hH][aA][nN][gG][eE]\.)?[sS][hH][uU]\.[aA][cC]\.[uU][kK]$",
            ErrorMessage = "Please enter a valid Sheffield Hallam university email address.")]
        public string UserEmail { get; set; } = string.Empty;

        [Required]
        public string UserRole { get; set; } = string.Empty;
    }
}
