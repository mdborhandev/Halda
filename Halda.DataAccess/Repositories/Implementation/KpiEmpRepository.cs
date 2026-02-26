using Halda.Core.DTO.Performance;
using Halda.Core.Enums;
using Halda.Core.Models.Learning;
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
    internal class KpiEmpRepository : BaseRepository<KPIEmployee, string>, IKpiEmpRepository
    {
        public KpiEmpRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<KPIEmployeeViewModel>> GetEmployeeKPIsAsync(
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
                return new List<KPIEmployeeViewModel>(); // Employee not found or no designation
            }

            // Check if there are any existing KPIs for the employee
            var existingKPIs = await _dbContext.kPIEmployees
                .AnyAsync(x => x.CompanyId == comid &&
                               x.EmpId == empId &&
                               x.AppraisalCycleId == appraisalCycleId &&
                               !x.IsDelete, token);

            if (!existingKPIs)
            {
                // Fetch KPI templates for the employee's designation
                var kpiTemplates = await _dbContext.KPITemplates
                    .Where(x => x.DesignationId == designationId &&
                                x.CompanyId == comid)
                    .ToListAsync(token);

                // Create new KPIs from the template
                var newKPIs = kpiTemplates.Select(template => new KPIEmployee
                {
                    EmpId = empId,
                    KPIId = template.KPIId ?? string.Empty, // Use template KPIId or empty string
                    KRAId = template.KRAId, // Nullable, as per template
                    CompanyId = comid,
                    AppraisalCycleId = appraisalCycleId,
                    Unit = template.Unit != null ? template.Unit : "Number", // Default to "Number" if Unit is null
                    Weightage = template.Weightage != null ? template.Weightage : 0, // Default to 0 if Weightage is null
                    TargetValue = template.DefaultTarget != null ? template.DefaultTarget : 0, // Default to 0 if DefaultTarget is null
                    ActualValue = 0, // Default for ActualValue (not in template)
                    EmployeeComments = string.Empty, // Default for EmployeeComments
                    AchievementPercentage = 0m, // Default for decimal AchievementPercentage
                    UserDocument = string.Empty, // Default for UserDocument
                    AdminDocument = template.AdminDocument,
                    AdminComments = template.AdminComments,
                    Status = 0,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow,
                    CreatedByUserId = userid,
                    IsDelete = false
                }).ToList();

                if (newKPIs.Count > 0)
                {
                    await _dbContext.kPIEmployees.AddRangeAsync(newKPIs, token);
                    await _dbContext.SaveChangesAsync(token);
                }
            }

            // Fetch raw data, avoiding null-coalescing operators in the query
            var kpiData = await (from kpiEmployee in _dbContext.kPIEmployees
                                 join employee in _dbContext.Employees on kpiEmployee.EmpId equals employee.Id
                                 join appraisalCycle in _dbContext.appraisalCycles on kpiEmployee.AppraisalCycleId equals appraisalCycle.Id
                                 join kpiMaster in _dbContext.kPIMasters on kpiEmployee.KPIId equals kpiMaster.Id
                                 join kraMaster in _dbContext.kRAMasters on kpiEmployee.KRAId equals kraMaster.Id into kraJoin
                                 from kra in kraJoin.DefaultIfEmpty()
                                 join kpiTemplate in _dbContext.KPITemplates
                                     on new { kpiEmployee.KPIId, kpiEmployee.KRAId, kpiEmployee.AppraisalCycleId, DesignationId = employee.DesignationId }
                                     equals new { kpiTemplate.KPIId, kpiTemplate.KRAId, kpiTemplate.AppraisalCycleId, kpiTemplate.DesignationId } into templateJoin
                                 from template in templateJoin.DefaultIfEmpty()
                                 where kpiEmployee.EmpId == empId
                                       && kpiEmployee.CompanyId == comid
                                       && kpiEmployee.AppraisalCycleId == appraisalCycleId
                                       && !kpiEmployee.IsDelete
                                 select new KPIEmployeeViewModel
                                 {
                                     Id = kpiEmployee.Id,
                                     EmployeeId = kpiEmployee.EmpId,
                                     AppraisalCycleId = appraisalCycle.Id,
                                     KPIId = kpiEmployee.KPIId, // Direct from kpiEmployee, no fallback
                                     KPIName = kpiMaster.Name, // Direct from kpiMaster, no fallback
                                     KRAId = kpiEmployee.KRAId, // Direct from kpiEmployee, no fallback
                                     Empscore = kpiEmployee.Empscore, // Direct from kpiEmployee, no fallback
                                     KRAName = kra != null ? kra.Name : null, // Direct from kraMaster, null if not available
                                     Unit = kpiEmployee.Unit != null ? kpiEmployee.Unit : (template != null && template.Unit != null ? template.Unit : "Number"), // kpiEmployee -> template -> default
                                     Weightage = kpiEmployee.Weightage != null ? kpiEmployee.Weightage : (template != null && template.Weightage != null ? template.Weightage : 0), // kpiEmployee -> template -> default
                                     TargetValue = kpiEmployee.TargetValue != null ? kpiEmployee.TargetValue : (template != null && template.DefaultTarget != null ? template.DefaultTarget : 0), // kpiEmployee -> template -> default
                                     ActualValue = kpiEmployee.ActualValue != null ? kpiEmployee.ActualValue : 0, // kpiEmployee -> default
                                     EmployeeComments = kpiEmployee.EmployeeComments != null ? kpiEmployee.EmployeeComments : string.Empty, // kpiEmployee -> default
                                     AchievementPercentage = kpiEmployee.AchievementPercentage != null ? kpiEmployee.AchievementPercentage : 0m, // kpiEmployee -> default
                                     AdminComments = kpiEmployee.AdminComments != null ? kpiEmployee.AdminComments : string.Empty, // kpiEmployee -> default
                                     AdminDocument = kpiEmployee.AdminDocument != null ? kpiEmployee.AdminDocument : string.Empty, // kpiEmployee -> default
                                     UserDocument = kpiEmployee.UserDocument != null ? kpiEmployee.UserDocument : string.Empty, // kpiEmployee -> default
                                     CompletionStatus = kpiEmployee.Status != null ? kpiEmployee.Status : AppraisalStatus.Pending // kpiEmployee -> default
                                 })
                                .AsNoTracking()
                                .ToListAsync(token);

            return kpiData ?? new List<KPIEmployeeViewModel>();
        }

    }
}