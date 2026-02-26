using Halda.Core.Models.Onboarding;
using System.ComponentModel.DataAnnotations;

namespace Halda.Core.Models.Learning
{
    public class EmployeeTraining : BaseModel
    {
        [Required]
        public string EmployeeId { get; set; } = string.Empty;

        [Required]
        public string TrainingId { get; set; } = string.Empty;

        [Required]
        [Range(0, 100, ErrorMessage = "Progress must be between 0 and 100.")]
        public double? Progress { get; set; }

        [Required]
        [MaxLength(200, ErrorMessage = "Status cannot exceed 200 characters.")]
        public string? Status { get; set; } = string.Empty;

        [MaxLength(1000, ErrorMessage = "Summary cannot exceed 1000 characters.")]
        public string? Summary { get; set; } = string.Empty;

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int? Rating { get; set; }

        [MaxLength(500, ErrorMessage = "Certificate link cannot exceed 500 characters.")]
        public string? Certificate { get; set; } = string.Empty;

        public DateTime? CompletionTime { get; set; }

        public virtual Employee? Employee { get; set; }

        public virtual Training? Training { get; set; }


    }
}
