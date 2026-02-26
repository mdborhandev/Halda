using Halda.Core.DTO.Performance;
using Halda.Core.Enums;
using Halda.Core.Models.Performance;
using Halda.Core.Models.Variable;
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
    public class EmployeeSkillRepository : BaseRepository<EmpSkillPerformance, string>, IEmployeeSkillRepository
    {
        public EmployeeSkillRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<EmpSkillPerformanceViewModel>> GetEmployeeSkillsAsync(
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
                return new List<EmpSkillPerformanceViewModel>();
            }

            // Create from template if none exist
            var existingSkills = await _dbContext.EmpSkillPerformances
                .AnyAsync(x => x.CompanyId == comid &&
                               x.EmpId == empId &&
                               x.AppraisalCycleId == appraisalCycleId, token);

            if (!existingSkills)
            {
                var skillTemplates = await _dbContext.SkillTemplates
                    .Where(x => x.DesignationID == designationId && x.CompanyId == comid)
                    .ToListAsync(token);

                var newSkills = skillTemplates.Select(template => new EmpSkillPerformance
                {
                    EmpId = empId,
                    SkillID = template.SkillId,
                    CompanyId = comid,
                    AppraisalCycleId = appraisalCycleId,
                    Weightage = template.Weightage ?? 0m,
                    AdminDocument = template.DocumentFilePath,
                    UserDocument = null,
                    Applicable = template.Applicable,
                    AdminExpectation = null,
                    AdminComments = null,
                    EmployeeOutcome = null,
                    EmployeeComments = null,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow,
                    Status = 0,
                    CreatedByUserId = userid,
                    IsDelete = false
                }).ToList();

                if (newSkills.Count > 0)
                {
                    await _dbContext.EmpSkillPerformances.AddRangeAsync(newSkills, token);
                    await _dbContext.SaveChangesAsync(token);
                }
            }

            // FETCH with LEFT JOINs for TEXT values
            var skillData = await (
                from empSkill in _dbContext.EmpSkillPerformances
                join employee in _dbContext.Employees on empSkill.EmpId equals employee.Id
                join appraisalCycle in _dbContext.appraisalCycles on empSkill.AppraisalCycleId equals appraisalCycle.Id
                join skillMaster in _dbContext.SkillMasters on empSkill.SkillID equals skillMaster.Id

                // LEFT JOIN: AdminExpectation → VariableData
                join adminVar in _dbContext.VariableData
                    on new { Id = empSkill.AdminExpectation, Type = "Skill Expectation" } equals
                       new { Id = adminVar.Id, Type = adminVar.Type } into adminGj
                from adminVar in adminGj.DefaultIfEmpty()

                    // LEFT JOIN: EmployeeOutcome → VariableData
                join empOutcomeVar in _dbContext.VariableData
                    on new { Id = empSkill.EmployeeOutcome, Type = "Skill Outcome" } equals
                       new { Id = empOutcomeVar.Id, Type = empOutcomeVar.Type } into outcomeGj
                from empOutcomeVar in outcomeGj.DefaultIfEmpty()

                    // LEFT JOIN: Applicable → VariableData (Type = "Skill Applicable")
                join applicableVar in _dbContext.VariableData
                    on new { Id = empSkill.Applicable, Type = "Applicable Skill Type" } equals
                       new { Id = applicableVar.Id, Type = applicableVar.Type } into applicableGj
                from applicableVar in applicableGj.DefaultIfEmpty()

                where empSkill.EmpId == empId
                      && empSkill.CompanyId == comid
                      && empSkill.AppraisalCycleId == appraisalCycleId
                      && !empSkill.IsDelete

                select new EmpSkillPerformanceViewModel
                {
                    Id = empSkill.Id,
                    EmployeeId = empSkill.EmpId,
                    AppraisalCycleId = appraisalCycle.Id,
                    AppraisalCycleName = appraisalCycle.CycleName,
                    SkillId = empSkill.SkillID,
                    SkillName = skillMaster.Name,
                    AdminDocument = empSkill.AdminDocument,
                    UserDocument = empSkill.UserDocument,
                    Applicable = empSkill.Applicable,

                    // TEXT FROM VariableData
                    ApplicableText = applicableVar != null ? applicableVar.Value : null,

                    Weightage = empSkill.Weightage,
                    Status = empSkill.Status,
                    AdminExpectation = empSkill.AdminExpectation,
                    AdminComments = empSkill.AdminComments,
                    Empscore = empSkill.Empscore,
                    EmployeeOutcome = empSkill.EmployeeOutcome,
                    EmployeeComments = empSkill.EmployeeComments,
                    CompanyId = empSkill.CompanyId,
                    UserId = empSkill.CreatedByUserId,
                    DateAdded = empSkill.DateAdded,
                    DateUpdated = empSkill.DateUpdated,
                    IsDelete = empSkill.IsDelete,

                    AdminExpectationText = adminVar != null ? adminVar.Value : null,
                    EmployeeOutcomeText = empOutcomeVar != null ? empOutcomeVar.Value : null
                })
                .AsNoTracking()
                .ToListAsync(token);

            return skillData ?? new List<EmpSkillPerformanceViewModel>();
        }
    }
}