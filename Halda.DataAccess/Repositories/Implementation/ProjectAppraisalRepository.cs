using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation;

public class ProjectAppraisalRepository : BaseRepository<ProjectAppraisal, string>, IProjectAppraisalRepository
{
    public ProjectAppraisalRepository(HaldaDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<List<ProjectListDTO>> GetProjectListAsync(
        string companyId,
        string? cycleId,
        string searchTerm,
        CancellationToken token,
        int page = 1,
        int size = 5)
    {
        if (string.IsNullOrEmpty(companyId))
            throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

        var query = _dbContext.projectappraisals
            .Where(x => x.CompanyId == companyId && !x.IsDelete);

        if (!string.IsNullOrEmpty(cycleId))
            query = query.Where(x => x.AppraisalCycleId == cycleId);

        if (!string.IsNullOrEmpty(searchTerm))
        {
            searchTerm = searchTerm.ToLower();
            query = query.Where(x =>
                x.ProjectName.ToLower().Contains(searchTerm) ||
                 x.AppraisalCycle.CycleName.ToLower().Contains(searchTerm) ||
                x.Description.ToLower().Contains(searchTerm));
        }

        var projects = await query
            .OrderBy(x => x.ProjectName)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(x => new ProjectListDTO
            {
                Id = x.Id,
                ProjectName = x.ProjectName,
                Description = x.Description,
                CycleId = x.AppraisalCycleId,
                CycleName = x.AppraisalCycle != null ? x.AppraisalCycle.CycleName : "N/A",

                StartDate = x.StartDate.HasValue
                  ? (x.StartDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                      ? ""
                      : x.StartDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                  : "",
                EndDate = x.EndDate.HasValue
                  ? (x.EndDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                      ? ""
                      : x.EndDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                  : "",

            })
            .ToListAsync(token);

        return projects;
    }



    public async Task<int> GetTotalRecordCountAsync(
    string companyId,
    string? cycleId,
    string searchTerm,
    CancellationToken token)
    {
        if (string.IsNullOrEmpty(companyId))
            throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

        var query = _dbContext.projectappraisals
            .Where(x => x.CompanyId == companyId && !x.IsDelete);

        if (!string.IsNullOrEmpty(cycleId))
            query = query.Where(x => x.AppraisalCycleId == cycleId);

        if (!string.IsNullOrEmpty(searchTerm))
        {
            searchTerm = searchTerm.ToLower();
            query = query.Where(x =>
                x.ProjectName.ToLower().Contains(searchTerm) ||
                x.Description.ToLower().Contains(searchTerm));
        }

        return await query.CountAsync(token);
    }


    public async Task AddOrUpdateAsync(ProjectAppraisal model, string companyId, string userId, CancellationToken token)
    {
        if (model == null)
        {
            throw new ArgumentNullException(nameof(model), "Project appraisal cannot be null.");
        }

        // Validate required fields
        if (string.IsNullOrWhiteSpace(model.ProjectName))
        {
            throw new ArgumentException($"ProjectName is required for project appraisal with ID {model.Id ?? "new"}");
        }

        if (string.IsNullOrWhiteSpace(model.AppraisalCycleId))
        {
            throw new ArgumentException($"AppraisalCycleId is required for project appraisal with ID {model.Id ?? "new"}");
        }
        try
        {
            var isNew = string.IsNullOrEmpty(model.Id);
            var appraisal = new ProjectAppraisal
            {
                Id = isNew ? Guid.NewGuid().ToString() : model.Id,
                ProjectName = model.ProjectName,
                Description = model.Description,
                AppraisalCycleId = model.AppraisalCycleId,
                StartDate = model.StartDate?.ToUniversalTime(),
                EndDate = model.EndDate?.ToUniversalTime(),
                CompanyId = companyId,
                CreatedByUserId = userId,
                DateAdded = isNew ? DateTime.UtcNow : model.DateAdded?.ToUniversalTime() ?? DateTime.UtcNow,
                DateUpdated = DateTime.UtcNow,
                IsDelete = false,
                Contributors = new List<ProjectContributor>()
            };

            // Handle contributors
            if (model.Contributors != null && model.Contributors.Any())
            {
                foreach (var contributor in model.Contributors)
                {
                    if (string.IsNullOrWhiteSpace(contributor.ContributorId))
                    {
                        throw new ArgumentException($"ContributorId is required for contributor in project appraisal with ID {model.Id ?? "new"}");
                    }

                    appraisal.Contributors.Add(new ProjectContributor
                    {
                        Id = string.IsNullOrEmpty(contributor.Id) ? Guid.NewGuid().ToString() : contributor.Id,
                        ProjectAppraisalId = appraisal.Id,
                        ContributorId = contributor.ContributorId,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        IsDelete = false
                    });
                }
            }

            if (isNew)
            {
                await _dbContext.projectappraisals.AddAsync(appraisal, token);
            }
            else
            {
                var existingAppraisal = await _dbContext.projectappraisals
                    .Include(x => x.Contributors)
                    .FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDelete, token);

                if (existingAppraisal == null)
                {
                    await _dbContext.projectappraisals.AddAsync(appraisal, token);
                }
                else
                {
                    // Update existing appraisal
                    existingAppraisal.ProjectName = appraisal.ProjectName;
                    existingAppraisal.Description = appraisal.Description;
                    existingAppraisal.AppraisalCycleId = appraisal.AppraisalCycleId;
                    existingAppraisal.StartDate = appraisal.StartDate;
                    existingAppraisal.EndDate = appraisal.EndDate;
                    existingAppraisal.DateUpdated = DateTime.UtcNow;

                    // Update contributors
                    existingAppraisal.Contributors.Clear();
                    foreach (var contributor in appraisal.Contributors)
                    {
                        existingAppraisal.Contributors.Add(new ProjectContributor
                        {
                            Id = Guid.NewGuid().ToString(),
                            ProjectAppraisalId = existingAppraisal.Id,
                            ContributorId = contributor.ContributorId,
                            DateAdded = DateTime.UtcNow,
                            DateUpdated = DateTime.UtcNow,
                            IsDelete = false
                        });
                    }
                }
            }

            await _dbContext.SaveChangesAsync(token);
        }
        catch (Exception)
        {
            throw;
        }
    }
    public async Task<List<ProjectAppraisal>> GetProjectAppraisalsAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
    {
        var query = _dbContext.projectappraisals
            .Where(x => x.CompanyId == companyId && !x.IsDelete);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x => x.ProjectName.Contains(searchTerm));
        }

        return await query
            .Include(x => x.Contributors.Where(c => !c.IsDelete)) // Eager load active contributors
            .Include(x => x.AppraisalCycle) // Eager load cycle if needed
            .OrderByDescending(x => x.Id)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(token);
    }

