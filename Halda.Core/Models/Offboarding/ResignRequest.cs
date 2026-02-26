using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Offboarding
{
    public class ResignRequest : BaseModel
    {
        // Foreign key linking to Employee table
        [Required]
        [ForeignKey("Emp")]
        public string EmpId { get; set; } = string.Empty;

        // Navigation property to retrieve Employee details
        public Employee? Emp { get; set; }

        // Offboarding-specific details
        //[Required]
        public DateTime ResignDate { get; set; }

        //[Required]
        public DateTime LastWorkDay { get; set; }

        [MaxLength(500)]
        public string? ResignationReason { get; set; }

        public string ResignLetter { get; set; } = string.Empty;

        public string DocumentPath { get; set; } = string.Empty;
        public DateTime SubmitDate { get; set; } = DateTime.UtcNow;
        public Status Status { get; set; } = Status.Pending;

        [MaxLength(500)]
        public string? Remarks { get; set; }
    }
}
