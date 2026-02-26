using Halda.Core.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Performance
{

    public class ProjectListDTO
    {
        public string Id { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? CycleId { get; set; }
        public string CycleName { get; set; } = "N/A";

        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
    }

    public class ProjectDetailsViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public string? Description { get; set; }
        public string? AppraisalCycleId { get; set; }
        public AppraisalCycleViewModel? AppraisalCycle { get; set; }
        public List<ProjectContributorViewModel> Contributors { get; set; } = new();
    }

    public class ProjectContributorViewModel
    {
        public string ContributorId { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = "N/A";
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}".Trim();
    }

    public class AppraisalCycleViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string CycleName { get; set; } = string.Empty;
        public string? StartPeriod { get; set; }
        public string? EndPeriod { get; set; }
    }


    public class ProjectContributorUpdateDto
    {
        public string AppraisalCycleId { get; set; } = string.Empty;
        public string ContributorId { get; set; } = string.Empty;
        public List<ContributorDto> Contributors { get; set; } = new List<ContributorDto>();
    }

    public class ContributorDto
    {
        public string ProjectAppraisalId { get; set; } = string.Empty;
        public string ContributorId { get; set; } = string.Empty;
        public string? Role { get; set; }
        public string? ContributionDescription { get; set; }
        public string? Deliverables { get; set; }
        public string? TasksCompleted { get; set; }
        public decimal? EffortPercentage { get; set; }
        public decimal? HoursWorked { get; set; }
        public string? SkillsApplied { get; set; }
        public string? ContributorDocuments { get; set; }
        public IFormFile? ContributorDocumentsFile { get; set; }
        public AppraisalStatus? Status { get; set; }
        public decimal? Empscore { get; set; }
    }
}
