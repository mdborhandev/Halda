using Halda.Core.Models.Onboarding;
using System.ComponentModel.DataAnnotations;

namespace Halda.Core.Models.Learning
{
    public class EmployeeCareerpath : BaseModel
    {
        [Required]
        public string EmployeeId { get; set; } = string.Empty;

        [Required]
        public string PathId { get; set; } = string.Empty;

        [Required]
        [MaxLength(50, ErrorMessage = "Status cannot exceed 200 characters.")]
        public string Status { get; set; } = string.Empty;
        public string start_time { get; set; } = string.Empty;
        public string end_time { get; set; } = string.Empty;
        public virtual Employee? Employee { get; set; }
        public virtual Paths? CareerPath { get; set; }
    }
}