using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Performance
{
    public class SalaryIncrementTemplateListDto
    {
        public string TemplateId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsDefault { get; set; }
        public int RuleCount { get; set; }
        public int AssignmentCount { get; set; }

        // List of rules included in the template (for display in cards)
        public List<SalaryIncrementTemplateRuleDto> Rules { get; set; } = new List<SalaryIncrementTemplateRuleDto>();
    }

    public class SalaryIncrementTemplateDetailDto
    {
        public string TemplateId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsDefault { get; set; }
        public List<SalaryIncrementTemplateRuleDto> Rules { get; set; } = new();
    }

    public class SalaryIncrementTemplateRuleDto
    {
        public string Id { get; set; } = string.Empty;

        [Required]
        [Range(0, 5, ErrorMessage = "Min Score must be between 0 and 5")]
        public double MinScore { get; set; }

        [Required]
        [Range(0, 5, ErrorMessage = "Max Score must be between 0 and 5")]
        public double MaxScore { get; set; }

        [Required]
        public string IncrementType { get; set; } = "Percent"; // "Percent" or "Fixed"

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Value must be greater than 0")]
        public decimal Value { get; set; }

        public int DisplayOrder { get; set; }
        public string? Remarks { get; set; }
    }

    public class SaveSalaryIncrementTemplateDto
    {
        public string? Id { get; set; } // Null for create, populated for update

        [Required(ErrorMessage = "Template Name is required")]
        [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Template Code is required")]
        [StringLength(50, ErrorMessage = "Code cannot exceed 50 characters")]
        public string Code { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string? Description { get; set; }

        public bool IsDefault { get; set; }

        [Required(ErrorMessage = "At least one rule is required")]
        [MinLength(1, ErrorMessage = "At least one rule is required")]
        public List<SalaryIncrementTemplateRuleDto> Rules { get; set; } = new();
    }

    // ========================================
    // Assignment DTOs
    // ========================================

    public class SalaryIncrementTemplateAssignmentListDto
    {
        public string AssignmentId { get; set; } = string.Empty;
        public string TemplateId { get; set; } = string.Empty;
        public string TemplateName { get; set; } = string.Empty;
        public string TemplateCode { get; set; } = string.Empty;
        public string? AppraisalCycleId { get; set; }
        public string? AppraisalCycleName { get; set; }
        public DateTime? DateAssigned { get; set; }
    }

    public class SaveSalaryIncrementTemplateAssignmentDto
    {
        [Required(ErrorMessage = "Template ID is required")]
        public string TemplateId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Appraisal Cycle is required")]
        public string AppraisalCycleId { get; set; } = string.Empty;
    }

    // ========================================
    // Additional Helper DTOs
    // ========================================

    public class SalaryIncrementTemplateDropdownDto
    {
        public string TemplateId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public bool IsDefault { get; set; }
    }

    public class CalculateIncrementDto
    {
        [Required]
        public string TemplateId { get; set; } = string.Empty;

        [Required]
        [Range(0, 5, ErrorMessage = "Score must be between 0 and 5")]
        public double Score { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Current salary must be greater than 0")]
        public decimal CurrentSalary { get; set; }
    }

    public class IncrementCalculationResultDto
    {
        public bool IsEligible { get; set; }
        public double Score { get; set; }
        public decimal CurrentSalary { get; set; }
        public string IncrementType { get; set; } = string.Empty; // "Percent" or "Fixed"
        public decimal IncrementValue { get; set; } // The percentage or fixed amount
        public decimal IncrementAmount { get; set; } // Actual amount to be added
        public decimal NewSalary { get; set; }
        public string? Remarks { get; set; }
        public string? RuleName { get; set; } // e.g., "3.0 - 4.0 Band"
    }

    public class BulkIncrementPreviewDto
    {
        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public double PerformanceScore { get; set; }
        public decimal CurrentSalary { get; set; }
        public decimal IncrementAmount { get; set; }
        public decimal NewSalary { get; set; }
        public string IncrementType { get; set; } = string.Empty;
        public decimal IncrementValue { get; set; }
        public string? Remarks { get; set; }
        public bool IsEligible { get; set; }
    }


    public class TemplateValidationResultDto
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new();
        public List<string> Warnings { get; set; } = new();
    }


    public class SalaryIncrementTemplateStatsDto
    {
        public string TemplateId { get; set; } = string.Empty;
        public string TemplateName { get; set; } = string.Empty;
        public int TotalRules { get; set; }
        public int TotalAssignments { get; set; }
        public int EmployeesAffected { get; set; }
        public decimal TotalIncrementBudget { get; set; }
        public decimal AverageIncrementPercent { get; set; }
        public DateTime? LastUsedDate { get; set; }
    }
}
