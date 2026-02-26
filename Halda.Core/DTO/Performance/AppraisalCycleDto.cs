using Halda.Core.Enums;

namespace Halda.Core.DTO.Performance
{
    public class AppraisalCycleDto
    {
        public string Id { get; set; }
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
        public DateTime? DateAdded { get; set; }
        public DateTime? DateUpdated { get; set; }

        public List<AppraisalCycleModuleConfigDto> ModuleConfigs { get; set; } = new();
        public List<AppraisalCycleEmployeeDto> Employees { get; set; } = new();
        public List<AppraisalCycleDocumentDto> AdditionalDocuments { get; set; } = new();
    }

    public class AppraisalCycleDocumentDto
    {
        public string Id { get; set; }
        public string? AppraisalCycleId { get; set; }
        public string? DocumentName { get; set; }
        public string? DocumentPath { get; set; }
        public bool IsVisibleToAdmin { get; set; }
        public bool IsVisibleToReviewer { get; set; }
        public bool IsVisibleToEmployee { get; set; }
        public DateTime? DateAdded { get; set; }
        public DateTime? DateUpdated { get; set; }
    }

    public class AppraisalCycleModuleConfigDto
    {
        public string Id { get; set; }
        public string? AppraisalCycleId { get; set; }
        public AppraisalModule? Module { get; set; }
        public double? Weightage { get; set; }
        public bool? IsInclude { get; set; }
        public bool? IsScore { get; set; }
        public string? DisplayName { get; set; }
        public DateTime? DateAdded { get; set; }
        public DateTime? DateUpdated { get; set; }
    }

    public class AppraisalCycleEmployeeDto
    {
        public string Id { get; set; }
        public string? AppraisalCycleId { get; set; }
        public string? EmpId { get; set; }
        public AppraisalEmployeeDto? Emp { get; set; }
        public AppraisalStatus? SelfReviewStatus { get; set; }
        public DateTime? SelfSubmittedOn { get; set; }
        public DateTime? DateAdded { get; set; }
        public DateTime? DateUpdated { get; set; }

        public List<AppraisalReviewerDto> Reviewers { get; set; } = new();
    }

    public class AppraisalReviewerDto
    {
        public string Id { get; set; }
        public string? AppraisalCycleId { get; set; }
        public string? AppraisalCycleEmployeeId { get; set; }
        public string? ReviewerEmpId { get; set; }
        public AppraisalEmployeeDto? ReviewerEmp { get; set; }
        public DateTime? DateAdded { get; set; }
        public DateTime? DateUpdated { get; set; }
    }

    public class AppraisalEmployeeDto
    {
        public string Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? EmployeeCode { get; set; }
        public string DeptName { get; set; } = string.Empty;
        public string DesigName { get; set; } = string.Empty;
        public string? PhotoPath { get; set; } // Added to match frontend expectations
    }


    // Data Transfer Object (DTO) for reporting bosses
    public class EmployeeReportingBossDto
    {
        public string EmployeeId { get; set; }
        public EmployeeBossDto? Boss { get; set; }
    }

    public class EmployeeBossDto
    {
        public string Id { get; set; }
        public string EmployeeCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }


}
