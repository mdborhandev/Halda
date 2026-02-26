using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Halda.Core.Models.Performance.ProjectAppraisal;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class ProjectContributorRepository : BaseRepository<ProjectContributor, string>, IProjectContributorRepository
    {
        public ProjectContributorRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<List<ProjectAppraisalDto>> GetProjectsByAppraisalCycleAndContributorAsync(
       string appraisalCycleId,
       string contributorId,
       string companyId,
       CancellationToken token)
        {
            if (string.IsNullOrEmpty(appraisalCycleId))
                throw new ArgumentException("Appraisal Cycle ID cannot be null or empty.", nameof(appraisalCycleId));
            if (string.IsNullOrEmpty(contributorId))
                throw new ArgumentException("Contributor ID cannot be null or empty.", nameof(contributorId));
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var projects = await _dbContext.projectappraisals
                .AsNoTracking()
                .Where(p => p.AppraisalCycleId == appraisalCycleId
                         && p.AppraisalCycle.CompanyId == companyId
                         && !p.IsDelete
                         && p.Contributors.Any(c => c.ContributorId == contributorId && !c.IsDelete))
                .Select(p => new ProjectAppraisalDto
                {
                    Id = p.Id,
                    ProjectName = p.ProjectName,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    Description = p.Description,
                    AppraisalCycleId = p.AppraisalCycleId,
                    ProjectDocuments = p.ProjectDocuments,
                    DateAdded = p.DateAdded,
                    DateUpdated = p.DateUpdated,
                    StartDateFormatted = p.StartDate.HasValue
                        ? p.StartDate.Value.ToString("d MMM yyyy")
                        : null,
                    EndDateFormatted = p.EndDate.HasValue
                        ? p.EndDate.Value.ToString("d MMM yyyy")
                        : null,
                    DateAddedFormatted = p.DateAdded.HasValue
                        ? p.DateAdded.Value.ToString("d MMM yyyy")
                        : null,
                    DateUpdatedFormatted = p.DateUpdated.HasValue
                        ? p.DateUpdated.Value.ToString("d MMM yyyy")
                        : null,
                    Contributors = p.Contributors
                        .Where(c => !c.IsDelete)
                        .Select(c => new ProjectContributorDto
                        {
                            Id = c.Id,
                            ProjectAppraisalId = c.ProjectAppraisalId,
                            ContributorId = c.ContributorId,
                            // Employee details from Employee table
                            EmployeeCode = c.Contributor != null ? c.Contributor.EmployeeCode : null,
                            FirstName = c.Contributor != null ? c.Contributor.FirstName : null,
                            LastName = c.Contributor != null ? c.Contributor.LastName : null,
                            // Contribution details
                            Role = c.Role,
                            ContributionDescription = c.ContributionDescription,
                            Deliverables = c.Deliverables,
                            TasksCompleted = c.TasksCompleted,
                            EffortPercentage = c.EffortPercentage,
                            HoursWorked = c.HoursWorked,
                            SkillsApplied = c.SkillsApplied,
                            ContributorDocuments = c.ContributorDocuments,
                            Status = c.Status, // Added missing Status field
                            Empscore = c.Empscore,
                            DateAdded = c.DateAdded,
                            DateUpdated = c.DateUpdated,
                        }).ToList()
                })
                .ToListAsync(token);

            return projects;
        }

    }
}