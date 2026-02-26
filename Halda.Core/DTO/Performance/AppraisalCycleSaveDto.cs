using Halda.Core.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Performance
{
    public class AppraisalCycleSaveDto
    {
        public string? Id { get; set; }
        public string? CycleName { get; set; }
        public string? CycleCode { get; set; }
        public string? Description { get; set; }
        public DateOnly? StartPeriod { get; set; }
        public DateOnly? EndPeriod { get; set; }
        public DateOnly? ReviewStartDate { get; set; }
        public DateOnly? ReviewEndDate { get; set; }
        public DateOnly? NoticeDate { get; set; }
        public DateOnly? VisibilityStartDate { get; set; }
        public bool IsHitSalary { get; set; }
        public string? HitType { get; set; }
        public decimal? HitAmount { get; set; }
        public AppraisalStatus? Status { get; set; }
        public bool? IsSelfReviewers { get; set; }
        public DateOnly? ClosedOn { get; set; }
        public string? ClosedBy { get; set; }

        // Single document for AppraisalCycle
        public IFormFile? DocumentFile { get; set; }
        public string? Document { get; set; }

        // Multiple documents with visibility settings
        public List<IFormFile>? AdditionalDocumentFiles { get; set; }
        public List<AppraisalCycleDocumentSaveDto>? AdditionalDocuments { get; set; } = new();

        // JSON collections
        public string? ModuleConfigs { get; set; }  // List<ModuleConfigSaveDto>
        public string? Employees { get; set; }      // List<EmployeeSaveDto>
    }

    public class AppraisalCycleDocumentSaveDto
    {
        public string? Id { get; set; }
        public string? DocumentName { get; set; }
        public string? DocumentPath { get; set; }
        public bool IsVisibleToAdmin { get; set; }
        public bool IsVisibleToReviewer { get; set; }
        public bool IsVisibleToEmployee { get; set; }
    }

    public class ModuleConfigSaveDto
    {
        public int Module { get; set; }
        public double Weightage { get; set; }
        public bool IsInclude { get; set; }
        public bool IsScore { get; set; }
        public string? DisplayName { get; set; }
    }

    public class EmployeeSaveDto
    {
        public string EmpId { get; set; } = null!;
        public List<ReviewerSaveDto> Reviewers { get; set; } = new();
    }

    public class ReviewerSaveDto
    {
        public string ReviewerEmpId { get; set; } = null!;
    }

}
