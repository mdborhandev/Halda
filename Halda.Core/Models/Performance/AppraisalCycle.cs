using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Performance
{
    public class AppraisalCycle : BaseModel
    {
        public string? CycleName { get; set; }
        public string? Description { get; set; }
        public DateOnly? StartPeriod { get; set; }
        public DateOnly? EndPeriod { get; set; }
        public DateOnly? ReviewStartDate { get; set; }
        public DateOnly? ReviewEndDate { get; set; }
        public DateOnly? NoticeDate { get; set; }
        public string? Document { get; set; }
        public bool IsHitSalary { get; set; }
        public string? HitType { get; set; }
        public decimal? HitAmount { get; set; }
        public AppraisalStatus? Status { get; set; }
        public bool? IsSelfReviewers { get; set; }
        public string? CycleCode { get; set; }
        public DateOnly? VisibilityStartDate { get; set; }
        public DateOnly? VisibilityEndDate { get; set; }
        public DateOnly? ClosedOn { get; set; }
        public string? ClosedBy { get; set; }
        public ICollection<AppraisalCycleModuleConfig>? ModuleConfigs { get; set; } = new List<AppraisalCycleModuleConfig>();
        public ICollection<AppraisalCycleEmployee>? Employees { get; set; } = new List<AppraisalCycleEmployee>();
        public ICollection<AppraisalCycleDocument>? AdditionalDocuments { get; set; } = new List<AppraisalCycleDocument>();
    }

    public class AppraisalCycleModuleConfig : BaseModel
    {
        public string? AppraisalCycleId { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }
        public AppraisalModule? Module { get; set; }
        public double? Weightage { get; set; }
        public bool? IsInclude { get; set; }
        public bool? IsScore { get; set; }
        public string? DisplayName { get; set; }
    }

    public class AppraisalCycleEmployee : BaseModel
    {
        public string? AppraisalCycleId { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }
        public string? EmpId { get; set; }
        [ForeignKey("EmpId")]
        public Employee? Emp { get; set; }
        public AppraisalStatus? SelfReviewStatus { get; set; }
        public AppraisalStatus? Status { get; set; }
        public DateTime? SelfSubmittedOn { get; set; }
        public ICollection<AppraisalReviewer>? Reviewers { get; set; } = new List<AppraisalReviewer>();
    }

    public class AppraisalReviewer : BaseModel
    {
        public string? AppraisalCycleId { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }
        public string? AppraisalCycleEmployeeId { get; set; } //storing row id
        public AppraisalCycleEmployee? AppraisalCycleEmployee { get; set; }
        public string? EmpId { get; set; } // storing employee id
        public Employee? Emp { get; set; }
        public string? ReviewerEmpId { get; set; }
        public Employee? ReviewerEmp { get; set; }
        public AppraisalStatus? Status { get; set; }
    }

    public class AppraisalCycleDocument : BaseModel
    {
        public string? AppraisalCycleId { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }
        public string? DocumentName { get; set; }
        public string? DocumentPath { get; set; }
        public bool IsVisibleToAdmin { get; set; }
        public bool IsVisibleToReviewer { get; set; }
        public bool IsVisibleToEmployee { get; set; }
    }

    public class AppraisalModuleScoreDetail : BaseModel
    {
        public string? AppraisalCycleId { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }

        public string? EmpId { get; set; }
        [ForeignKey("EmpId")]
        public Employee? Emp { get; set; }

        public string? ReviewerEmpId { get; set; }
        [ForeignKey("ReviewerEmpId")]
        public Employee? ReviewerEmp { get; set; }

        public AppraisalModule ModuleName { get; set; } // Enum

        public string? ItemId { get; set; }             // GoalId, KRAId, ProjectId, etc.
        public decimal? Weightage { get; set; }         // Weightage for the item
        public double? Score { get; set; }              // Reviewer score
        public decimal? ReviewerRating { get; set; }
        public string? Comments { get; set; }
        public DateTime? DateGiven { get; set; }
    }

    public class AppraisalEmployeeModuleScore : BaseModel
    {
        public string? AppraisalCycleId { get; set; }
        public string? EmpId { get; set; }

        public AppraisalModule ModuleName { get; set; }  // Enum

        public double? AverageScore { get; set; }        // Average of items in this module
        public decimal? TotalWeightage { get; set; }     // Total weightage of all items in this module
        public string? ReviewerEmpId { get; set; }      // Optional: if you want module avg per reviewer
    }

    public class AppraisalReviewerScore : BaseModel
    {
        public string? AppraisalCycleId { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }

        public string? EmpId { get; set; }
        [ForeignKey("EmpId")]
        public Employee? Emp { get; set; }

        public string? ReviewerEmpId { get; set; }
        [ForeignKey("ReviewerEmpId")]
        public Employee? ReviewerEmp { get; set; }

        public double? OverallAverageScore { get; set; } // Reviewer's overall average score for the employee
        public DateTime? DateCalculated { get; set; }   // When the score was calculated
    }

    public class AppraisalEmployeeScore : BaseModel
    {
        public string? AppraisalCycleId { get; set; }
        public string? EmpId { get; set; }

        public double? OverallAverageScore { get; set; } // Average across all modules
        public DateTime? DateCalculated { get; set; }   // When the score was calculated
    }

    public class PerformanceBoxSetup : BaseModel
    {
        public string? AppraisalCycleId { get; set; }

        public BoxCountType? BoxCount { get; set; }

        // Marks whether this is a default setup (template)
        public bool IsDefault { get; set; } = false;

        public ICollection<PerformanceBoxConfig>? Boxes { get; set; } = new List<PerformanceBoxConfig>();
    }

    public enum BoxCountType
    {
        Three = 3,
        Six = 6,
        Nine = 9,
        Twelve = 12,
        Sixteen = 16,
    }

    public class PerformanceBoxConfig : BaseModel
    {
        public string? BoxName { get; set; } = string.Empty;
        public string? BoxColorCode { get; set; } = string.Empty;
        public double? StartValue { get; set; }
        public double? EndValue { get; set; }
        public string? BoxDescription { get; set; } = string.Empty; // Added
        // Relationship
        public string? SetupId { get; set; } = string.Empty;
        public PerformanceBoxSetup? Setup { get; set; }
    }


    public class RatingConfig : BaseModel
    {
        public int Value { get; set; }          // Rating number (1–5, etc.)
        public string? Label { get; set; }      // Good, Excellent, Poor, etc.
        public string? Description { get; set; } // Optional detailed meaning
        public string? Icon { get; set; }       // Optional (star, badge, emoji)
        public string? ColorCode { get; set; }  // Optional (UI highlight color)
    }


}