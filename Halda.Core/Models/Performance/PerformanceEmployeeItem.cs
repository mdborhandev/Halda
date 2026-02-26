using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Performance
{
    public class KRAEmp : BaseModel
    {
        public string? EmpId { get; set; }
        [ForeignKey("EmpId")]
        public Employee? Emp { get; set; }

        public string? KRAId { get; set; }
        [ForeignKey("KRAId")]
        public KRAMaster? KRA { get; set; }
        public decimal? Weightage { get; set; }
        public string? AdminExpectation { get; set; } // What admin defined as the goal for this KRA
        public string? EmployeeOutcome { get; set; } // What employee accomplished for this KRA

        public string? UserDocument { get; set; }
        public string? AdminDocument { get; set; }
        public string? EmployeeRemarks { get; set; }
        public decimal? Empscore { get; set; }
        public AppraisalStatus? CompletionStatus { get; set; }
        public string? AppraisalCycleId { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }
    }

    public class KPIEmployee : BaseModel
    {
        [Required]
        public string EmpId { get; set; } // FK to Employee
        public Employee? Emp { get; set; }

        public string? AppraisalCycleId { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }
        [MaxLength(50)]
        public string? Unit { get; set; } // %, Number, Hours, etc.

        [Required]
        public string KPIId { get; set; } // FK to KPIMaster
        public KPIMaster KPI { get; set; }

        public string? KRAId { get; set; } // FK to KRA

        public decimal? TargetValue { get; set; }

        public decimal? ActualValue { get; set; }
        public decimal? AchievementPercentage { get; set; } // (Actual / Target) * 100

        public decimal? Weightage { get; set; }
        public string? AdminComments { get; set; }
        public string? EmployeeComments { get; set; }
        public decimal? Empscore { get; set; }
        public string? UserDocument { get; set; }
        public string? AdminDocument { get; set; }
        public AppraisalStatus? Status { get; set; }

    }

    public class EmpSkillPerformance : BaseModel
    {
        public string? EmpId { get; set; }
        [ForeignKey("EmpId")]
        public Employee? Emp { get; set; }

        public string? SkillID { get; set; }
        [ForeignKey("SkillID")]
        public SkillMaster? Skill { get; set; }

        public string? AdminDocument { get; set; }
        // --- Admin Section ---
        public string? AdminExpectation { get; set; }    // What admin expects (goal/target for the skill)
        public string? AdminComments { get; set; }       // Admin’s guidance or remarks
        public string? UserDocument { get; set; }
        // --- Employee Section ---
        public string? EmployeeOutcome { get; set; }     // What employee actually did/achieved
        public string? Applicable { get; set; } // intermidiate , pro, noob
        public decimal? Weightage { get; set; }

        public string? AppraisalCycleId { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }
        public AppraisalStatus? Status { get; set; }
        public string? EmployeeComments { get; set; }
        public decimal? Empscore { get; set; }
    }

    public class EmployeeCompetency : BaseModel
    {
        [Required]
        public string EmpID { get; set; }

        [Required]
        public string? AppraisalCycleID { get; set; }

        [Required]
        public string CompetencyName { get; set; }  // Links to CompetencyTemplate

        public string? ExpectedLevel { get; set; }

        public string? ActualLevel { get; set; }
        // --- Optional Review Support ---
        public string? GapAnalysis { get; set; }           // (Expected vs Actual)
        public decimal? AchievementPercentage { get; set; } // Optional for scoring

        public string? AdminRemarks { get; set; }

        public string? AdminDocument { get; set; }

        public string? UserDocument { get; set; }

        public string? UserRemarks { get; set; }

        [Range(0, 100)]
        public decimal Weightage { get; set; }

        [ForeignKey("EmpID")]
        public Employee? Employee { get; set; }

        [ForeignKey("AppraisalCycleID")]
        public AppraisalCycle? AppraisalCycle { get; set; }
        public AppraisalStatus? Status { get; set; }
        public string? EmployeeComments { get; set; }
        public decimal? Empscore { get; set; }
    }

    public class GoalEmp : BaseModel
    {
        public string TaskName { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? Weightage { get; set; }

        [Range(0, 100)]
        public int Progress { get; set; }

        public string? EmpId { get; set; }
        public Employee? Emp { get; set; }
        public string? AppraisalCycleId { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }
        public string? AdminDocument { get; set; }
        public string? UserDocument { get; set; }
        public AppraisalStatus? Status { get; set; }
        public string? EmployeeComments { get; set; }

        public string? AdminExpectation { get; set; }
        public string? EmployeeOutcome { get; set; }
        public string? GapAnalysis { get; set; }
        public decimal? Empscore { get; set; }
    }

    public class ProjectAppraisal : BaseModel
    {
        [Required]
        public string ProjectName { get; set; } = string.Empty;

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string? Description { get; set; }

        public string? AppraisalCycleId { get; set; }

        public string? ProjectDocuments { get; set; }

        public AppraisalCycle? AppraisalCycle { get; set; }

        public ICollection<ProjectContributor> Contributors { get; set; } = new List<ProjectContributor>();
    }

    public class ProjectContributor : BaseModel
    {
        [Required]
        public string ProjectAppraisalId { get; set; } = string.Empty;

        public ProjectAppraisal? ProjectAppraisal { get; set; }

        [Required]
        public string ContributorId { get; set; } = string.Empty; // e.g., EmployeeId

        public Employee? Contributor { get; set; }

        // New properties to capture contribution details
        [StringLength(100)]
        public string? Role { get; set; } // e.g., "Developer", "Tester"

        public string? ContributionDescription { get; set; } // Detailed description of contributions

        public string? Deliverables { get; set; } // Comma-separated deliverables or JSON serialized list

        public string? TasksCompleted { get; set; } // Comma-separated tasks or JSON serialized list

        [Range(0, 100)]
        public decimal? EffortPercentage { get; set; } // Percentage of time spent on project

        [Range(0, int.MaxValue)]
        public decimal? HoursWorked { get; set; } // Total hours spent on project

        public string? SkillsApplied { get; set; } // Comma-separated skills or JSON serialized list

        public string? ContributorDocuments { get; set; }
        public AppraisalStatus? Status { get; set; }
        public decimal? Empscore { get; set; }
    }

    public class EmployeeDiscipline : BaseModel
    {
        [Required]
        public string EmpID { get; set; }

        [Required]
        public string? AppraisalCycleID { get; set; }

        [Required]
        public string DisciplineName { get; set; }

        public string? AdminExpectation { get; set; }  // What admin expects from the employee (discipline-wise)
        public string? EmployeeResponse { get; set; }


        [Range(0, 100)]
        public decimal? Weightage { get; set; }

        [ForeignKey("EmpID")]
        public Employee? Employee { get; set; }

        [ForeignKey("AppraisalCycleID")]
        public AppraisalCycle? AppraisalCycle { get; set; }
        public string? EmployeeComments { get; set; }
        public string? UserDocument { get; set; }
        public string? AdminDocument { get; set; }
        public AppraisalStatus? Status { get; set; }
        public decimal? Empscore { get; set; }
    }

    public class AppraisalDocumentModule : BaseModel
    {
        [Required]
        public string? EmpID { get; set; }

        [Required]
        public string? DocumentName { get; set; }

        [Required]
        public string? UserDocument { get; set; }

        public AppraisalStatus? Status { get; set; }

        [ForeignKey("EmpID")]
        public Employee? Employee { get; set; }
        public string? EmployeeComments { get; set; }
        public string? AppraisalCycleId { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }
        public decimal? Empscore { get; set; }
    }


    public class ProductionRecord : BaseModel
    {
        [Required]
        public string EmpID { get; set; }

        [Required]
        public string ProductionItem { get; set; }

        public string? UnitType { get; set; }

        [Range(0, 100)]
        public decimal Weightage { get; set; }

        public int? TargetUnits { get; set; }

        public decimal? TargetEfficiency { get; set; }

        public int? UnitsProduced { get; set; }

        public decimal? EfficiencyRate { get; set; }
        public decimal? AchievementPercentage { get; set; } // (EfficiencyRate / TargetEfficiency) * 100

        public string? Remarks { get; set; }

        [ForeignKey("EmpID")]
        public Employee? Employee { get; set; }

        public string? AdminDocument { get; set; }
        public string? UserDocument { get; set; }

        public string? AppraisalCycleId { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }
        public string? AdminRemarks { get; set; }

        public string? EmployeeComments { get; set; }
        public AppraisalStatus? Status { get; set; }
        public decimal? Empscore { get; set; }
    }

    public class AttendanceRecord : BaseModel
    {
        [Required]
        public string EmpID { get; set; }

        public int? PresentDays { get; set; }
        public int? AbsentDays { get; set; }
        public int? Weekends { get; set; }
        public int? LateDays { get; set; }
        public int? Holidays { get; set; }
        public int? LeaveDays { get; set; }
        public int? TotalWorkingDays { get; set; }
        public int? TotalLateDuration { get; set; }
        public int? TotalOvertimeDuration { get; set; }
        public string? UserDocument { get; set; }
        public string? UserRemarks { get; set; }
        public bool? IsFetchFromAttendacne { get; set; }
        public int? Status { get; set; }  // e.g., Regular, Probation, Leave




        [ForeignKey("EmpID")]
        public Employee? Employee { get; set; }

        public string? AppraisalCycleId { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }
        public decimal? Empscore { get; set; }
    }


    public class AttendancePmsDto
    {
        public string emp_id { get; set; } = string.Empty;
        public string employee_code { get; set; } = string.Empty;
        public string employee_name { get; set; } = string.Empty;
        public string department { get; set; } = string.Empty;
        public string section { get; set; } = string.Empty;
        public string designation { get; set; } = string.Empty;
        public string employee_type { get; set; } = string.Empty;
        public string join_date { get; set; } = string.Empty;

        public int P { get; set; }
        public int W { get; set; }
        public int H { get; set; }
        public int A { get; set; }
        public int latedays { get; set; }
        public int LV { get; set; }

        public string lateduration { get; set; } = "00:00";
        public string totalotduration { get; set; } = "00:00";
        public int totalworkingdays { get; set; }
        public string remarks { get; set; } = string.Empty;
    }
}
