using Halda.Core.DTO;
using Halda.Core.DTO.Performance;
using Halda.Core.Enums;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface.PerformanceInterface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation.PerformanceRepository
{
    public class AppraisalCycleRepository : BaseRepository<AppraisalCycle, string>, IAppraisalCycleRepository
    {
        public AppraisalCycleRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<SelectListdto>> GetAllAppraisalCycle(string searchTerm, string companyId, string selectedvalue, CancellationToken token)
        {
            var query = _dbContext.appraisalCycles
                .Where(x => x.CompanyId == companyId && !x.IsDelete)
                .AsQueryable();

            if (string.IsNullOrEmpty(searchTerm))
            {
                query = query.Take(10);
            }
            else
            {
                var lowerSearch = searchTerm.ToLower();
                query = query.Where(c => c.CycleName.ToLower().Contains(lowerSearch) ||
                                        c.Description.ToLower().Contains(lowerSearch) ||
                                        c.CycleCode.ToLower().Contains(lowerSearch));
            }

            query = query.OrderBy(c => c.DateAdded);

            var result = await query.Select(c => new SelectListdto
            {
                Id = c.Id,
                Text = $"{c.CycleName} - {c.CycleCode} - [{c.Status}]", // 2. Format text to include status with " -- []"
                Selected = c.Id == selectedvalue
            }).ToListAsync(token);

            return result;
        }

        public async Task UpdateAppraisalCycleStatusAsync(string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var today = DateOnly.FromDateTime(DateTime.Today);

            var appraisalCycles = await _dbContext.appraisalCycles
                .Where(x => !x.IsDelete && x.CompanyId == companyId && x.StartPeriod.HasValue && x.EndPeriod.HasValue)
                .ToListAsync(token);

            foreach (var cycle in appraisalCycles)
            {
                if (cycle.Status == AppraisalStatus.Completed) continue;

                var newStatus = cycle.Status;

                // 1. Under Review: ReviewStartDate <= today <= ReviewEndDate
                if (cycle.ReviewStartDate.HasValue && cycle.ReviewEndDate.HasValue &&
                    today >= cycle.ReviewStartDate.Value && today <= cycle.ReviewEndDate.Value)
                {
                    newStatus = AppraisalStatus.UnderReview;
                }
                // 2. Active: StartPeriod <= today <= EndPeriod
                else if (today >= cycle.StartPeriod.Value && today <= cycle.EndPeriod.Value)
                {
                    newStatus = AppraisalStatus.Active;
                }
                // 3. Not Started: today < StartPeriod
                else if (today < cycle.StartPeriod.Value)
                {
                    newStatus = AppraisalStatus.NotStarted;
                }
                // 4. Needs Extension: today > ReviewEndDate
                else if (today > cycle.ReviewEndDate.Value)
                {
                    newStatus = AppraisalStatus.Completed;
                }

                if (newStatus != cycle.Status)
                {
                    cycle.Status = newStatus;
                    await EditAsync(cycle);
                }
            }

            await SaveAsync();
        }


        public async Task<List<AppraisalCyclesDto>> GetAppraisalCycleListAsync(
            string searchTerm,
            string companyId,
            CancellationToken token,
            int page = 1,
            int size = 4,
            int? status = null) // Changed default to null
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.appraisalCycles
                .AsNoTracking()
                .Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Apply status filter
            if (status.HasValue)
            {
                query = query.Where(x => x.Status == (AppraisalStatus)status.Value);
            }

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    (x.CycleName != null && x.CycleName.ToLower().Contains(searchTerm)) ||
                    (x.Description != null && x.Description.ToLower().Contains(searchTerm)) ||
                    (x.HitType != null && x.HitType.ToLower().Contains(searchTerm)));
            }

            // Apply pagination & project to DTO
            var appraisalCyclesDtos = await query
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new AppraisalCyclesDto
                {
                    Id = x.Id,
                    CycleName = x.CycleName,
                    CycleCode = x.CycleCode,
                    Description = x.Description,
                    StartPeriod = x.StartPeriod,
                    StartPeriodFormatted = x.StartPeriod.HasValue ?
                        x.StartPeriod.Value.ToString("d MMM yyyy") : null,
                    EndPeriod = x.EndPeriod,
                    EndPeriodFormatted = x.EndPeriod.HasValue ?
                        x.EndPeriod.Value.ToString("d MMM yyyy") : null,
                    ReviewStartDate = x.ReviewStartDate,
                    ReviewStartDateFormatted = x.ReviewStartDate.HasValue ?
                        x.ReviewStartDate.Value.ToString("d MMM yyyy") : null,
                    ReviewEndDate = x.ReviewEndDate,
                    ReviewEndDateFormatted = x.ReviewEndDate.HasValue ?
                        x.ReviewEndDate.Value.ToString("d MMM yyyy") : null,
                    NoticeDate = x.NoticeDate,
                    NoticeDateFormatted = x.NoticeDate.HasValue ?
                        x.NoticeDate.Value.ToString("d MMM yyyy") : null,
                    Document = x.Document,
                    IsHitSalary = x.IsHitSalary,
                    HitType = x.HitType,
                    HitAmount = x.HitAmount,
                    Status = x.Status,
                    EmployeeCount = x.Employees.Count(e => !e.IsDelete),
                    ModuleCount = x.ModuleConfigs.Count(mc => mc.IsInclude == true && !mc.IsDelete),
                    ReviewerCount = x.Employees
                        .Where(e => !e.IsDelete)
                        .SelectMany(e => e.Reviewers)
                        .Where(r => !r.IsDelete)
                        .Select(r => r.ReviewerEmpId)
                        .Distinct()
                        .Count(),
                    ModuleNames = x.ModuleConfigs
                        .Where(mc => mc.IsInclude == true && !mc.IsDelete)
                        .Select(mc => mc.DisplayName!)
                        .ToList(),
                    DaysUntilEnd = x.StartPeriod.HasValue && x.EndPeriod.HasValue
                                ? (x.StartPeriod.Value > DateOnly.FromDateTime(DateTime.Today)
                                    ? ""  // Not started yet → hide countdown
                                    : x.EndPeriod.Value < DateOnly.FromDateTime(DateTime.Today)
                                        ? ""  // Already ended → hide
                                        : x.EndPeriod.Value == DateOnly.FromDateTime(DateTime.Today)
                                            ? "Today"
                                            : $"{x.EndPeriod.Value.DayNumber - DateOnly.FromDateTime(DateTime.Today).DayNumber} days left")
                                : null,

                    SubmittedCount = x.Employees
                       .Count(e => !e.IsDelete && e.Status == AppraisalStatus.Completed),

                    FinalizedCount = x.Employees
                      .Count(e => !e.IsDelete && e.Status == AppraisalStatus.Finalized),

                    NotSubmittedCount = x.Employees
                        .Count(e => !e.IsDelete &&
                            e.Status != AppraisalStatus.Finalized &&
                            e.Status != AppraisalStatus.Completed)
                })
                .ToListAsync(token);

            return appraisalCyclesDtos;
        }

        public async Task<int> GetTotalRecordCountAsync(
            string searchTerm,
            string companyId,
            CancellationToken token,
            int? status = null) // Changed default to null
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.appraisalCycles
                .AsNoTracking()
                .Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Apply status filter
            if (status.HasValue)
            {
                query = query.Where(x => x.Status == (AppraisalStatus)status.Value);
            }

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    (x.CycleName != null && x.CycleName.ToLower().Contains(searchTerm)) ||
                    (x.Description != null && x.Description.ToLower().Contains(searchTerm)) ||
                    (x.HitType != null && x.HitType.ToLower().Contains(searchTerm)));
            }

            return await query.CountAsync(token);
        }

        public async Task<AppraisalCycleDto?> GetAppraisalCycleByIdAsync(string id, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("Appraisal Cycle ID cannot be null or empty.", nameof(id));

            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var appraisalCycle = await _dbContext.appraisalCycles
                .AsNoTracking()
                .Where(x => x.Id == id && x.CompanyId == companyId && !x.IsDelete)
                .Select(x => new AppraisalCycleDto
                {
                    Id = x.Id,
                    CycleName = x.CycleName,
                    Description = x.Description,
                    StartPeriod = x.StartPeriod,
                    EndPeriod = x.EndPeriod,
                    ReviewStartDate = x.ReviewStartDate,
                    ReviewEndDate = x.ReviewEndDate,
                    NoticeDate = x.NoticeDate,
                    Document = x.Document,
                    IsHitSalary = x.IsHitSalary,
                    HitType = x.HitType,
                    HitAmount = x.HitAmount,
                    Status = x.Status,
                    IsSelfReviewers = x.IsSelfReviewers,
                    CycleCode = x.CycleCode,
                    VisibilityStartDate = x.VisibilityStartDate,
                    VisibilityEndDate = x.VisibilityEndDate,
                    ClosedOn = x.ClosedOn,
                    ClosedBy = x.ClosedBy,
                    DateAdded = x.DateAdded,
                    DateUpdated = x.DateUpdated,

                    ModuleConfigs = x.ModuleConfigs
                        .Where(mc => !mc.IsDelete) // Filter out soft-deleted module configs
                        .Select(mc => new AppraisalCycleModuleConfigDto
                        {
                            Id = mc.Id,
                            AppraisalCycleId = mc.AppraisalCycleId,
                            Module = mc.Module,
                            Weightage = mc.Weightage,
                            IsInclude = mc.IsInclude,
                            IsScore = mc.IsScore,
                            DisplayName = mc.DisplayName,
                            DateAdded = mc.DateAdded,
                            DateUpdated = mc.DateUpdated
                        }).ToList(),

                    Employees = x.Employees
                        .Where(e => !e.IsDelete) // Filter out soft-deleted employees
                        .Select(e => new AppraisalCycleEmployeeDto
                        {
                            Id = e.Id,
                            AppraisalCycleId = e.AppraisalCycleId,
                            EmpId = e.EmpId,
                            Emp = e.Emp != null ? new AppraisalEmployeeDto
                            {
                                Id = e.Emp.Id,
                                FirstName = e.Emp.FirstName,
                                LastName = e.Emp.LastName,
                                EmployeeCode = e.Emp.EmployeeCode,
                                DeptName = e.Emp.Department.DeptName,
                                DesigName = e.Emp.Designation.DesigName,
                                PhotoPath = e.Emp.PhotoPath
                            } : null,
                            SelfReviewStatus = e.SelfReviewStatus,
                            SelfSubmittedOn = e.SelfSubmittedOn,
                            DateAdded = e.DateAdded,
                            DateUpdated = e.DateUpdated,

                            Reviewers = e.Reviewers
                                .Where(r => !r.IsDelete) // Filter out soft-deleted reviewers
                                .Select(r => new AppraisalReviewerDto
                                {
                                    Id = r.Id,
                                    AppraisalCycleId = r.AppraisalCycleId,
                                    AppraisalCycleEmployeeId = r.AppraisalCycleEmployeeId,
                                    ReviewerEmpId = r.ReviewerEmpId,
                                    ReviewerEmp = r.ReviewerEmp != null ? new AppraisalEmployeeDto
                                    {
                                        Id = r.ReviewerEmp.Id,
                                        FirstName = r.ReviewerEmp.FirstName,
                                        LastName = r.ReviewerEmp.LastName,
                                        EmployeeCode = r.ReviewerEmp.EmployeeCode,
                                        DeptName = r.ReviewerEmp.Department.DeptName,
                                        DesigName = r.ReviewerEmp.Designation.DesigName,
                                        PhotoPath = r.ReviewerEmp.PhotoPath
                                    } : null,
                                    DateAdded = r.DateAdded,
                                    DateUpdated = r.DateUpdated
                                }).ToList()
                        }).ToList(),

                    AdditionalDocuments = x.AdditionalDocuments
                        .Where(ad => !ad.IsDelete) // Filter out soft-deleted documents
                        .Select(ad => new AppraisalCycleDocumentDto
                        {
                            Id = ad.Id,
                            AppraisalCycleId = ad.AppraisalCycleId,
                            DocumentName = ad.DocumentName,
                            DocumentPath = ad.DocumentPath,
                            IsVisibleToAdmin = ad.IsVisibleToAdmin,
                            IsVisibleToReviewer = ad.IsVisibleToReviewer,
                            IsVisibleToEmployee = ad.IsVisibleToEmployee,
                            DateAdded = ad.DateAdded,
                            DateUpdated = ad.DateUpdated
                        }).ToList()
                })
                .FirstOrDefaultAsync(token);

            return appraisalCycle;
        }

        public async Task<bool> IsCycleCodeExistsForOtherCycleAsync(string cycleCode, string companyId, string excludedCycleId = null, CancellationToken cancellationToken = default)
        {
            var query = _dbContext.appraisalCycles.AsQueryable();

            // Scope to the company and non-deleted records
            query = query.Where(c => c.CompanyId == companyId && !c.IsDelete);

            // If updating an appraisal cycle, exclude that cycle from the check
            if (!string.IsNullOrEmpty(excludedCycleId))
            {
                query = query.Where(c => c.Id != excludedCycleId);
            }

            return await query.AnyAsync(c => c.CycleCode == cycleCode, cancellationToken);
        }

        public async Task<List<EmployeeReportingBossDto>> GetReportingBossesAsync(List<string> employeeIds)
        {
            return await _dbContext.Employees
                .Where(e => employeeIds.Contains(e.Id))
                .GroupJoin(
                    _dbContext.Employees,
                    employee => employee.ParentEmployeeId,
                    boss => boss.Id,
                    (employee, bosses) => new { employee, bosses }
                )
                .SelectMany(
                    x => x.bosses.DefaultIfEmpty(),
                    (x, boss) => new EmployeeReportingBossDto
                    {
                        EmployeeId = x.employee.Id,
                        Boss = boss != null ? new EmployeeBossDto
                        {
                            Id = boss.Id,
                            EmployeeCode = boss.EmployeeCode,
                            FirstName = boss.FirstName,
                            LastName = boss.LastName,
                        } : null
                    }
                )
                .ToListAsync();
        }

        public async Task<List<SelectListdto>> GetEmployeesByAppraisalCycleAsync(
            string appraisalCycleId,
            string companyId,
            string searchTerm,
            CancellationToken token)
        {
            var query = _dbContext.appraisalCycleEmployees
                .Where(ace => ace.AppraisalCycleId == appraisalCycleId
                           && ace.Emp != null
                           && ace.Emp.CompanyId == companyId
                           && !ace.IsDelete
                           && !ace.Emp.IsDelete
                           && ace.Emp.IsActive)
                .Select(ace => ace.Emp)
                .AsQueryable();

            var resultList = new List<SelectListdto>();

            // Uncomment to add "Select All" option
            //resultList.Add(new SelectListdto { Id = "all", Text = "Select All" });

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                var firstTen = await query
                    .Take(10)
                    .Select(e => new SelectListdto
                    {
                        Id = e.Id,
                        Text = $"{e.FirstName} {e.LastName} -- [{e.EmployeeCode}]"
                    })
                    .ToListAsync(token);

                resultList.AddRange(firstTen);
            }
            else
            {
                var lower = searchTerm.Trim().ToLower();

                var matches = await query
                    .Where(e =>
                        (e.FirstName + " " + e.LastName).ToLower().Contains(lower) ||
                        e.EmployeeCode.ToLower().Equals(lower))
                    .Select(e => new SelectListdto
                    {
                        Id = e.Id,
                        Text = $"{e.FirstName} {e.LastName} -- [{e.EmployeeCode}]"
                    })
                    .ToListAsync(token);

                resultList.AddRange(matches);
            }

            return resultList;
        }

    }
}
