using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmpKRARepository : BaseRepository<KRAEmp, string>, IEmpKRARepository
    {
        public EmpKRARepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<KRAEmployeeViewModel>> GetEmployeeKRAsAsync(
     string appraisalCycleId,
     string empId,
     string comid,
     string userid,
     CancellationToken token)
        {
            // Get designationId from employee
            var designationId = await _dbContext.Employees
                .Where(e => e.Id == empId && e.CompanyId == comid)
                .Select(e => e.DesignationId)
                .FirstOrDefaultAsync(token);

            if (string.IsNullOrEmpty(designationId))
            {
                return new List<KRAEmployeeViewModel>();
            }

            // -----------------------------------------------------------------
            // 1. Create KRAs from template if none exist (unchanged)
            // -----------------------------------------------------------------
            var existingKRAs = await _dbContext.kRAEmps
                .AnyAsync(x => x.CompanyId == comid &&
                               x.EmpId == empId &&
                               x.AppraisalCycleId == appraisalCycleId, token);

            if (!existingKRAs)
            {
                var kraTemplates = await _dbContext.kRATemplates
                    .Where(x => x.DesignationId == designationId && x.CompanyId == comid)
                    .ToListAsync(token);

                var newKRAs = kraTemplates.Select(template => new KRAEmp
                {
                    EmpId = empId,
                    KRAId = template.KRAId,
                    CompanyId = comid,
                    AppraisalCycleId = appraisalCycleId,
                    Weightage = template.Weightage,
                    UserDocument = null,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow,
                    AdminDocument = template.AdminDocument,
                    AdminExpectation = template.AdminExpectation,
                    EmployeeOutcome = null,
                    EmployeeRemarks = null,
                    CreatedByUserId = userid,
                    CompletionStatus = 0,
                    IsDelete = false
                }).ToList();

                if (newKRAs.Count > 0)
                {
                    await _dbContext.kRAEmps.AddRangeAsync(newKRAs, token);
                    await _dbContext.SaveChangesAsync(token);
                }
            }

            // -----------------------------------------------------------------
            // 2. FETCH KRAs + JOIN VariableData for Text values
            // -----------------------------------------------------------------
            var kraData = await (
                from kraEmp in _dbContext.kRAEmps
                join employee in _dbContext.Employees on kraEmp.EmpId equals employee.Id
                join kraMaster in _dbContext.kRAMasters on kraEmp.KRAId equals kraMaster.Id
                join appraisalCycle in _dbContext.appraisalCycles on kraEmp.AppraisalCycleId equals appraisalCycle.Id

                // LEFT JOIN for AdminExpectation (Type = "KRA Expectation")
                join adminVar in _dbContext.VariableData
                    on new { Id = kraEmp.AdminExpectation, Type = "KRA Expectation" } equals
                       new { Id = adminVar.Id, Type = adminVar.Type } into adminGj
                from adminVar in adminGj.DefaultIfEmpty()

                    // LEFT JOIN for EmployeeOutcome (Type = "KRA Outcome")
                join empOutcomeVar in _dbContext.VariableData
                    on new { Id = kraEmp.EmployeeOutcome, Type = "KRA Outcome" } equals
                       new { Id = empOutcomeVar.Id, Type = empOutcomeVar.Type } into outcomeGj
                from empOutcomeVar in outcomeGj.DefaultIfEmpty()

                where kraEmp.EmpId == empId
                      && kraEmp.CompanyId == comid
                      && kraEmp.AppraisalCycleId == appraisalCycleId
                      && !kraEmp.IsDelete

                select new KRAEmployeeViewModel
                {
                    Id = kraEmp.Id,
                    EmployeeId = kraEmp.EmpId,
                    AppraisalCycleId = appraisalCycle.Id,
                    KraId = kraMaster.Id,
                    KraName = kraMaster.Name,
                    Weightage = kraEmp.Weightage,
                    AdminDocument = kraEmp.AdminDocument,
                    UserDocument = kraEmp.UserDocument,
                    EmployeeRemarks = kraEmp.EmployeeRemarks,
                    EmployeeOutcome = kraEmp.EmployeeOutcome,
                    AdminExpectation = kraEmp.AdminExpectation,
                    CompletionStatus = kraEmp.CompletionStatus,
                    Empscore = kraEmp.Empscore,

                    // TEXT VALUES FROM VariableData
                    AdminExpectationText = adminVar != null ? adminVar.Value : null,
                    EmployeeOutcomeText = empOutcomeVar != null ? empOutcomeVar.Value : null
                })
                .AsNoTracking()
                .ToListAsync(token);

            return kraData ?? new List<KRAEmployeeViewModel>();
        }
    }
}
