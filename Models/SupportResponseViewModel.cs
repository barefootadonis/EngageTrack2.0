
using System.ComponentModel.DataAnnotations;

namespace EngageTrack.Models
{
    public class SupportResponseViewModel
    {
        public int RequestId { get; set; }

        public string StudentName { get; set; } = "";

        public string StudentEmail { get; set; } = "";

        [Required(ErrorMessage = "Please enter a subject.")]
        [StringLength(200)]
        public string Subject { get; set; } = "";

        [Required(ErrorMessage = "Please enter your response.")]
        [StringLength(5000)]
        public string Message { get; set; } = "";
    }
}
