using Halda.Core.Enums;

namespace Halda.Core.DTO.Performance
{
    public class AppraisalCyclesDto
    {
        public string? Id { get; set; }
        public string? CycleName { get; set; }
        public string? CycleCode { get; set; }
        public string? Description { get; set; }
        public DateOnly? StartPeriod { get; set; }
        public string? StartPeriodFormatted { get; set; } // Formatted as "12 Sept 2035"
        public DateOnly? EndPeriod { get; set; }
        public string? EndPeriodFormatted { get; set; }
        public DateOnly? ReviewStartDate { get; set; }
        public string? ReviewStartDateFormatted { get; set; }
        public DateOnly? ReviewEndDate { get; set; }
        public string? ReviewEndDateFormatted { get; set; }
        public DateOnly? NoticeDate { get; set; }
        public string? NoticeDateFormatted { get; set; }
        public string? Document { get; set; }
        public bool IsHitSalary { get; set; }
        public string? HitType { get; set; }
        public decimal? HitAmount { get; set; }
        public AppraisalStatus? Status { get; set; }
        public AppraisalStatus? EmployeeStatus { get; set; }

        public int EmployeeCount { get; set; }
        // Additional fields for related data
        public int ModuleCount { get; set; } // Count of module configurations
        public int ReviewerCount { get; set; } // Total reviewers across all employees
        public string? DaysUntilEnd { get; set; } // Formatted as "34 days are left"
        public List<string>? ModuleNames { get; set; } // Names of included modules

        public int SubmittedCount { get; set; } // Employees who have submitted
        public int NotSubmittedCount { get; set; } // Employees who have not submitted
        public int FinalizedCount { get; set; } // Employees who have not submitted
    }


}
