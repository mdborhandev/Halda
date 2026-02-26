using Halda.Core.Models.Onboarding;
using System.ComponentModel.DataAnnotations;

namespace Halda.Core.Models.Learning
{
    public class CareerProgress : BaseModel
    {
        [Required]
        public string EmployeeId { get; set; } = string.Empty;

        [Required]
        public string CareerPathId { get; set; } = string.Empty;


        [Required]
        public string Status { get; set; } = string.Empty;
        public virtual Employee? Employee { get; set; }
        public virtual CareerPath? CareerPath { get; set; }
    }
}
