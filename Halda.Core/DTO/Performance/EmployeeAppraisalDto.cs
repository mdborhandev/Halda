using Halda.Core.Enums;
using Halda.Core.Models;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Performance;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Performance
{
    public class EmployeeAppraisalDto
    {
        public string AppraisalCycleId { get; set; }
        public string CycleName { get; set; }
        public string CycleCode { get; set; }
        public string EmployeeId { get; set; }
        public string? PhotoPath { get; set; }
        public string? EmployeeType { get; set; }
        public string? PrimaryMNo { get; set; } = string.Empty;
        public string? PrimaryEmail { get; set; } = string.Empty;
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public AppraisalStatus? SelfReviewStatus { get; set; }
        public AppraisalStatus? Status { get; set; }
        public DateTime? SubmissionDate { get; set; }
        public double? OverallAverageScore { get; set; }
        public double? ReviewerOverallScore { get; set; }
        public List<ModuleScoreDto> Modules { get; set; }


    }

    public class ModuleScoreDto
    {
        public string ModuleName { get; set; }
        public double? AverageScore { get; set; }
        public bool? IsScorable { get; set; }
        public decimal? TotalWeightage { get; set; }
        public List<ModuleItemDto> Items { get; set; }
    }

    public class ModuleItemDto
    {
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal? Weightage { get; set; }
        public double? Score { get; set; }
        public decimal? ReviewerRating { get; set; }
        public string Comments { get; set; }
        public string EmployeeComments { get; set; }
        public AppraisalStatus? Status { get; set; }
        public string UserDocument { get; set; }
        public string AdminDocument { get; set; }
        public string AdminExpectation { get; set; }
        public string EmployeeOutcome { get; set; }
        public string EmployeeResponse { get; set; }
        public string AdminComments { get; set; }
        public string GapAnalysis { get; set; }
        public decimal? AchievementPercentage { get; set; }
        public string Deliverables { get; set; }
        public string TasksCompleted { get; set; }
        public string SkillsApplied { get; set; }
        public string Unit { get; set; }
        public decimal? TargetValue { get; set; }
        public decimal? ActualValue { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public int? Progress { get; set; }
        public string Role { get; set; }
        public decimal? HoursWorked { get; set; }
        public decimal? TargetEfficiency { get; set; }
        public decimal? EfficiencyRate { get; set; }
        public string Remarks { get; set; }
        public string Applicable { get; set; }
        public string ExpectedLevel { get; set; }
        public string ActualLevel { get; set; }
        public string AdminRemarks { get; set; }
        public string UserRemarks { get; set; }
        public int? PresentDays { get; set; }
        public int? AbsentDays { get; set; }
        public int? Weekends { get; set; }
        public int? LateDays { get; set; }
        public int? Holidays { get; set; }
        public int? LeaveDays { get; set; }
        public int? TotalWorkingDays { get; set; }
        public int? TotalLateDuration { get; set; }
        public int? TotalOvertimeDuration { get; set; }
        public bool? IsFetchFromAttendance { get; set; }
        public decimal? EffortPercentage { get; set; } // Percentage of time spent on project
        public decimal? Empscore { get; set; }
    }


    // own appraisal cycle data get dto

    public class EmployeeOwnAppraisalDto
    {
        public string AppraisalCycleId { get; set; }
        public string CycleName { get; set; }
        public string CycleCode { get; set; }
        public string EmployeeId { get; set; }
        public string? PhotoPath { get; set; }
        public string? EmployeeType { get; set; }
        public string? PrimaryMNo { get; set; }
        public string? PrimaryEmail { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public AppraisalStatus? Status { get; set; }
        public string? SubmissionDate { get; set; }
        public double? OverallAverageScore { get; set; }
        public double? ReviewerOverallScore { get; set; }
        public List<EmployeeModuleScoreDto> Modules { get; set; } = new List<EmployeeModuleScoreDto>();
        public List<ReviewerScoreDto> ReviewerScores { get; set; } = new List<ReviewerScoreDto>();

        public List<EmployeeSummaryDto> Summaries { get; set; } = new();
        public List<EmployeeFeedbackDto> Feedbacks { get; set; } = new();

    }

    public class EmployeeModuleScoreDto
    {
        public string ModuleName { get; set; }
        public double? AverageScore { get; set; }
        public bool? IsScorable { get; set; }
        public decimal? TotalWeightage { get; set; }
        public List<EmployeeModuleItemDto> Items { get; set; } = new List<EmployeeModuleItemDto>();
    }

    public class EmployeeModuleItemDto
    {
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal? Weightage { get; set; }
        public double? Score { get; set; }
        public string? EmployeeComments { get; set; }
        public AppraisalStatus? Status { get; set; }
        public string? UserDocument { get; set; }
        public string? AdminDocument { get; set; }
        public string AdminExpectation { get; set; }
        public string? EmployeeOutcome { get; set; }
        public string? EmployeeResponse { get; set; }
        public string? AdminComments { get; set; }
        public string? GapAnalysis { get; set; }
        public decimal? AchievementPercentage { get; set; }
        public string? Deliverables { get; set; }
        public string? TasksCompleted { get; set; }
        public string? SkillsApplied { get; set; }
        public string? Unit { get; set; }
        public decimal? TargetValue { get; set; }
        public decimal? ActualValue { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public int? Progress { get; set; }
        public string? Role { get; set; }
        public decimal? HoursWorked { get; set; }
        public decimal? TargetEfficiency { get; set; }
        public decimal? EfficiencyRate { get; set; }
        public string? Remarks { get; set; }
        public string? Applicable { get; set; }
        public string? ExpectedLevel { get; set; }
        public string? ActualLevel { get; set; }
        public string? AdminRemarks { get; set; }
        public string? UserRemarks { get; set; }
        public int? PresentDays { get; set; }
        public int? AbsentDays { get; set; }
        public int? Weekends { get; set; }
        public int? LateDays { get; set; }
        public int? Holidays { get; set; }
        public int? LeaveDays { get; set; }
        public int? TotalWorkingDays { get; set; }
        public int? TotalLateDuration { get; set; }
        public int? TotalOvertimeDuration { get; set; }
        public bool? IsFetchFromAttendance { get; set; }
        public decimal? EffortPercentage { get; set; }
        public decimal? ReviewerAverageRating { get; set; }
        public decimal? Empscore { get; set; }
        public string? ProjectDescription { get; set; }
        public List<EmployeeModuleScoreDetailDto> ReviewerScores { get; set; } = new List<EmployeeModuleScoreDetailDto>();
    }

    public class EmployeeModuleScoreDetailDto
    {
        public string ModuleName { get; set; } // Changed to string to store AppraisalModule.ToString()
        public string ItemId { get; set; }
        public decimal? Weightage { get; set; }
        public double? Score { get; set; }
        public DateTime? DateGiven { get; set; }
    }

    public class ReviewerScoreDto
    {
        public string ReviewerEmpId { get; set; }
        public string ReviewerName { get; set; }
        public double? OverallAverageScore { get; set; }
        public DateTime? DateCalculated { get; set; }
    }


    // save reviewer score dto

    // Add these DTO classes if not already present (or update existing)
    public class AppraisalModuleScoreDetailBulkDto
    {
        public string AppraisalCycleId { get; set; }
        public string EmpId { get; set; }
        public List<ScoreItemDto> Items { get; set; }
        public List<ModuleSummaryDto> ModuleSummaries { get; set; }  // New
    }

    public class ScoreItemDto
    {
        public string ModuleName { get; set; }
        public string ItemId { get; set; }
        public decimal? Weightage { get; set; }
        public double? Score { get; set; }

        public decimal? ReviewerRating { get; set; }
        public string Comments { get; set; }
        public DateTime? DateGiven { get; set; }
    }

    public class ModuleSummaryDto
    {
        public string ModuleName { get; set; }
        public double? AverageScore { get; set; }
        public decimal? TotalWeightage { get; set; }
    }

    public class EmployeeSummaryDto
    {
        public string GivenById { get; set; } = string.Empty;
        public string GivenByName { get; set; } = string.Empty;
        public string GivenByCode { get; set; } = string.Empty;
        public string GivenByType { get; set; } = string.Empty;   // "Employee" or "Reviewer"
        public string QuestionText { get; set; } = string.Empty;
        public string? ResponseText { get; set; }
        public bool IsVisibleToEmp { get; set; }
        public bool IsEmpSummary { get; set; }
        public DateTime? DateAdded { get; set; }
    }

    public class EmployeeFeedbackDto
    {
        public string GivenById { get; set; } = string.Empty;
        public string GivenByName { get; set; } = string.Empty;
        public string GivenByCode { get; set; } = string.Empty;
        public string GivenByType { get; set; } = string.Empty;
        public string? Comments { get; set; }
        public bool IsEmpFeedback { get; set; }
        public bool IsReviewerFeedback { get; set; }
        public bool IsPublicFeedback { get; set; }
        public bool IsAnonymousFeedback { get; set; }
        public string? FeedbackType { get; set; }
        public DateTime? DateGiven { get; set; }
        public int? Rating { get; set; }
    }
}
