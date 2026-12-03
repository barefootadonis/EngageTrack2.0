using System.ComponentModel.DataAnnotations;

namespace EngageTrack.Models
{
    public class SupportRequestViewModel
    {
        [Required(ErrorMessage = "Please select a category.")]
        public string Category { get; set; } = "";

        [Required(ErrorMessage = "Please describe your issue.")]
        [StringLength(2000)]
        public string Description { get; set; } = "";
    }
}