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
    public class EmpCompetencyRepository : BaseRepository<EmployeeCompetency, string>, IEmpCompetencyRepository
    {
        public EmpCompetencyRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<CompetencyEmployeeViewModel>> GetEmployeeCompetenciesAsync(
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
                return new List<CompetencyEmployeeViewModel>();
            }

            // Create from template if none exist
            var existingCompetencies = await _dbContext.employeeCompetencies
                .AnyAsync(x => x.CompanyId == comid &&
                               x.EmpID == empId &&
                               x.AppraisalCycleID == appraisalCycleId, token);

            if (!existingCompetencies)
            {
                var competencyTemplates = await _dbContext.competenciesTemplates
                    .Where(x => x.DesignationID == designationId && x.CompanyId == comid)
                    .ToListAsync(token);

                var newCompetencies = competencyTemplates.Select(template => new EmployeeCompetency
                {
                    EmpID = empId,
                    CompetencyName = template.CompetencyName,
                    CompanyId = comid,
                    AppraisalCycleID = appraisalCycleId,
                    Weightage = template.Weightage,
                    ExpectedLevel = template.ExpectedLevel,
                    AdminDocument = template.AdminDocument,
                    AdminRemarks = template.AdminRemarks,
                    UserDocument = null,
                    UserRemarks = null,
                    GapAnalysis = null,
                    AchievementPercentage = null,
                    EmployeeComments = null,
                    Status = 0,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow,
                    CreatedByUserId = userid,
                    IsDelete = false
                }).ToList();

                if (newCompetencies.Count > 0)
                {
                    await _dbContext.employeeCompetencies.AddRangeAsync(newCompetencies, token);
                    await _dbContext.SaveChangesAsync(token);
                }
            }

            // FETCH with LEFT JOINs to VariableData for TEXT values
            var competencyData = await (
                from empCompetency in _dbContext.employeeCompetencies
                join employee in _dbContext.Employees on empCompetency.EmpID equals employee.Id
                join appraisalCycle in _dbContext.appraisalCycles on empCompetency.AppraisalCycleID equals appraisalCycle.Id

                // LEFT JOIN: ExpectedLevel → VariableData (Type = "Competency Expected Level")
                join expectedLevelVar in _dbContext.VariableData
                    on new { Id = empCompetency.ExpectedLevel, Type = "Competency Expectation" } equals
                       new { Id = expectedLevelVar.Id, Type = expectedLevelVar.Type } into expectedGj
                from expectedLevelVar in expectedGj.DefaultIfEmpty()

                    // LEFT JOIN: ActualLevel → VariableData (Type = "Competency Actual Level")
                join actualLevelVar in _dbContext.VariableData
                    on new { Id = empCompetency.ActualLevel, Type = "Competency Outcome" } equals
                       new { Id = actualLevelVar.Id, Type = actualLevelVar.Type } into actualGj
                from actualLevelVar in actualGj.DefaultIfEmpty()

                where empCompetency.EmpID == empId
                      && empCompetency.CompanyId == comid
                      && empCompetency.AppraisalCycleID == appraisalCycleId
                      && !empCompetency.IsDelete

                select new CompetencyEmployeeViewModel
                {
                    Id = empCompetency.Id,
                    EmployeeId = empCompetency.EmpID,
                    AppraisalCycleId = appraisalCycle.Id,
                    AppraisalCycleName = appraisalCycle.CycleName,
                    CompetencyName = empCompetency.CompetencyName,
                    Weightage = empCompetency.Weightage,
                    ExpectedLevel = empCompetency.ExpectedLevel,
                    ActualLevel = empCompetency.ActualLevel,

                    // TEXT VALUES FROM VariableData
                    ExpectedLevelText = expectedLevelVar != null ? expectedLevelVar.Value : null,
                    ActualLevelText = actualLevelVar != null ? actualLevelVar.Value : null,

                    AdminDocument = empCompetency.AdminDocument,
                    UserDocument = empCompetency.UserDocument,
                    AdminRemarks = empCompetency.AdminRemarks,
                    UserRemarks = empCompetency.UserRemarks,
                    GapAnalysis = empCompetency.GapAnalysis,
                    AchievementPercentage = empCompetency.AchievementPercentage,
                    EmployeeComments = empCompetency.EmployeeComments,
                    Empscore = empCompetency.Empscore,
                    Status = empCompetency.Status
                })
                .AsNoTracking()
                .ToListAsync(token);

            return competencyData ?? new List<CompetencyEmployeeViewModel>();
        }
    }
}
