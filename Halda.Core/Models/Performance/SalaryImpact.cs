using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Performance
{


    public class SalaryImpact : BaseModel
    {
        [Required]
        public string EmpID { get; set; }

        [Required]
        public string ImpactType { get; set; }  // e.g., Bonus, Deduction, Incentive

        public decimal? Amount { get; set; }

        public string? Reason { get; set; }

        [ForeignKey("EmpID")]
        public Employee? Employee { get; set; }

        public string? AppraisalCycleId { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }
        public AppraisalStatus? Status { get; set; }
    }

    public class SalaryIncrementTemplate : BaseModel
    {
        [Required]
        public string Name { get; set; } = string.Empty;         // e.g., "Standard Performance Increment 2025"

        [Required]
        public string Code { get; set; } = string.Empty;         // e.g., "INC-STD-2025" (unique identifier)

        public string? Description { get; set; }

        public bool IsDefault { get; set; } = false;             // Marks this as the global fallback template

        // Navigation properties
        public virtual ICollection<SalaryIncrementTemplateRule> Rules { get; set; }
            = new List<SalaryIncrementTemplateRule>();

        public virtual ICollection<SalaryIncrementTemplateAssignment> Assignments { get; set; }
            = new List<SalaryIncrementTemplateAssignment>();
    }

    public class SalaryIncrementTemplateRule : BaseModel
    {
        [Required]
        public string TemplateId { get; set; } = string.Empty;

        [ForeignKey("TemplateId")]
        public SalaryIncrementTemplate? Template { get; set; }

        [Required]
        public double MinScore { get; set; }                     // e.g., 3.0

        [Required]
        public double MaxScore { get; set; }                     // e.g., 4.0

        [Required]
        public string IncrementType { get; set; } = "Percent";   // "Percent" or "Fixed"

        [Required]
        public decimal Value { get; set; }                       // e.g., 12.5 (percent) or 15000 (fixed amount)

        public int DisplayOrder { get; set; } = 0;               // To sort bands in UI

        public string? Remarks { get; set; }                     // Optional notes, e.g., "Good Performer Band"
    }

    public class SalaryIncrementTemplateAssignment : BaseModel
    {
        [Required]
        public string TemplateId { get; set; } = string.Empty;

        [ForeignKey("TemplateId")]
        public SalaryIncrementTemplate? Template { get; set; }

        // Optional: Specific appraisal cycle
        public string? AppraisalCycleId { get; set; }

        [ForeignKey("AppraisalCycleId")]
        public AppraisalCycle? AppraisalCycle { get; set; }

    }


    public class EmployeeSalaryImpactDto
    {
        public string AppraisalCycleEmployeeId { get; set; }
        public string EmpId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmployeeCode { get; set; }
        public string PhotoPath { get; set; }
        public string DepartmentName { get; set; }
        public string DesignationName { get; set; }

        // Unified fields - manual if exists, otherwise auto-suggested
        public string ImpactType { get; set; }     // "Fixed" or "Percentage"
        public decimal? Amount { get; set; }        // Only one amount field

        public string Reason { get; set; }
        public AppraisalStatus? Status { get; set; }
        public bool IsSalaryImpacted { get; set; }
        public string ProcessStatus { get; set; }

        // From AppraisalEmployeeScore
        public double? OverallAverageScore { get; set; }
        public DateTime? DateCalculated { get; set; }

        // From AppraisalCycleEmployee
        public AppraisalStatus? AppraisalStatus { get; set; }
    }

    public class EmployeeSalaryImpact
    {
        public string EmployeeId { get; set; }
        public string ImpactType { get; set; } // "Fixed" or "Percentage"
        public decimal Amount { get; set; }
        public string Reason { get; set; }
    }

    public class ProcessSalaryImpactRequest
    {
        public string CycleId { get; set; }
        public List<EmployeeSalaryImpact> Employees { get; set; }
    }

    public class ProcessResult
    {
        public bool Success { get; set; }
        public int ProcessedCount { get; set; }
        public string Message { get; set; }
    }

    // ===== REQUEST MODEL =====
    public class WithdrawSalaryImpactRequest
    {
        public string CycleId { get; set; }
        public List<string> EmployeeIds { get; set; }
    }
}
