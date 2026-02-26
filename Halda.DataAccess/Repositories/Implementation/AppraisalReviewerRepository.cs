using Halda.Core.DTO.Performance;
using Halda.Core.Enums;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface.PerformanceInterface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation.PerformanceRepository
{
    public class AppraisalReviewerRepository : BaseRepository<AppraisalReviewer, string>, IAppraisalReviewerRepository
    {
        public AppraisalReviewerRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }


        public async Task<List<SubmittedAppraisalDto>> GetSubmittedEmployeeAppraisalsAsync(
            string reviewerEmployeeId,
            string companyId,
            string searchTerm,
            int filter,
            CancellationToken token,
            int page = 1,
            int size = 8)
        {
            if (string.IsNullOrEmpty(reviewerEmployeeId))
                throw new ArgumentException("Reviewer Employee ID cannot be null or empty.", nameof(reviewerEmployeeId));
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.appraisalCycleEmployees
                .AsNoTracking()
                .Where(x => x.AppraisalCycle.CompanyId == companyId && !x.AppraisalCycle.IsDelete);

            // === FILTER LOGIC ===
            switch (filter)
            {
                case 0: // Submitted: Employee completed, current user is active reviewer, BUT reviewer has NOT finalized
                    query = query.Where(x =>
                        x.Status == AppraisalStatus.Completed
                        && x.Reviewers.Any(r =>
                            r.ReviewerEmpId == reviewerEmployeeId
                            && !r.IsDelete
                            && r.Status != AppraisalStatus.Finalized)); // This line is CRITICAL
                    break;

                case 1: // Not Submitted/Pending: Current user is reviewer BUT employee hasn't completed yet
                    query = query.Where(x =>
                        x.Reviewers.Any(r =>
                            r.ReviewerEmpId == reviewerEmployeeId
                            && !r.IsDelete)
                        && (x.Status == null
                            || x.Status == AppraisalStatus.NotStarted
                            || x.Status == AppraisalStatus.Draft
                            || x.Status == AppraisalStatus.Started));
                    break;

                case 2: // Finalized: Current user (reviewer) has finalized this employee's appraisal
                    query = query.Where(x =>
                        x.Reviewers.Any(r =>
                            r.ReviewerEmpId == reviewerEmployeeId
                            && !r.IsDelete
                            && r.Status == AppraisalStatus.Finalized));
                    break;

                default:
                    throw new ArgumentException("Invalid filter value.", nameof(filter));
            }

            // === SEARCH FILTER ===
            if (!string.IsNullOrEmpty(searchTerm))
            {
                var lowerSearchTerm = searchTerm.ToLower(); // Convert search term to lowercase
                var escapedSearchTerm = $"%{lowerSearchTerm.Replace("%", "[%]").Replace("_", "[_]")}%";
                query = query.Where(x =>
                    EF.Functions.Like(
                        ((x.Emp.FirstName ?? "") + " " + (x.Emp.LastName ?? "")).ToLower(), // Convert full name to lowercase
                        escapedSearchTerm
                    ) ||
                    EF.Functions.Like(x.Emp.EmployeeCode.ToLower(), escapedSearchTerm) || // Convert EmployeeCode to lowercase
                    EF.Functions.Like(x.Emp.Department.DeptName.ToLower(), escapedSearchTerm) || // Convert DeptName to lowercase
                    EF.Functions.Like(x.AppraisalCycle.CycleName.ToLower(), escapedSearchTerm) || // Add Appraisal Cycle Name
                    EF.Functions.Like(x.AppraisalCycle.CycleCode.ToLower(), escapedSearchTerm) || // Add Appraisal Cycle Code
                    EF.Functions.Like(x.Emp.Designation.DesigName.ToLower(), escapedSearchTerm)); // Add Designation Name
            }

            // === PAGINATION & PROJECTION ===
            return await query
                .OrderByDescending(x => x.AppraisalCycle.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new SubmittedAppraisalDto
                {
                    AppraisalCycleId = x.AppraisalCycleId,
                    CycleName = x.AppraisalCycle.CycleName,
                    CycleCode = x.AppraisalCycle.CycleCode,
                    EmployeeId = x.EmpId,
                    EmployeeCode = x.Emp.EmployeeCode,
                    EmployeeName = (x.Emp.FirstName ?? "") + " " + (x.Emp.LastName ?? ""),
                    PhotoPath = x.Emp.PhotoPath,
                    Department = x.Emp.Department.DeptName,
                    Designation = x.Emp.Designation.DesigName,
                    Status = filter == 2
                        ? x.Reviewers.First(r => r.ReviewerEmpId == reviewerEmployeeId && !r.IsDelete).Status
                        : x.Status,
                    SubmissionDate = x.SelfSubmittedOn,
                    SubmissionDateFormatted = x.SelfSubmittedOn.HasValue
                        ? x.SelfSubmittedOn.Value.ToString("d MMM yyyy")
                        : null
                })
                .ToListAsync(token);
        }

        public async Task<int> GetSubmittedAppraisalsCountAsync(
            string reviewerEmployeeId,
            string companyId,
            string searchTerm,
            int filter,
            CancellationToken token)
        {
            if (string.IsNullOrEmpty(reviewerEmployeeId))
                throw new ArgumentException("Reviewer Employee ID cannot be null or empty.", nameof(reviewerEmployeeId));
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.appraisalCycleEmployees
                .AsNoTracking()
                .Where(x => x.AppraisalCycle.CompanyId == companyId && !x.AppraisalCycle.IsDelete);

            // === SAME FILTER LOGIC AS ABOVE ===
            switch (filter)
            {
                case 0: // Submitted: Employee completed, current user is active reviewer, BUT reviewer has NOT finalized
                    query = query.Where(x =>
                        x.Status == AppraisalStatus.Completed
                        && x.Reviewers.Any(r =>
                            r.ReviewerEmpId == reviewerEmployeeId
                            && !r.IsDelete
                            && r.Status != AppraisalStatus.Finalized)); // This line is CRITICAL
                    break;

                case 1: // Not Submitted/Pending
                    query = query.Where(x =>
                        x.Reviewers.Any(r =>
                            r.ReviewerEmpId == reviewerEmployeeId
                            && !r.IsDelete)
                        && (x.Status == null
                            || x.Status == AppraisalStatus.NotStarted
                            || x.Status == AppraisalStatus.Draft
                            || x.Status == AppraisalStatus.Started));
                    break;

                case 2: // Finalized
                    query = query.Where(x =>
                        x.Reviewers.Any(r =>
                            r.ReviewerEmpId == reviewerEmployeeId
                            && !r.IsDelete
                            && r.Status == AppraisalStatus.Finalized));
                    break;

                default:
                    throw new ArgumentException("Invalid filter value.", nameof(filter));
            }

            // === SAME SEARCH FILTER ===
            if (!string.IsNullOrEmpty(searchTerm))
            {
                var lowerSearchTerm = searchTerm.ToLower(); // Convert search term to lowercase
                var escapedSearchTerm = $"%{lowerSearchTerm.Replace("%", "[%]").Replace("_", "[_]")}%";
                query = query.Where(x =>
                    EF.Functions.Like(
                        ((x.Emp.FirstName ?? "") + " " + (x.Emp.LastName ?? "")).ToLower(), // Convert full name to lowercase
                        escapedSearchTerm
                    ) ||
                    EF.Functions.Like(x.Emp.EmployeeCode.ToLower(), escapedSearchTerm) || // Convert EmployeeCode to lowercase
                    EF.Functions.Like(x.Emp.Department.DeptName.ToLower(), escapedSearchTerm) || // Convert DeptName to lowercase
                    EF.Functions.Like(x.AppraisalCycle.CycleName.ToLower(), escapedSearchTerm) || // Add Appraisal Cycle Name
                    EF.Functions.Like(x.AppraisalCycle.CycleCode.ToLower(), escapedSearchTerm) || // Add Appraisal Cycle Code
                    EF.Functions.Like(x.Emp.Designation.DesigName.ToLower(), escapedSearchTerm)); // Add Designation Name
            }

            return await query.CountAsync(token);
        }


        public async Task<EmployeeAppraisalDto> GetEmployeeAppraisalByCycleAsync(
            string reviewerEmployeeId,
            string appraisalCycleId,
            string employeeId,
            string companyId,
            CancellationToken token)
        {
            if (string.IsNullOrEmpty(reviewerEmployeeId))
                throw new ArgumentException("Reviewer Employee ID cannot be null or empty.", nameof(reviewerEmployeeId));
            if (string.IsNullOrEmpty(appraisalCycleId))
                throw new ArgumentException("Appraisal Cycle ID cannot be null or empty.", nameof(appraisalCycleId));
            if (string.IsNullOrEmpty(employeeId))
                throw new ArgumentException("Employee ID cannot be null or empty.", nameof(employeeId));
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var appraisalCycleEmployee = await _dbContext.appraisalCycleEmployees
                .AsNoTracking()
                .Include(x => x.AppraisalCycle)
                .Include(x => x.Emp)
                .ThenInclude(e => e.Department)
                .Include(x => x.Emp)
                .ThenInclude(e => e.Designation)
                .Include(x => x.Reviewers)
                .Where(x => x.AppraisalCycleId == appraisalCycleId
                    && x.EmpId == employeeId
                    && x.AppraisalCycle.CompanyId == companyId
                    && !x.AppraisalCycle.IsDelete
                    && x.Reviewers.Any(r => r.ReviewerEmpId == reviewerEmployeeId))
                .FirstOrDefaultAsync(token);

            if (appraisalCycleEmployee == null)
                return null;

            var moduleConfigs = await _dbContext.appraisalCycleModuleConfigs
                .AsNoTracking()
                .Where(x => x.AppraisalCycleId == appraisalCycleId && x.IsInclude == true && x.IsDelete == false)
                .ToListAsync(token);

            var appraisalDto = new EmployeeAppraisalDto
            {
                AppraisalCycleId = appraisalCycleEmployee.AppraisalCycleId,
                CycleName = appraisalCycleEmployee.AppraisalCycle.CycleName ?? string.Empty,
                CycleCode = appraisalCycleEmployee.AppraisalCycle.CycleCode ?? string.Empty,
                EmployeeId = appraisalCycleEmployee.EmpId,
                PhotoPath = appraisalCycleEmployee.Emp.PhotoPath,
                EmployeeType = appraisalCycleEmployee.Emp.EmployeeType,
                PrimaryEmail = appraisalCycleEmployee.Emp.PrimaryEmail,
                PrimaryMNo = appraisalCycleEmployee.Emp.PrimaryMNo,
                EmployeeName = string.Concat(
                    appraisalCycleEmployee.Emp != null ? appraisalCycleEmployee.Emp.FirstName ?? string.Empty : string.Empty,
                    " ",
                    appraisalCycleEmployee.Emp != null ? appraisalCycleEmployee.Emp.LastName ?? string.Empty : string.Empty).Trim(),
                EmployeeCode = appraisalCycleEmployee.Emp != null ? appraisalCycleEmployee.Emp.EmployeeCode ?? string.Empty : string.Empty,
                Department = appraisalCycleEmployee.Emp != null && appraisalCycleEmployee.Emp.Department != null
                    ? appraisalCycleEmployee.Emp.Department.DeptName ?? string.Empty
                    : string.Empty,
                Designation = appraisalCycleEmployee.Emp != null && appraisalCycleEmployee.Emp.Designation != null
                    ? appraisalCycleEmployee.Emp.Designation.DesigName ?? string.Empty
                    : string.Empty,
                SelfReviewStatus = appraisalCycleEmployee.SelfReviewStatus,
                Status = appraisalCycleEmployee.Status,
                SubmissionDate = appraisalCycleEmployee.SelfSubmittedOn,
                Modules = new List<ModuleScoreDto>()
            };

            foreach (var config in moduleConfigs)
            {
                var module = config.Module;
                var moduleScoreDto = new ModuleScoreDto
                {
                    ModuleName = module.ToString(),
                    IsScorable = config.IsScore ?? false,
                    Items = new List<ModuleItemDto>()
                };

                switch (module)
                {
                    case AppraisalModule.KRA:
                        var kraItems = await _dbContext.kRAEmps
                            .AsNoTracking()
                            .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId)
                            .Select(x => new ModuleItemDto
                            {
                                ItemId = x.KRAId,
                                ItemName = x.KRA != null ? x.KRA.Name : string.Empty,
                                Weightage = x.Weightage,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.KRAId
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Score)
                                    .FirstOrDefault(),
                                ReviewerRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.KRAId
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.ReviewerRating)
                                    .FirstOrDefault(),
                                Comments = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.KRAId
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Comments)
                                    .FirstOrDefault() ?? string.Empty,
                                EmployeeComments = x.EmployeeRemarks ?? string.Empty,
                                Status = x.CompletionStatus,
                                UserDocument = x.UserDocument ?? string.Empty,
                                AdminDocument = x.AdminDocument ?? string.Empty,
                                AdminExpectation = _dbContext.VariableData
                                    .Where(v => v.Id == x.AdminExpectation)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,

                                EmployeeOutcome = _dbContext.VariableData
                                    .Where(v => v.Id == x.EmployeeOutcome)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,
                                Unit = null,
                                TargetValue = null,
                                ActualValue = null,
                                StartDate = null,
                                EndDate = null,
                                Progress = null,
                                Role = null,
                                HoursWorked = null,
                                Empscore = x.Empscore,
                               
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(kraItems);
                        break;

                    case AppraisalModule.KPI:
                        var kpiItems = await _dbContext.kPIEmployees
                            .AsNoTracking()
                            .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId)
                            .Select(x => new ModuleItemDto
                            {
                                ItemId = x.KPIId,
                                ItemName = x.KPI != null ? x.KPI.Name : string.Empty,
                                Weightage = x.Weightage,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.KPIId
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Score)
                                    .FirstOrDefault(),
                                ReviewerRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.KPIId
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.ReviewerRating)
                                    .FirstOrDefault(),
                                Comments = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.KPIId
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Comments)
                                    .FirstOrDefault() ?? string.Empty,
                                EmployeeComments = x.EmployeeComments ?? string.Empty,
                                Status = x.Status,
                                UserDocument = x.UserDocument ?? string.Empty,
                                AdminDocument = x.AdminDocument ?? string.Empty,
                                AdminComments = x.AdminComments ?? string.Empty,
                                AchievementPercentage = x.AchievementPercentage,
                                Unit = x.Unit ?? string.Empty,
                                TargetValue = x.TargetValue,
                                ActualValue = x.ActualValue,
                                StartDate = null,
                                EndDate = null,
                                Progress = null,
                                Role = null,
                                HoursWorked = null,
                                Empscore = x.Empscore
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(kpiItems);
                        break;

                    case AppraisalModule.Skill:
                        var skillItems = await _dbContext.EmpSkillPerformances
                            .AsNoTracking()
                            .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId)
                            .Select(x => new ModuleItemDto
                            {
                                ItemId = x.SkillID,
                                ItemName = x.Skill != null ? x.Skill.Name : string.Empty,
                                Weightage = x.Weightage,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.SkillID
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Score)
                                    .FirstOrDefault(),
                                ReviewerRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.SkillID
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.ReviewerRating)
                                    .FirstOrDefault(),
                                Comments = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.SkillID
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Comments)
                                    .FirstOrDefault() ?? string.Empty,
                                EmployeeComments = x.EmployeeComments ?? string.Empty,
                                Status = x.Status,
                                UserDocument = x.UserDocument ?? string.Empty,
                                AdminDocument = x.AdminDocument ?? string.Empty,
                                AdminExpectation = _dbContext.VariableData
                                    .Where(v => v.Id == x.AdminExpectation)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,

                                EmployeeOutcome = _dbContext.VariableData
                                    .Where(v => v.Id == x.EmployeeOutcome)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,
                                AdminComments = x.AdminComments ?? string.Empty,
                                Applicable = _dbContext.VariableData
                                    .Where(v => v.Id == x.Applicable)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,
                                Unit = null,
                                TargetValue = null,
                                ActualValue = null,
                                StartDate = null,
                                EndDate = null,
                                Progress = null,
                                Role = null,
                                HoursWorked = null,
                                Empscore = x.Empscore
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(skillItems);
                        break;

                    case AppraisalModule.Competency:
                        var competencyItems = await _dbContext.employeeCompetencies
                            .AsNoTracking()
                            .Where(x => x.AppraisalCycleID == appraisalCycleId && x.EmpID == employeeId)
                            .Select(x => new ModuleItemDto
                            {
                                ItemId = x.Id,
                                ItemName = x.CompetencyName ?? string.Empty,
                                Weightage = x.Weightage,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Score)
                                    .FirstOrDefault(),
                                ReviewerRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.ReviewerRating)
                                    .FirstOrDefault(),
                                Comments = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Comments)
                                    .FirstOrDefault() ?? string.Empty,
                                EmployeeComments = x.EmployeeComments ?? string.Empty,
                                Status = x.Status,
                                UserDocument = x.UserDocument ?? string.Empty,
                                AdminDocument = x.AdminDocument ?? string.Empty,
                                GapAnalysis = x.GapAnalysis ?? string.Empty,
                                AchievementPercentage = x.AchievementPercentage,
                                ExpectedLevel = _dbContext.VariableData
                                    .Where(v => v.Id == x.ExpectedLevel)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,

                                ActualLevel = _dbContext.VariableData
                                    .Where(v => v.Id == x.ActualLevel)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,
                                AdminRemarks = x.AdminRemarks ?? string.Empty,
                                UserRemarks = x.UserRemarks ?? string.Empty,
                                Unit = null,
                                TargetValue = null,
                                ActualValue = null,
                                StartDate = null,
                                EndDate = null,
                                Progress = null,
                                Role = null,
                                HoursWorked = null,
                                Empscore = x.Empscore
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(competencyItems);
                        break;

                    case AppraisalModule.Goal:
                        var goalItems = await _dbContext.goalEmps
                            .AsNoTracking()
                            .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId)
                            .Select(x => new ModuleItemDto
                            {
                                ItemId = x.Id,
                                ItemName = x.TaskName ?? string.Empty,
                                Weightage = x.Weightage,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Score)
                                    .FirstOrDefault(),
                                ReviewerRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.ReviewerRating)
                                    .FirstOrDefault(),
                                Comments = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Comments)
                                    .FirstOrDefault() ?? string.Empty,
                                EmployeeComments = x.EmployeeComments ?? string.Empty,
                                Status = x.Status,
                                UserDocument = x.UserDocument ?? string.Empty,
                                AdminDocument = x.AdminDocument ?? string.Empty,
                                AdminExpectation = _dbContext.VariableData
                                    .Where(v => v.Id == x.AdminExpectation)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,

                                EmployeeOutcome = _dbContext.VariableData
                                    .Where(v => v.Id == x.EmployeeOutcome)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,
                                GapAnalysis = x.GapAnalysis ?? string.Empty,
                                Unit = null,
                                TargetValue = null,
                                ActualValue = null,
                                StartDate = x.StartDate.HasValue ? x.StartDate.Value.ToString("yyyy-MMM-dd") : "N/A",
                                EndDate = x.EndDate.HasValue ? x.EndDate.Value.ToString("yyyy-MMM-dd") : "N/A",
                                Progress = x.Progress,
                                Role = null,
                                HoursWorked = null,
                                Empscore = x.Empscore
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(goalItems);
                        break;

                    case AppraisalModule.Project:
                        var projectItems = await _dbContext.projectContributors
                            .AsNoTracking()
                            .Where(x => x.ProjectAppraisal.AppraisalCycleId == appraisalCycleId && x.ContributorId == employeeId)
                            .Select(x => new ModuleItemDto
                            {
                                ItemId = x.ProjectAppraisalId,
                                ItemName = x.ProjectAppraisal != null ? x.ProjectAppraisal.ProjectName : string.Empty,
                                EffortPercentage = x.EffortPercentage,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.ProjectAppraisalId
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Score)
                                    .FirstOrDefault(),
                                ReviewerRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.ProjectAppraisalId
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.ReviewerRating)
                                    .FirstOrDefault(),
                                Comments = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.ProjectAppraisalId
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Comments)
                                    .FirstOrDefault() ?? string.Empty,
                                EmployeeComments = x.ContributionDescription ?? string.Empty,
                                Status = x.Status,
                                UserDocument = x.ContributorDocuments ?? string.Empty,
                                AdminDocument = null,
                                Deliverables = x.Deliverables ?? string.Empty,
                                TasksCompleted = x.TasksCompleted ?? string.Empty,
                                SkillsApplied = x.SkillsApplied ?? string.Empty,
                                Unit = null,
                                TargetValue = null,
                                ActualValue = null,
                                StartDate = null,
                                EndDate = null,
                                Progress = null,
                                Role = x.Role ?? string.Empty,
                                HoursWorked = x.HoursWorked,
                                Empscore = x.Empscore
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(projectItems);
                        break;

                    case AppraisalModule.Discipline:
                        var disciplineItems = await _dbContext.employeeDisciplines
                            .AsNoTracking()
                            .Where(x => x.AppraisalCycleID == appraisalCycleId && x.EmpID == employeeId)
                            .Select(x => new ModuleItemDto
                            {
                                ItemId = x.Id,
                                ItemName = x.DisciplineName ?? string.Empty,
                                Weightage = x.Weightage,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Score)
                                    .FirstOrDefault(),
                                ReviewerRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.ReviewerRating)
                                    .FirstOrDefault(),
                                Comments = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Comments)
                                    .FirstOrDefault() ?? string.Empty,
                                EmployeeComments = x.EmployeeComments ?? string.Empty,
                                Status = x.Status,
                                UserDocument = x.UserDocument ?? string.Empty,
                                AdminDocument = x.AdminDocument ?? string.Empty,
                                AdminExpectation = _dbContext.VariableData
                                    .Where(v => v.Id == x.AdminExpectation)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,

                                EmployeeResponse = x.EmployeeResponse ?? string.Empty,
                                Unit = null,
                                TargetValue = null,
                                ActualValue = null,
                                StartDate = null,
                                EndDate = null,
                                Progress = null,
                                Role = null,
                                HoursWorked = null,
                                Empscore = x.Empscore
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(disciplineItems);
                        break;

                    case AppraisalModule.Production:
                        var prodItems = await _dbContext.productionRecords
                            .AsNoTracking()
                            .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpID == employeeId)
                            .Select(x => new ModuleItemDto
                            {
                                ItemId = x.Id,
                                ItemName = x.ProductionItem ?? string.Empty,
                                Weightage = x.Weightage,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Score)
                                    .FirstOrDefault(),
                                ReviewerRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.ReviewerRating)
                                    .FirstOrDefault(),
                                Comments = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Comments)
                                    .FirstOrDefault() ?? string.Empty,
                                EmployeeComments = x.EmployeeComments ?? string.Empty,
                                Status = x.Status,
                                UserDocument = x.UserDocument ?? string.Empty,
                                AdminDocument = x.AdminDocument ?? string.Empty,
                                AdminRemarks = x.AdminRemarks ?? string.Empty,
                                AchievementPercentage = x.AchievementPercentage,
                                Unit = x.UnitType ?? string.Empty,
                                TargetValue = x.TargetUnits,
                                ActualValue = x.UnitsProduced,
                                TargetEfficiency = x.TargetEfficiency,
                                EfficiencyRate = x.EfficiencyRate,
                                Remarks = x.Remarks ?? string.Empty,
                                StartDate = null,
                                EndDate = null,
                                Progress = null,
                                Role = null,
                                HoursWorked = null,
                                Empscore = x.Empscore
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(prodItems);
                        break;

                    case AppraisalModule.Documentation:
                        var docItems = await _dbContext.appraisalDocumentModules
                            .AsNoTracking()
                            .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpID == employeeId)
                            .Select(x => new ModuleItemDto
                            {
                                ItemId = x.Id,
                                ItemName = x.DocumentName ?? string.Empty,
                                Weightage = null,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Score)
                                    .FirstOrDefault(),
                                ReviewerRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.ReviewerRating)
                                    .FirstOrDefault(),
                                Comments = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Comments)
                                    .FirstOrDefault() ?? string.Empty,
                                EmployeeComments = x.EmployeeComments ?? string.Empty,
                                Status = x.Status,
                                UserDocument = x.UserDocument ?? string.Empty,
                                AdminDocument = null,
                                Unit = null,
                                TargetValue = null,
                                ActualValue = null,
                                StartDate = null,
                                EndDate = null,
                                Progress = null,
                                Role = null,
                                HoursWorked = null,
                                Empscore = x.Empscore
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(docItems);
                        break;

                    case AppraisalModule.Attendance:
                        var attendanceItems = await _dbContext.attendanceRecords
                            .AsNoTracking()
                            .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpID == employeeId)
                            .Select(x => new ModuleItemDto
                            {
                                ItemId = x.Id,
                                ItemName = "Attendance Record",
                                Weightage = null,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Score)
                                    .FirstOrDefault(),
                                ReviewerRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.ReviewerRating)
                                    .FirstOrDefault(),
                                Comments = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.ReviewerEmpId == reviewerEmployeeId)
                                    .Select(s => s.Comments)
                                    .FirstOrDefault() ?? string.Empty,
                                EmployeeComments = x.UserRemarks ?? string.Empty,
                                Status = (AppraisalStatus?)x.Status,
                                UserDocument = x.UserDocument ?? string.Empty,
                                AdminDocument = null,
                                PresentDays = x.PresentDays,
                                AbsentDays = x.AbsentDays,
                                Weekends = x.Weekends,
                                LateDays = x.LateDays,
                                Holidays = x.Holidays,
                                LeaveDays = x.LeaveDays,
                                TotalWorkingDays = x.TotalWorkingDays,
                                TotalLateDuration = x.TotalLateDuration,
                                TotalOvertimeDuration = x.TotalOvertimeDuration,
                                IsFetchFromAttendance = x.IsFetchFromAttendacne,
                                Unit = null,
                                TargetValue = null,
                                ActualValue = null,
                                StartDate = null,
                                EndDate = null,
                                Progress = null,
                                Role = null,
                                HoursWorked = null,
                                Empscore = x.Empscore
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(attendanceItems);
                        break;
                }

                var moduleScores = await _dbContext.appraisalEmployeeModuleScores
                    .AsNoTracking()
                    .Where(x => x.AppraisalCycleId == appraisalCycleId
                        && x.EmpId == employeeId
                        && x.ModuleName == module
                        && x.ReviewerEmpId == reviewerEmployeeId)
                    .Select(x => new
                    {
                        x.AverageScore,
                        x.TotalWeightage
                    })
                    .FirstOrDefaultAsync(token);

                moduleScoreDto.AverageScore = moduleScores != null ? moduleScores.AverageScore : null;
                moduleScoreDto.TotalWeightage = moduleScores != null ? moduleScores.TotalWeightage : null;

                if (moduleScoreDto.Items.Any())
                    appraisalDto.Modules.Add(moduleScoreDto);
            }

            var overallScore = await _dbContext.appraisalEmployeeScores
                .AsNoTracking()
                .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId)
                .Select(x => x.OverallAverageScore)
                .FirstOrDefaultAsync(token);

            appraisalDto.OverallAverageScore = overallScore;

            var reviewerScore = await _dbContext.appraisalReviewerScores
                .AsNoTracking()
                .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId && x.ReviewerEmpId == reviewerEmployeeId)
                .Select(x => x.OverallAverageScore)
                .FirstOrDefaultAsync(token);

            appraisalDto.ReviewerOverallScore = reviewerScore;

            return appraisalDto;
        }


        public async Task<EmployeeAppraisalSummaryDto> GetEmployeeAppraisalSummaryAsync(
            string appraisalCycleId,
            string employeeId,
            string companyId,
            CancellationToken token)
        {
            // Get employee + reviewers + status
            var cycleEmployee = await _dbContext.appraisalCycleEmployees
                .AsNoTracking()
                .Include(x => x.AppraisalCycle)
                .Include(x => x.Emp)
                    .ThenInclude(e => e!.Department)
                .Include(x => x.Emp)
                    .ThenInclude(e => e!.Designation)
                .Include(x => x.Reviewers.Where(r => !r.IsDelete))
                    .ThenInclude(r => r.ReviewerEmp)
                .Where(x => x.AppraisalCycleId == appraisalCycleId
                    && x.EmpId == employeeId
                    && x.AppraisalCycle.CompanyId == companyId
                    && !x.AppraisalCycle.IsDelete)
                .FirstOrDefaultAsync(token);

            if (cycleEmployee == null)
                return null;

            // Get final overall score (after all reviewers finalized)
            var finalScore = await _dbContext.appraisalEmployeeScores
                .AsNoTracking()
                .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId)
                .Select(x => x.OverallAverageScore)
                .FirstOrDefaultAsync(token);

            var dto = new EmployeeAppraisalSummaryDto
            {
                AppraisalCycleId = appraisalCycleId,
                CycleName = cycleEmployee.AppraisalCycle.CycleName ?? "N/A",
                EmployeeId = employeeId,
                EmployeeName = $"{cycleEmployee.Emp?.FirstName} {cycleEmployee.Emp?.LastName}".Trim(),
                EmployeeCode = cycleEmployee.Emp?.EmployeeCode ?? "N/A",
                Department = cycleEmployee.Emp?.Department?.DeptName ?? "N/A",
                Designation = cycleEmployee.Emp?.Designation?.DesigName ?? "N/A",
                OverallAverageScore = finalScore,
                EmployeeStatus = cycleEmployee.Status
            };

            // Add reviewers with their status and score
            foreach (var reviewer in cycleEmployee.Reviewers)
            {
                var reviewerScore = await _dbContext.appraisalReviewerScores
                    .AsNoTracking()
                    .Where(x => x.AppraisalCycleId == appraisalCycleId
                        && x.EmpId == employeeId
                        && x.ReviewerEmpId == reviewer.ReviewerEmpId)
                    .Select(x => x.OverallAverageScore)
                    .FirstOrDefaultAsync(token);

                dto.Reviewers.Add(new ReviewerSummaryDto
                {
                    ReviewerId = reviewer.ReviewerEmpId!,
                    ReviewerName = $"{reviewer.ReviewerEmp?.FirstName} {reviewer.ReviewerEmp?.LastName}".Trim(),
                    ReviewerEmployeeCode = reviewer.ReviewerEmp?.EmployeeCode ?? "N/A",
                    Status = reviewer.Status,
                    OverallAverageScore = reviewerScore
                });
            }

            return dto;
        }


        public async Task<EmployeeOwnAppraisalDto> GetEmployeeOwnAppraisalByCycleAsync(
            string appraisalCycleId,
            string employeeId,
            string companyId,
            CancellationToken token)
        {
            if (string.IsNullOrEmpty(appraisalCycleId))
                throw new ArgumentException("Appraisal Cycle ID cannot be null or empty.", nameof(appraisalCycleId));
            if (string.IsNullOrEmpty(employeeId))
                throw new ArgumentException("Employee ID cannot be null or empty.", nameof(employeeId));
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            // Fetch appraisal cycle employee data
            var appraisalCycleEmployee = await _dbContext.appraisalCycleEmployees
                .AsNoTracking()
                .Include(x => x.AppraisalCycle)
                .Include(x => x.Emp)
                .ThenInclude(e => e.Department)
                .Include(x => x.Emp)
                .ThenInclude(e => e.Designation)
                .Where(x => x.AppraisalCycleId == appraisalCycleId
                    && x.EmpId == employeeId
                    && x.AppraisalCycle.CompanyId == companyId
                    && !x.AppraisalCycle.IsDelete)
                .FirstOrDefaultAsync(token);

            if (appraisalCycleEmployee == null)
                return null;

            // Initialize DTO
            var appraisalDto = new EmployeeOwnAppraisalDto
            {
                AppraisalCycleId = appraisalCycleEmployee.AppraisalCycleId,
                CycleName = appraisalCycleEmployee.AppraisalCycle.CycleName ?? string.Empty,
                CycleCode = appraisalCycleEmployee.AppraisalCycle.CycleCode ?? string.Empty,
                EmployeeId = appraisalCycleEmployee.EmpId,
                PhotoPath = appraisalCycleEmployee.Emp.PhotoPath,
                EmployeeType = appraisalCycleEmployee.Emp.EmployeeType,
                PrimaryEmail = appraisalCycleEmployee.Emp.PrimaryEmail,
                PrimaryMNo = appraisalCycleEmployee.Emp.PrimaryMNo,
                EmployeeName = string.Concat(
                    appraisalCycleEmployee.Emp?.FirstName ?? string.Empty,
                    " ",
                    appraisalCycleEmployee.Emp?.LastName ?? string.Empty).Trim(),
                EmployeeCode = appraisalCycleEmployee.Emp?.EmployeeCode ?? string.Empty,
                Department = appraisalCycleEmployee.Emp?.Department?.DeptName ?? string.Empty,
                Designation = appraisalCycleEmployee.Emp?.Designation?.DesigName ?? string.Empty,
                Status = appraisalCycleEmployee.Status,

                SubmissionDate = appraisalCycleEmployee.SelfSubmittedOn.HasValue
                     ? (appraisalCycleEmployee.SelfSubmittedOn.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                         ? ""
                         : appraisalCycleEmployee.SelfSubmittedOn.Value.ToLocalTime().ToString("dd MMM yyyy"))
                     : "",
                Modules = new List<EmployeeModuleScoreDto>(),
                ReviewerScores = new List<ReviewerScoreDto>()
            };

            // Fetch module configurations
            var moduleConfigs = await _dbContext.appraisalCycleModuleConfigs
                .AsNoTracking()
                .Where(x => x.AppraisalCycleId == appraisalCycleId && x.IsInclude == true && x.IsDelete == false)
                .ToListAsync(token);

            // Fetch module-wise scores
            var moduleScores = await _dbContext.appraisalEmployeeModuleScores
                .AsNoTracking()
                .Where(x => x.AppraisalCycleId == appraisalCycleId
                    && x.EmpId == employeeId
                    && x.IsDelete == false)
                .ToListAsync(token);

            // Fetch overall average score
            var overallScore = await _dbContext.appraisalEmployeeScores
                .AsNoTracking()
                .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId)
                .Select(x => x.OverallAverageScore)
                .FirstOrDefaultAsync(token);
            appraisalDto.OverallAverageScore = overallScore;

            // Fetch reviewer scores
            var reviewerScores = await _dbContext.appraisalReviewerScores
                .AsNoTracking()
                .Include(x => x.ReviewerEmp)
                .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId)
                .Select(x => new ReviewerScoreDto
                {
                    ReviewerEmpId = x.ReviewerEmpId,
                    ReviewerName = string.Concat(x.ReviewerEmp.FirstName ?? "", " ", x.ReviewerEmp.LastName ?? "").Trim(),
                    OverallAverageScore = x.OverallAverageScore,
                    DateCalculated = x.DateCalculated
                })
                .ToListAsync(token);
            appraisalDto.ReviewerScores = reviewerScores;

            foreach (var config in moduleConfigs)
            {
                var module = config.Module;
                var moduleScoreDto = new EmployeeModuleScoreDto
                {
                    ModuleName = module.ToString(),
                    IsScorable = config.IsScore ?? false,
                    Items = new List<EmployeeModuleItemDto>()
                };

                // Calculate average module score and total weightage
                var moduleGroup = moduleScores.Where(ms => ms.ModuleName == module).ToList();
                if (moduleGroup.Any())
                {
                    moduleScoreDto.AverageScore = moduleGroup.Average(ms => ms.AverageScore ?? 0);
                    moduleScoreDto.TotalWeightage = moduleGroup.FirstOrDefault()?.TotalWeightage;
                }
                else
                {
                    moduleScoreDto.AverageScore = null;
                    moduleScoreDto.TotalWeightage = null;
                }

                switch (module)
                {
                    case AppraisalModule.KRA:
                        var kraItems = await _dbContext.kRAEmps
                            .AsNoTracking()
                            .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId)
                            .Select(x => new EmployeeModuleItemDto
                            {
                                ItemId = x.KRAId,
                                ItemName = x.KRA != null ? x.KRA.Name : string.Empty,
                                Weightage = x.Weightage,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.KRAId
                                        && s.IsDelete == false)
                                    .Average(s => (double?)s.Score),
                                ReviewerAverageRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.KRAId
                                        && s.IsDelete == false)
                                    .Average(s => (decimal?)s.ReviewerRating),

                                Empscore = x.Empscore,
                                EmployeeComments = x.EmployeeRemarks ?? string.Empty,
                                Status = x.CompletionStatus,
                                UserDocument = x.UserDocument ?? string.Empty,
                                AdminDocument = x.AdminDocument ?? string.Empty,
                                AdminExpectation = _dbContext.VariableData
                                    .Where(v => v.Id == x.AdminExpectation)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,

                                EmployeeOutcome = _dbContext.VariableData
                                    .Where(v => v.Id == x.EmployeeOutcome)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,
                                
                                ReviewerScores = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.KRAId
                                        && s.IsDelete == false)
                                    .Select(s => new EmployeeModuleScoreDetailDto
                                    {
                                        ModuleName = s.ModuleName.ToString(),
                                        ItemId = s.ItemId,
                                        Weightage = s.Weightage,
                                        Score = s.Score,
                                        DateGiven = s.DateGiven
                                    })
                                    .ToList()
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(kraItems);
                        break;

                    case AppraisalModule.KPI:
                        var kpiItems = await _dbContext.kPIEmployees
                            .AsNoTracking()
                            .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId)
                            .Select(x => new EmployeeModuleItemDto
                            {
                                ItemId = x.KPIId,
                                ItemName = x.KPI != null ? x.KPI.Name : string.Empty,
                                Weightage = x.Weightage,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.KPIId
                                        && s.IsDelete == false)
                                    .Average(s => (double?)s.Score),
                                ReviewerAverageRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.KPIId
                                        && s.IsDelete == false)
                                    .Average(s => (decimal?)s.ReviewerRating),

                                Empscore = x.Empscore,
                                EmployeeComments = x.EmployeeComments ?? string.Empty,
                                Status = x.Status,
                                UserDocument = x.UserDocument ?? string.Empty,
                                AdminDocument = x.AdminDocument ?? string.Empty,
                                AdminComments = x.AdminComments ?? string.Empty,
                                AchievementPercentage = x.AchievementPercentage,
                                TargetValue = x.TargetValue,
                                ActualValue = x.ActualValue,
                                Unit = x.Unit,
                                ReviewerScores = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.KPIId
                                        && s.IsDelete == false)
                                    .Select(s => new EmployeeModuleScoreDetailDto
                                    {
                                        ModuleName = s.ModuleName.ToString(),
                                        ItemId = s.ItemId,
                                        Weightage = s.Weightage,
                                        Score = s.Score,
                                        DateGiven = s.DateGiven
                                    })
                                    .ToList()
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(kpiItems);
                        break;

                    case AppraisalModule.Goal:
                        var goalItems = await _dbContext.goalEmps
                            .AsNoTracking()
                            .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId)
                            .Select(x => new EmployeeModuleItemDto
                            {
                                ItemId = x.Id,
                                ItemName = x.TaskName ?? string.Empty,
                                Weightage = x.Weightage,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.IsDelete == false)
                                    .Average(s => (double?)s.Score),
                                ReviewerAverageRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.IsDelete == false)
                                    .Average(s => (decimal?)s.ReviewerRating),

                                Empscore = x.Empscore,
                                EmployeeComments = x.EmployeeComments ?? string.Empty,
                                Status = x.Status,
                                UserDocument = x.UserDocument ?? string.Empty,
                                AdminDocument = x.AdminDocument ?? string.Empty,
                                AdminExpectation = _dbContext.VariableData
                                    .Where(v => v.Id == x.AdminExpectation)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,

                                EmployeeOutcome = _dbContext.VariableData
                                    .Where(v => v.Id == x.EmployeeOutcome)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,
                               
                                GapAnalysis = x.GapAnalysis ?? string.Empty,

                                StartDate = x.StartDate.HasValue ? x.StartDate.Value.ToString("yyyy-MMM-dd") : "N/A",
                                EndDate = x.EndDate.HasValue ? x.EndDate.Value.ToString("yyyy-MMM-dd") : "N/A",
                                Progress = x.Progress,
                                ReviewerScores = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.IsDelete == false)
                                    .Select(s => new EmployeeModuleScoreDetailDto
                                    {
                                        ModuleName = s.ModuleName.ToString(),
                                        ItemId = s.ItemId,
                                        Weightage = s.Weightage,
                                        Score = s.Score,
                                        DateGiven = s.DateGiven
                                    })
                                    .ToList()
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(goalItems);
                        break;

                    case AppraisalModule.Project:
                        var projectItems = await _dbContext.projectContributors
                            .AsNoTracking()
                            .Where(x => x.ProjectAppraisal.AppraisalCycleId == appraisalCycleId && x.ContributorId == employeeId)
                            .Select(x => new EmployeeModuleItemDto
                            {
                                ItemId = x.ProjectAppraisalId,
                                ItemName = x.ProjectAppraisal != null ? x.ProjectAppraisal.ProjectName : string.Empty,
                                Weightage = x.EffortPercentage,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.ProjectAppraisalId
                                        && s.IsDelete == false)
                                    .Average(s => (double?)s.Score),
                                ReviewerAverageRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.ProjectAppraisalId
                                        && s.IsDelete == false)
                                    .Average(s => (decimal?)s.ReviewerRating),

                                Empscore = x.Empscore,
                                EmployeeComments = x.ContributionDescription ?? string.Empty,
                                Status = x.Status,
                                UserDocument = x.ContributorDocuments ?? string.Empty,
                                Deliverables = x.Deliverables ?? string.Empty,
                                TasksCompleted = x.TasksCompleted ?? string.Empty,
                                SkillsApplied = x.SkillsApplied ?? string.Empty,
                                
                                StartDate = x.ProjectAppraisal != null && x.ProjectAppraisal.StartDate.HasValue
    ? x.ProjectAppraisal.StartDate.Value.ToString("yyyy-MMM-dd")
    : "N/A",

                                EndDate = x.ProjectAppraisal != null && x.ProjectAppraisal.EndDate.HasValue
    ? x.ProjectAppraisal.EndDate.Value.ToString("yyyy-MMM-dd")
    : "N/A",

                                Role = x.Role ?? string.Empty,
                                HoursWorked = x.HoursWorked,
                                // Missing
                                ProjectDescription = x.ProjectAppraisal.Description,
                                AdminDocument = x.ProjectAppraisal.ProjectDocuments,
                                EffortPercentage = x.EffortPercentage,
                                ReviewerScores = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.ProjectAppraisalId
                                        && s.IsDelete == false)
                                    .Select(s => new EmployeeModuleScoreDetailDto
                                    {
                                        ModuleName = s.ModuleName.ToString(),
                                        ItemId = s.ItemId,
                                        Weightage = s.Weightage,
                                        Score = s.Score,
                                        DateGiven = s.DateGiven
                                    })
                                    .ToList()
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(projectItems);
                        break;

                    case AppraisalModule.Skill:
                        var skillItems = await _dbContext.EmpSkillPerformances
                            .AsNoTracking()
                            .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId)
                            .Select(x => new EmployeeModuleItemDto
                            {
                                ItemId = x.SkillID,
                                ItemName = x.Skill != null ? x.Skill.Name : string.Empty,
                                Weightage = x.Weightage,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.SkillID
                                        && s.IsDelete == false)
                                    .Average(s => (double?)s.Score),
                                ReviewerAverageRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.SkillID
                                        && s.IsDelete == false)
                                    .Average(s => (decimal?)s.ReviewerRating),

                                Empscore = x.Empscore,
                                EmployeeComments = x.EmployeeComments ?? string.Empty,
                                Status = x.Status,
                                UserDocument = x.UserDocument ?? string.Empty,
                                AdminDocument = x.AdminDocument ?? string.Empty,
                                AdminExpectation = _dbContext.VariableData
                                    .Where(v => v.Id == x.AdminExpectation)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,

                                EmployeeOutcome = _dbContext.VariableData
                                    .Where(v => v.Id == x.EmployeeOutcome)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,
                                AdminComments = x.AdminComments ?? string.Empty,
                                Applicable = _dbContext.VariableData
                                    .Where(v => v.Id == x.Applicable)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,

                                ReviewerScores = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.SkillID
                                        && s.IsDelete == false)
                                    .Select(s => new EmployeeModuleScoreDetailDto
                                    {
                                        ModuleName = s.ModuleName.ToString(),
                                        ItemId = s.ItemId,
                                        Weightage = s.Weightage,
                                        Score = s.Score,
                                        DateGiven = s.DateGiven
                                    })
                                    .ToList()
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(skillItems);
                        break;

                    case AppraisalModule.Competency:
                        var competencyItems = await _dbContext.employeeCompetencies
                            .AsNoTracking()
                            .Where(x => x.AppraisalCycleID == appraisalCycleId && x.EmpID == employeeId)
                            .Select(x => new EmployeeModuleItemDto
                            {
                                ItemId = x.Id,
                                ItemName = x.CompetencyName ?? string.Empty,
                                Weightage = x.Weightage,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.IsDelete == false)
                                    .Average(s => (double?)s.Score),
                                ReviewerAverageRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.IsDelete == false)
                                    .Average(s => (decimal?)s.ReviewerRating),

                                Empscore = x.Empscore,
                                EmployeeComments = x.EmployeeComments ?? string.Empty,
                                Status = x.Status,
                                UserDocument = x.UserDocument ?? string.Empty,
                                AdminDocument = x.AdminDocument ?? string.Empty,
                               
                                GapAnalysis = x.GapAnalysis ?? string.Empty,
                                AchievementPercentage = x.AchievementPercentage,
                                
                                ExpectedLevel = _dbContext.VariableData
                                    .Where(v => v.Id == x.ExpectedLevel)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,

                                ActualLevel = _dbContext.VariableData
                                    .Where(v => v.Id == x.ActualLevel)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,
                                AdminRemarks = x.AdminRemarks ?? string.Empty,
                                UserRemarks = x.UserRemarks ?? string.Empty,
                                ReviewerScores = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.IsDelete == false)
                                    .Select(s => new EmployeeModuleScoreDetailDto
                                    {
                                        ModuleName = s.ModuleName.ToString(),
                                        ItemId = s.ItemId,
                                        Weightage = s.Weightage,
                                        Score = s.Score,
                                        DateGiven = s.DateGiven
                                    })
                                    .ToList()
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(competencyItems);
                        break;

                    case AppraisalModule.Discipline:
                        var disciplineItems = await _dbContext.employeeDisciplines
                            .AsNoTracking()
                            .Where(x => x.AppraisalCycleID == appraisalCycleId && x.EmpID == employeeId)
                            .Select(x => new EmployeeModuleItemDto
                            {
                                ItemId = x.Id,
                                ItemName = x.DisciplineName ?? string.Empty,
                                Weightage = x.Weightage,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.IsDelete == false)
                                    .Average(s => (double?)s.Score),
                                ReviewerAverageRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.IsDelete == false)
                                    .Average(s => (decimal?)s.ReviewerRating),

                                Empscore = x.Empscore,
                                EmployeeComments = x.EmployeeComments ?? string.Empty,
                                Status = x.Status,
                                UserDocument = x.UserDocument ?? string.Empty,
                                AdminDocument = x.AdminDocument ?? string.Empty,
                                AdminExpectation = _dbContext.VariableData
                                    .Where(v => v.Id == x.AdminExpectation)
                                    .Select(v => v.Value)
                                    .FirstOrDefault() ?? string.Empty,

                                EmployeeResponse = x.EmployeeResponse ?? string.Empty,
                               
                                ReviewerScores = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.IsDelete == false)
                                    .Select(s => new EmployeeModuleScoreDetailDto
                                    {
                                        ModuleName = s.ModuleName.ToString(),
                                        ItemId = s.ItemId,
                                        Weightage = s.Weightage,
                                        Score = s.Score,
                                        DateGiven = s.DateGiven
                                    })
                                    .ToList()
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(disciplineItems);
                        break;

                    case AppraisalModule.Production:
                        var productionItems = await _dbContext.productionRecords
                            .AsNoTracking()
                            .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpID == employeeId)
                            .Select(x => new EmployeeModuleItemDto
                            {
                                ItemId = x.Id,
                                ItemName = x.ProductionItem ?? string.Empty,
                                Weightage = x.Weightage,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.IsDelete == false)
                                    .Average(s => (double?)s.Score),
                                ReviewerAverageRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.IsDelete == false)
                                    .Average(s => (decimal?)s.ReviewerRating),

                                Empscore = x.Empscore,
                                EmployeeComments = x.EmployeeComments ?? string.Empty,
                                Status = x.Status,
                                UserDocument = x.UserDocument ?? string.Empty,
                                AdminDocument = x.AdminDocument ?? string.Empty,
                                AchievementPercentage = x.AchievementPercentage,
                                Unit = x.UnitType ?? string.Empty,
                                TargetValue = x.TargetUnits,
                                ActualValue = x.UnitsProduced,
                                TargetEfficiency = x.TargetEfficiency,
                                EfficiencyRate = x.EfficiencyRate,
                                Remarks = x.Remarks ?? string.Empty,
                                AdminRemarks = x.AdminRemarks ?? string.Empty,

                                UserRemarks = string.Empty,
                                
                                ReviewerScores = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.IsDelete == false)
                                    .Select(s => new EmployeeModuleScoreDetailDto
                                    {
                                        ModuleName = s.ModuleName.ToString(),
                                        ItemId = s.ItemId,
                                        Weightage = s.Weightage,
                                        Score = s.Score,
                                        DateGiven = s.DateGiven
                                    })
                                    .ToList()
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(productionItems);
                        break;

                    case AppraisalModule.Documentation:
                        var documentationItems = await _dbContext.appraisalDocumentModules
                            .AsNoTracking()
                            .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpID == employeeId)
                            .Select(x => new EmployeeModuleItemDto
                            {
                                ItemId = x.Id,
                                ItemName = x.DocumentName ?? string.Empty,
                                Weightage = null,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.IsDelete == false)
                                    .Average(s => (double?)s.Score),
                                ReviewerAverageRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.IsDelete == false)
                                    .Average(s => (decimal?)s.ReviewerRating),

                                Empscore = x.Empscore,
                                EmployeeComments = x.EmployeeComments ?? string.Empty,
                                Status = x.Status,
                                UserDocument = x.UserDocument ?? string.Empty,
                                
                                ReviewerScores = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.IsDelete == false)
                                    .Select(s => new EmployeeModuleScoreDetailDto
                                    {
                                        ModuleName = s.ModuleName.ToString(),
                                        ItemId = s.ItemId,
                                        Weightage = s.Weightage,
                                        Score = s.Score,
                                        DateGiven = s.DateGiven
                                    })
                                    .ToList()
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(documentationItems);
                        break;

                    case AppraisalModule.Attendance:
                        var attendanceItems = await _dbContext.attendanceRecords
                            .AsNoTracking()
                            .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpID == employeeId)
                            .Select(x => new EmployeeModuleItemDto
                            {
                                ItemId = x.Id,
                                ItemName = "Attendance Record",
                                Weightage = null,
                                Score = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.IsDelete == false)
                                    .Average(s => (double?)s.Score),
                                ReviewerAverageRating = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.IsDelete == false)
                                    .Average(s => (decimal?)s.ReviewerRating),
                                // Missing
                                IsFetchFromAttendance = x.IsFetchFromAttendacne,
                                Empscore = x.Empscore,
                                EmployeeComments = x.UserRemarks ?? string.Empty,
                                Status = x.Status.HasValue ? (AppraisalStatus?)x.Status : null,
                                UserDocument = x.UserDocument ?? string.Empty,
                                PresentDays = x.PresentDays,
                                AbsentDays = x.AbsentDays,
                                Weekends = x.Weekends,
                                LateDays = x.LateDays,
                                Holidays = x.Holidays,
                                LeaveDays = x.LeaveDays,
                                TotalWorkingDays = x.TotalWorkingDays,
                                TotalLateDuration = x.TotalLateDuration,
                                TotalOvertimeDuration = x.TotalOvertimeDuration,
                                EffortPercentage = null,
                                ReviewerScores = _dbContext.appraisalModuleScoreDetails
                                    .Where(s => s.AppraisalCycleId == appraisalCycleId
                                        && s.EmpId == employeeId
                                        && s.ModuleName == module
                                        && s.ItemId == x.Id
                                        && s.IsDelete == false)
                                    .Select(s => new EmployeeModuleScoreDetailDto
                                    {
                                        ModuleName = s.ModuleName.ToString(),
                                        ItemId = s.ItemId,
                                        Weightage = s.Weightage,
                                        Score = s.Score,
                                        DateGiven = s.DateGiven
                                    })
                                    .ToList()
                            })
                            .ToListAsync(token);
                        moduleScoreDto.Items.AddRange(attendanceItems);
                        break;
                }

                if (moduleScoreDto.Items.Any())
                    appraisalDto.Modules.Add(moduleScoreDto);
            }

            return appraisalDto;
        }


        public async Task<EmployeeOwnAppraisalDto> LoadSummaryAndFeedbackForAllAsync(
            string appraisalCycleId,
            string employeeId,
            string companyId,
            CancellationToken token)
        {
            var dto = new Halda.Core.DTO.Performance.EmployeeOwnAppraisalDto();

            // ---------- 1. Summaries (Employee + Reviewers) ----------
            var summaries = await _dbContext.employeeSummaries
                .AsNoTracking()
                .Where(s => s.AppraisalCycleID == appraisalCycleId
                            && s.EmpID == employeeId
                            && s.CompanyId == companyId) // Added CompanyID filter
                .Select(s => new
                {
                    Summary = s,
                    IsEmployee = s.IsEmpSummary == true,
                    Reviewer = s.Reviewer,
                    Employee = s.Employee
                })
                .ToListAsync(token);

            foreach (var item in summaries)
            {
                var giver = item.IsEmployee ? item.Employee : item.Reviewer;
                dto.Summaries.Add(new Halda.Core.DTO.Performance.EmployeeSummaryDto
                {
                    GivenById = item.IsEmployee ? employeeId : item.Summary.ReviewerID,
                    GivenByName = $"{giver?.FirstName ?? ""} {giver?.LastName ?? ""}".Trim(),
                    GivenByCode = giver?.EmployeeCode ?? string.Empty,
                    GivenByType = item.IsEmployee ? "Employee" : "Reviewer",
                    QuestionText = item.Summary.QuestionText,
                    ResponseText = item.Summary.ResponseText,
                    IsVisibleToEmp = item.Summary.IsVisibleToEmp ?? false,
                    IsEmpSummary = item.Summary.IsEmpSummary ?? false,
                    DateAdded = item.Summary.DateAdded
                });
            }

            // ---------- 2. Feedbacks (Employee + Reviewers) ----------
            var feedbacks = await _dbContext.feedbacks
                .AsNoTracking()
                .Where(f => f.AppraisalCycleID == appraisalCycleId
                            && f.EmpID == employeeId
                            && f.CompanyId == companyId) // Added CompanyID filter
                .Select(f => new
                {
                    Feedback = f,
                    IsEmployee = f.IsEmpFeedback,
                    GivenBy = f.GivenBy,
                    Employee = f.Employee
                })
                .ToListAsync(token);

            foreach (var item in feedbacks)
            {
                var giver = item.IsEmployee ? item.Employee : item.GivenBy;
                dto.Feedbacks.Add(new Halda.Core.DTO.Performance.EmployeeFeedbackDto
                {
                    GivenById = item.IsEmployee ? employeeId : item.Feedback.GivenByEmpID,
                    GivenByName = item.IsEmployee
                        ? $"{item.Employee?.FirstName ?? ""} {item.Employee?.LastName ?? ""}".Trim()
                        : $"{giver?.FirstName ?? ""} {giver?.LastName ?? ""}".Trim(),
                    GivenByCode = giver?.EmployeeCode ?? string.Empty,
                    GivenByType = item.IsEmployee ? "Employee" : "Reviewer",
                    Comments = item.Feedback.Comments,
                    IsEmpFeedback = item.Feedback.IsEmpFeedback,
                    IsReviewerFeedback = item.Feedback.IsReviewerFeedback,
                    IsPublicFeedback = item.Feedback.IsPublicFeedback,
                    IsAnonymousFeedback = item.Feedback.IsAnonymousFeedback,
                    FeedbackType = item.Feedback.FeedbackType?.ToString(),
                    DateGiven = item.Feedback.DateGiven,
                    Rating = item.Feedback.Rating
                });
            }

            return dto;
        }

    }
}
