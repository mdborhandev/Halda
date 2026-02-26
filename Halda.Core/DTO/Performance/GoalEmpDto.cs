using Halda.Core.Enums;

using Microsoft.AspNetCore.Http;


using System.ComponentModel.DataAnnotations;

namespace Halda.Core.DTO.Performance
{
    public class BulkGoalSaveDto
    {
        public string AppraisalCycleId { get; set; } = string.Empty;
        public List<string> EmpIds { get; set; } = new List<string>();
        public List<TaskDto> Tasks { get; set; } = new List<TaskDto>();
    }


    public class TaskDto
    {
        public string? Id { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public decimal? Weightage { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? AdminDocument { get; set; }
        public IFormFile? AdminDocumentFile { get; set; }
        public string? AdminExpectation { get; set; }
    }

    public class GoalEmpDto
    {
        public string? Id { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? Weightage { get; set; }
        public string? AppraisalCycleId { get; set; }
        public string? EmpId { get; set; }
        public string? AdminDocument { get; set; }
        public decimal? Empscore { get; set; }
        public IFormFile? AdminDocumentFile { get; set; }

        [Range(0, 100)]
        public int? Progress { get; set; }

        public string? UserDocument { get; set; }
        public DateTime? DateAdded { get; set; }
        public DateTime? DateUpdated { get; set; }

        // ✅ Formatted string versions
        public string? StartDateFormatted { get; set; }
        public string? EndDateFormatted { get; set; }
        public string? DateAddedFormatted { get; set; }
        public string? DateUpdatedFormatted { get; set; }

        public AppraisalStatus? Status { get; set; }
        public string? EmployeeComments { get; set; }
        public string? AdminExpectation { get; set; }
        public string? EmployeeOutcome { get; set; }
        // TEXT FROM VariableData
        public string AdminExpectationText { get; set; }
        public string EmployeeOutcomeText { get; set; }
        public string? GapAnalysis { get; set; }
    }


    public class EmpGoalSaveDto
    {
        public string? AppraisalCycleId { get; set; }
        public string? EmpId { get; set; }
        public List<GoalTaskDto> Tasks { get; set; } = new();
    }

    public class GoalTaskDto
    {
        public string? Id { get; set; }   // For update case
        public string TaskName { get; set; } = string.Empty;
        public decimal? Weightage { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? AdminExpectation { get; set; }

        // Documents
        public string? AdminDocument { get; set; }
        public IFormFile? AdminDocumentFile { get; set; }
        public AppraisalStatus? Status { get; set; }
        [Range(0, 100)]
        public int Progress { get; set; }
        public decimal? Empscore { get; set; }

    }


    // DTO to match the client-side FormData structure
    public class EmpGoalDto
    {
        public string AppraisalCycleId { get; set; }
        public string EmpId { get; set; }
        public List<GoalDto> Goals { get; set; } = new List<GoalDto>();
    }

    public class GoalDto
    {
        public string Id { get; set; }
        public string TaskName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? Weightage { get; set; }
        public int Progress { get; set; }
        public string EmployeeComments { get; set; }
        public string AdminDocument { get; set; }
        public IFormFile AdminDocumentFile { get; set; }
        public string UserDocument { get; set; }
        public IFormFile UserDocumentFile { get; set; }
        public AppraisalStatus? Status { get; set; }
        public string? AdminExpectation { get; set; }
        public string? EmployeeOutcome { get; set; }
        public string? GapAnalysis { get; set; }
        public decimal? Empscore { get; set; }
    }

}