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
    public class EmpDisciplineRepository : BaseRepository<EmployeeDiscipline, string>, IEmpDisciplineRepository
    {
        public EmpDisciplineRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<DisciplineEmployeeViewModel>> GetEmployeeDisciplinesAsync(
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
                return new List<DisciplineEmployeeViewModel>();
            }

            // Create from template if none exist
            var existingDisciplines = await _dbContext.employeeDisciplines
                .AnyAsync(x => x.CompanyId == comid &&
                               x.EmpID == empId &&
                               x.AppraisalCycleID == appraisalCycleId, token);

            if (!existingDisciplines)
            {
                var disciplineTemplates = await _dbContext.disciplineTemplates
                    .Where(x => x.DesignationID == designationId && x.CompanyId == comid)
                    .ToListAsync(token);

                var newDisciplines = disciplineTemplates.Select(template => new EmployeeDiscipline
                {
                    EmpID = empId,
                    DisciplineName = template.DisciplineName,
                    CompanyId = comid,
                    AppraisalCycleID = appraisalCycleId,
                    Weightage = template.Weightage,
                    AdminDocument = template.AdminDocument,
                    UserDocument = null,
                    EmployeeComments = null,
                    AdminExpectation = null,
                    EmployeeResponse = null,
                    Status = 0,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow,
                    CreatedByUserId = userid,
                    IsDelete = false
                }).ToList();

                if (newDisciplines.Count > 0)
                {
                    await _dbContext.employeeDisciplines.AddRangeAsync(newDisciplines, token);
                    await _dbContext.SaveChangesAsync(token);
                }
            }

            // FETCH with LEFT JOIN to VariableData for AdminExpectation TEXT
            var disciplineData = await (
                from empDiscipline in _dbContext.employeeDisciplines
                join employee in _dbContext.Employees on empDiscipline.EmpID equals employee.Id
                join appraisalCycle in _dbContext.appraisalCycles on empDiscipline.AppraisalCycleID equals appraisalCycle.Id

                // LEFT JOIN: AdminExpectation → VariableData (Type = "Discipline Expectation")
                join adminVar in _dbContext.VariableData
                    on new { Id = empDiscipline.AdminExpectation, Type = "Discipline Expectation" } equals
                       new { Id = adminVar.Id, Type = adminVar.Type } into adminGj
                from adminVar in adminGj.DefaultIfEmpty()

                where empDiscipline.EmpID == empId
                      && empDiscipline.CompanyId == comid
                      && empDiscipline.AppraisalCycleID == appraisalCycleId
                      && !empDiscipline.IsDelete

                select new DisciplineEmployeeViewModel
                {
                    Id = empDiscipline.Id,
                    EmployeeId = empDiscipline.EmpID,
                    AppraisalCycleId = appraisalCycle.Id,
                    AppraisalCycleName = appraisalCycle.CycleName,
                    DisciplineName = empDiscipline.DisciplineName,
                    Weightage = (decimal)empDiscipline.Weightage,
                    AdminDocument = empDiscipline.AdminDocument,
                    UserDocument = empDiscipline.UserDocument,
                    Empscore = empDiscipline.Empscore,
                    EmployeeComments = empDiscipline.EmployeeComments,
                    AdminExpectation = empDiscipline.AdminExpectation,

                    // TEXT FROM VariableData
                    AdminExpectationText = adminVar != null ? adminVar.Value : null,

                    EmployeeResponse = empDiscipline.EmployeeResponse,
                    Status = empDiscipline.Status
                })
                .AsNoTracking()
                .ToListAsync(token);

            return disciplineData ?? new List<DisciplineEmployeeViewModel>();
        }
    }
}