    public async Task<ProjectAppraisal?> GetProjectByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var query = from project in _dbContext.projectappraisals
                    join cycle in _dbContext.appraisalCycles
                        on project.AppraisalCycleId equals cycle.Id into cycleGroup
                    from cycle in cycleGroup.DefaultIfEmpty() // Left join for AppraisalCycle
                    where project.Id == id
                    select new ProjectAppraisal
                    {
                        Id = project.Id,
                        ProjectName = project.ProjectName,
                        StartDate = project.StartDate,
                        EndDate = project.EndDate,
                        Description = project.Description,
                        AppraisalCycleId = project.AppraisalCycleId,
                        AppraisalCycle = cycle, // Map AppraisalCycle (nullable)
                        Contributors = (from contributor in _dbContext.projectContributors
                                        join employee in _dbContext.Employees
                                            on contributor.ContributorId equals employee.Id
                                        where contributor.ProjectAppraisalId == project.Id
                                        select new ProjectContributor
                                        {
                                            ProjectAppraisalId = contributor.ProjectAppraisalId,
                                            ContributorId = contributor.ContributorId,
                                            Contributor = employee
                                        }).ToList()
                    };

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ProjectAppraisal?> GetProjectWithDetailsAsync(string projectId, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(projectId))
            return null;

        return await _dbContext.projectappraisals
            .Include(p => p.Contributors)
                .ThenInclude(c => c.Contributor)
            .Include(p => p.AppraisalCycle)
            .FirstOrDefaultAsync(p => p.Id == projectId, token);
    }


}

