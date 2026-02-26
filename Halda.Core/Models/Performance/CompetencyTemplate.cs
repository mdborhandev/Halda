using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;

using Microsoft.AspNetCore.Http;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Performance
{
    public class CompetencyTemplate : BaseModel
    {
        [Required]
        public string DesignationID { get; set; }

        [Required]
        public string CompetencyName { get; set; }

        public string? Description { get; set; }

        [Range(0, 100)]
        public decimal Weightage { get; set; }

        public string? ExpectedLevel { get; set; }

        public string? AppraisalCycleID { get; set; }

        public string? AdminDocument { get; set; }

        public string? AdminRemarks { get; set; }

        [ForeignKey("DesignationID")]
        public Designation? Designation { get; set; }

        [ForeignKey("AppraisalCycleID")]
        public AppraisalCycle? AppraisalCycle { get; set; }



        public bool? IsActive { get; set; } = true; // For active/deactive status
        public string? FilePath { get; set; } // For file upload path
        public DateTime? ActivationDate { get; set; } // For template activation date
        public DateTime? DeactivationDate { get; set; } // For template deactivation date
        public string? TempDesc { get; set; } // Brief description of the template
        public string? StatusReason { get; set; } // Reason for activation/deactivation
    }
  




    public class CompetencyEmployeeViewModel
    {
        public string? Id { get; set; }
        public string? EmployeeId { get; set; }
        public string? AppraisalCycleId { get; set; }
        public string? AppraisalCycleName { get; set; }
        public string? CompetencyName { get; set; }
        public decimal Weightage { get; set; } // Non-nullable to match frontend validation
        public string? ExpectedLevel { get; set; }
        public string? ActualLevel { get; set; }
        public string? AdminDocument { get; set; } // Changed from AdminDocuments
        public string? UserDocument { get; set; } // Changed from UserDocuments
        public string? AdminRemarks { get; set; }
        public string? UserRemarks { get; set; }
        public string? GapAnalysis { get; set; }
        public decimal? AchievementPercentage { get; set; }
        public string? EmployeeComments { get; set; }
        public AppraisalStatus? Status { get; set; }
        public decimal? Empscore { get; set; }

        // TEXT FROM VariableData
        public string ExpectedLevelText { get; set; }
        public string ActualLevelText { get; set; }

    }

    public class CompetencyEmployeeDto
    {
        public string? AppraisalCycleId { get; set; }
        public string? EmpId { get; set; }
        public List<CompetencyEmployeeItemDto> Competencies { get; set; } = new List<CompetencyEmployeeItemDto>();
    }

    public class CompetencyEmployeeItemDto
    {
        public string? Id { get; set; }
        public string? CompetencyName { get; set; }
        public decimal Weightage { get; set; } // Non-nullable to match frontend validation
        public string? ExpectedLevel { get; set; }
        public string? ActualLevel { get; set; }
        public string? AdminDocument { get; set; } // Changed from AdminDocuments
        public IFormFile? AdminDocumentFile { get; set; } // Changed from AdminDocumentsFile
        public string? UserDocument { get; set; } // Changed from UserDocuments
        public IFormFile? UserDocumentFile { get; set; } // Changed from UserDocumentsFile
        public string? AdminRemarks { get; set; }
        public string? UserRemarks { get; set; }
        public string? GapAnalysis { get; set; }
        public decimal? AchievementPercentage { get; set; }
        public string? EmployeeComments { get; set; }
        public AppraisalStatus? Status { get; set; }
        public decimal? Empscore { get; set; }

    }

    public class CompetencyTemplateRequest
    {
        public string? Id { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public string? CompetencyName { get; set; }
        public string? Description { get; set; }
        public decimal? Weightage { get; set; }
        public string? ExpectedLevel { get; set; }
    }
}
