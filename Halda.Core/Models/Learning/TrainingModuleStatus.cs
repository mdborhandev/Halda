using Halda.Core.Models.Onboarding;
using System.ComponentModel.DataAnnotations;

namespace Halda.Core.Models.Learning
{
    public class TrainingModuleStatus : BaseModel
    {
        [Required]
        public string TrainingModuleId { get; set; } = string.Empty;

        [Required]
        public string EmployeeId { get; set; } = string.Empty;

        [Required]
        [MaxLength(200, ErrorMessage = "Status cannot exceed 200 characters.")]
        public string Status { get; set; } = string.Empty;

        public virtual TrainingModule? TrainingModule { get; set; }

        public virtual Employee? Employee { get; set; }
    }
}
