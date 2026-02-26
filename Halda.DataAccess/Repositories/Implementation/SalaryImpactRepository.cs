using Halda.Core.Enums;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SalaryImpactRepository : BaseRepository<SalaryImpact, string>, ISalaryImpactRepository
    {
        public SalaryImpactRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        // Main Method: GetEmployeesByCycleAsync
        public async Task<List<EmployeeSalaryImpactDto>> GetEmployeesByCycleAsync(
            string cycleId,
            string companyId,
            string statusFilter,
            string searchTerm,
            CancellationToken token,
            int page = 1,
            int size = 10)
        {
            if (string.IsNullOrEmpty(cycleId))
                throw new ArgumentException("Appraisal cycle ID cannot be null or empty.", nameof(cycleId));
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            // Base query: Only active (non-deleted) employees in the cycle
            var aceQuery = _dbContext.appraisalCycleEmployees
                .Include(ace => ace.Emp)
                    .ThenInclude(emp => emp.Department)
                .Include(ace => ace.Emp)
                    .ThenInclude(emp => emp.Designation)
                .Where(ace => ace.AppraisalCycleId == cycleId
                           && ace.Emp.CompanyId == companyId
                           && !ace.Emp.IsDelete);  // ← Critical filter: exclude deleted employees

            // Left joins for SalaryImpact, Cycle, and Score
            var query = from ace in aceQuery
                        join si in _dbContext.salaryImpacts
                            on new { EmpId = ace.EmpId, AppraisalCycleId = ace.AppraisalCycleId }
                            equals new { EmpId = si.EmpID, AppraisalCycleId = si.AppraisalCycleId } into siGroup
                        from si in siGroup.DefaultIfEmpty()
                        join cycle in _dbContext.appraisalCycles
                            on ace.AppraisalCycleId equals cycle.Id into cycleGroup
                        from cycle in cycleGroup.DefaultIfEmpty()
                        join aes in _dbContext.appraisalEmployeeScores
                            on new { AppraisalCycleId = ace.AppraisalCycleId, EmpId = ace.EmpId }
                            equals new { AppraisalCycleId = aes.AppraisalCycleId, EmpId = aes.EmpId } into aesGroup
                        from aes in aesGroup.DefaultIfEmpty()
                        select new { ace, si, cycle, aes };

            // Apply status filter
            switch (statusFilter)
            {
                case "NotProcessed":
                    query = query.Where(x => x.si == null);
                    break;
                case "InProgress":
                    query = query.Where(x => x.si != null && x.si.Status == AppraisalStatus.UnderReview);
                    break;
                case "Finalized":
                    query = query.Where(x => x.si != null && x.si.Status == AppraisalStatus.Finalized);
                    break;
            }

            // Load salary increment template (cycle-specific → company default)
            var templateAssignment = await _dbContext.SalaryIncrementTemplateAssignments
                .Include(a => a.Template)
                    .ThenInclude(t => t.Rules)
                .FirstOrDefaultAsync(a => a.AppraisalCycleId == cycleId && !a.IsDelete, token);

            SalaryIncrementTemplate template = (templateAssignment?.Template != null && !templateAssignment.Template.IsDelete)
                ? templateAssignment.Template
                : await _dbContext.SalaryIncrementTemplates
                    .Include(t => t.Rules)
                    .FirstOrDefaultAsync(t => t.IsDefault && t.CompanyId == companyId && !t.IsDelete, token);

            // Project to DTO - prefer manual values
            var dtoQuery = query.Select(x => new EmployeeSalaryImpactDto
            {
                AppraisalCycleEmployeeId = x.ace.Id,
                EmpId = x.ace.EmpId,
                FirstName = x.ace.Emp.FirstName,
                LastName = x.ace.Emp.LastName,
                EmployeeCode = x.ace.Emp.EmployeeCode,
                PhotoPath = x.ace.Emp.PhotoPath,
                DepartmentName = x.ace.Emp.Department != null ? x.ace.Emp.Department.DeptName : null,
                DesignationName = x.ace.Emp.Designation != null ? x.ace.Emp.Designation.DesigName : null,

                ImpactType = x.si != null ? x.si.ImpactType : (x.cycle != null ? x.cycle.HitType : null),
                Amount = x.si != null ? x.si.Amount : null, // Manual first
                Reason = x.si != null ? x.si.Reason : null,
                Status = x.si != null ? x.si.Status : null,
                IsSalaryImpacted = x.cycle != null ? x.cycle.IsHitSalary : false,

                OverallAverageScore = x.aes != null ? x.aes.OverallAverageScore : null,
                DateCalculated = x.aes != null ? x.aes.DateCalculated : null,
                AppraisalStatus = x.ace.Status,

                ProcessStatus = x.si == null ? "NotProcessed" :
                               (x.si.Status == AppraisalStatus.UnderReview ? "InProgress" :
                               (x.si.Status == AppraisalStatus.Finalized ? "Finalized" : "NotProcessed"))
            });

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                var st = searchTerm.Trim().ToLower();
                dtoQuery = dtoQuery.Where(dto =>
                    (dto.FirstName ?? "").ToLower().Contains(st) ||
                    (dto.LastName ?? "").ToLower().Contains(st) ||
                    (dto.EmployeeCode ?? "").ToLower().Contains(st) ||
                    (dto.DepartmentName ?? "").ToLower().Contains(st) ||
                    (dto.DesignationName ?? "").ToLower().Contains(st));
            }

            // Execute with paging
            var employees = await dtoQuery
                .OrderBy(dto => dto.EmployeeCode)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            // Post-processing: Auto-suggest Amount for NotProcessed employees
            foreach (var emp in employees)
            {
                if (emp.Amount.HasValue)
                    continue; // Already manually set

                decimal? suggestedAmount = null;
                string suggestedType = null;

                // 1. Template rule match
                var rule = FindMatchingRule(emp.OverallAverageScore, template);
                if (rule != null)
                {
                    suggestedType = rule.IncrementType;
                    suggestedAmount = rule.Value;
                }
                // 2. Fallback to cycle settings
                else if (emp.IsSalaryImpacted)
                {
                    var cycle = await _dbContext.appraisalCycles
                        .FirstOrDefaultAsync(c => c.Id == cycleId, token);

                    if (cycle != null)
                    {
                        suggestedType = cycle.HitType;
                        suggestedAmount = cycle.HitAmount;
                    }
                }

                if (suggestedAmount.HasValue)
                {
                    emp.Amount = suggestedAmount;
                    emp.ImpactType = suggestedType ?? emp.ImpactType;
                    emp.Reason ??= "Auto-calculated based on performance score";
                }
            }

            return employees;
        }

        // Total Count Method - Now with consistent IsDelete filter
        public async Task<int> GetTotalEmployeeCountByCycleAsync(
            string cycleId,
            string companyId,
            string statusFilter,
            string searchTerm,
            CancellationToken token)
        {
            if (string.IsNullOrEmpty(cycleId))
                throw new ArgumentException("Appraisal cycle ID cannot be null or empty.", nameof(cycleId));
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var aceQuery = _dbContext.appraisalCycleEmployees
                .Include(ace => ace.Emp)
                    .ThenInclude(emp => emp.Department)
                .Include(ace => ace.Emp)
                    .ThenInclude(emp => emp.Designation)
                .Where(ace => ace.AppraisalCycleId == cycleId
                           && ace.Emp.CompanyId == companyId
                           && !ace.Emp.IsDelete);  // ← Consistent filter added

            var query = from ace in aceQuery
                        join si in _dbContext.salaryImpacts
                            on new { EmpId = ace.EmpId, AppraisalCycleId = ace.AppraisalCycleId }
                            equals new { EmpId = si.EmpID, AppraisalCycleId = si.AppraisalCycleId } into siGroup
                        from si in siGroup.DefaultIfEmpty()
                        join aes in _dbContext.appraisalEmployeeScores
                            on new { AppraisalCycleId = ace.AppraisalCycleId, EmpId = ace.EmpId }
                            equals new { AppraisalCycleId = aes.AppraisalCycleId, EmpId = aes.EmpId } into aesGroup
                        from aes in aesGroup.DefaultIfEmpty()
                        select new { ace, si, aes };

            // Status filter
            switch (statusFilter)
            {
                case "NotProcessed":
                    query = query.Where(x => x.si == null);
                    break;
                case "InProgress":
                    query = query.Where(x => x.si != null && x.si.Status == AppraisalStatus.UnderReview);
                    break;
                case "Finalized":
                    query = query.Where(x => x.si != null && x.si.Status == AppraisalStatus.Finalized);
                    break;
            }

            // Search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                var st = searchTerm.Trim().ToLower();
                query = query.Where(x =>
                    (x.ace.Emp.FirstName ?? "").ToLower().Contains(st) ||
                    (x.ace.Emp.LastName ?? "").ToLower().Contains(st) ||
                    (x.ace.Emp.EmployeeCode ?? "").ToLower().Contains(st) ||
                    (x.ace.Emp.Department != null ? x.ace.Emp.Department.DeptName.ToLower() : "").Contains(st) ||
                    (x.ace.Emp.Designation != null ? x.ace.Emp.Designation.DesigName.ToLower() : "").Contains(st));
            }

            return await query.CountAsync(token);
        }

        // Helper: Find matching rule
        private SalaryIncrementTemplateRule FindMatchingRule(double? score, SalaryIncrementTemplate template)
        {
            if (!score.HasValue || template == null || !template.Rules.Any())
                return null;

            return template.Rules
                .Where(r => !r.IsDelete && score.Value >= r.MinScore && score.Value <= r.MaxScore)
                .OrderBy(r => r.DisplayOrder)
                .FirstOrDefault();
        }

        // Process Salary Impacts - Already had IsDelete filter, kept consistent
        public async Task<ProcessResult> ProcessSalaryImpactsAsync(
            string cycleId,
            string companyId,
            List<EmployeeSalaryImpact> employees,
            CancellationToken token)
        {
            try
            {
                var cycle = await _dbContext.appraisalCycles
                    .FirstOrDefaultAsync(c => c.Id == cycleId, token);

                if (cycle == null)
                    return new ProcessResult { Success = false, Message = "Appraisal cycle not found." };

                int processedCount = 0;

                foreach (var empData in employees)
                {
                    var cycleEmployee = await _dbContext.appraisalCycleEmployees
                        .Include(ace => ace.Emp)
                        .FirstOrDefaultAsync(ace =>
                            ace.AppraisalCycleId == cycleId
                            && ace.EmpId == empData.EmployeeId
                            && ace.Emp.CompanyId == companyId
                            && !ace.Emp.IsDelete, token);  // ← Consistent IsDelete filter

                    if (cycleEmployee == null)
                        continue;

                    var existingSalaryImpact = await _dbContext.salaryImpacts
                        .FirstOrDefaultAsync(si =>
                            si.EmpID == empData.EmployeeId
                            && si.AppraisalCycleId == cycleId, token);

                    if (existingSalaryImpact == null)
                    {
                        var newSalaryImpact = new SalaryImpact
                        {
                            Id = Guid.NewGuid().ToString(),
                            EmpID = empData.EmployeeId,
                            AppraisalCycleId = cycleId,
                            CompanyId = companyId,
                            ImpactType = empData.ImpactType ?? "Fixed",
                            Amount = empData.Amount,
                            Reason = empData.Reason ?? "Processed from appraisal cycle",
                            Status = AppraisalStatus.UnderReview,
                            DateAdded = DateTime.UtcNow,
                            DateUpdated = DateTime.UtcNow
                        };

                        await _dbContext.salaryImpacts.AddAsync(newSalaryImpact, token);
                        processedCount++;
                    }
                    else
                    {
                        existingSalaryImpact.ImpactType = empData.ImpactType ?? existingSalaryImpact.ImpactType;
                        existingSalaryImpact.Amount = empData.Amount;
                        existingSalaryImpact.Reason = empData.Reason ?? existingSalaryImpact.Reason;
                        existingSalaryImpact.CompanyId = companyId;
                        existingSalaryImpact.DateUpdated = DateTime.UtcNow;

                        _dbContext.salaryImpacts.Update(existingSalaryImpact);
                        processedCount++;
                    }
                }

                if (processedCount > 0)
                    await _dbContext.SaveChangesAsync(token);

                return new ProcessResult
                {
                    Success = true,
                    ProcessedCount = processedCount,
                    Message = $"Successfully processed {processedCount} employee(s)."
                };
            }
            catch (Exception ex)
            {
                return new ProcessResult
                {
                    Success = false,
                    Message = "Error processing salary impacts: " + ex.Message
                };
            }
        }

        public async Task<WithdrawResult> WithdrawSalaryImpactsAsync(
    string cycleId,
    string companyId,
    List<string> employeeIds,
    CancellationToken token)
        {
            try
            {
                // Verify the appraisal cycle exists
                var cycle = await _dbContext.appraisalCycles
                    .FirstOrDefaultAsync(c => c.Id == cycleId, token);

                if (cycle == null)
                {
                    return new WithdrawResult
                    {
                        Success = false,
                        Message = "Appraisal cycle not found."
                    };
                }

                int withdrawnCount = 0;

                foreach (var employeeId in employeeIds)
                {
                    // Find the salary impact record for this employee and cycle
                    var salaryImpact = await _dbContext.salaryImpacts
                        .FirstOrDefaultAsync(si =>
                            si.EmpID == employeeId
                            && si.AppraisalCycleId == cycleId
                            && si.CompanyId == companyId
                            && si.Status == AppraisalStatus.UnderReview, token);

                    if (salaryImpact != null)
                    {
                        // Remove the salary impact record
                        _dbContext.salaryImpacts.Remove(salaryImpact);
                        withdrawnCount++;
                    }
                }

                if (withdrawnCount > 0)
                {
                    await _dbContext.SaveChangesAsync(token);
                }

                return new WithdrawResult
                {
                    Success = true,
                    WithdrawnCount = withdrawnCount,
                    Message = withdrawnCount > 0
                        ? $"Successfully withdrawn {withdrawnCount} employee(s)."
                        : "No eligible salary impacts found to withdraw."
                };
            }
            catch (Exception ex)
            {
                return new WithdrawResult
                {
                    Success = false,
                    Message = "Error withdrawing salary impacts: " + ex.Message
                };
            }
        }

        public class WithdrawResult
        {
            public bool Success { get; set; }
            public int WithdrawnCount { get; set; }
            public string Message { get; set; }
        }
    }
}
