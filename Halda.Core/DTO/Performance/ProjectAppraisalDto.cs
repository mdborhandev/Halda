using Halda.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Performance
{
    public class ProjectAppraisalDto
    {
        public string Id { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Description { get; set; }
        public string? AppraisalCycleId { get; set; }
        public string? ProjectDocuments { get; set; }
        public string? StartDateFormatted { get; set; }
        public string? EndDateFormatted { get; set; }
        public DateTime? DateAdded { get; set; }
        public DateTime? DateUpdated { get; set; }
        public string? DateAddedFormatted { get; set; }
        public string? DateUpdatedFormatted { get; set; }
        public List<ProjectContributorDto> Contributors { get; set; } = new List<ProjectContributorDto>();
    }

    public class ProjectContributorDto
    {
        public string Id { get; set; } = string.Empty;
        public string ProjectAppraisalId { get; set; } = string.Empty;
        public string ContributorId { get; set; } = string.Empty;
        // Employee details
        public string? EmployeeCode { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        // Contribution details
        public string? Role { get; set; }
        public string? ContributionDescription { get; set; }
        public string? Deliverables { get; set; }
        public string? TasksCompleted { get; set; }
        public decimal? EffortPercentage { get; set; }
        public decimal? HoursWorked { get; set; }
        public string? SkillsApplied { get; set; }
        public string? ContributorDocuments { get; set; }
        public AppraisalStatus? Status { get; set; } // Added missing Status field
        public decimal? Empscore { get; set; }
        public DateTime? DateAdded { get; set; }
        public DateTime? DateUpdated { get; set; }
    }
}
