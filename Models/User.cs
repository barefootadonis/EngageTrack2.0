using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace EngageTrack.Models
{
    public class User : IValidatableObject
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

        //public DateTime? LastUsedAtUtc { get; set; }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (string.Equals(UserRole, "Student", StringComparison.OrdinalIgnoreCase) &&
                (string.IsNullOrWhiteSpace(UserEmail) ||
                 !Regex.IsMatch(UserEmail, @"\A[A-Za-z0-9._%+-]+@student\.shu\.ac\.uk\z", RegexOptions.IgnoreCase)))
            {
                yield return new ValidationResult(
                    "Student email addresses must use the @student.shu.ac.uk domain.",
                    new[] { nameof(UserEmail) });
            }
        }
    }
}
