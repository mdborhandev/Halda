using Halda.Core.DTO.Performance;
using Halda.Core.Enums;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmpProductionRecordRepository : BaseRepository<ProductionRecord, string>, IEmpProductionRecordRepository
    {
        public EmpProductionRecordRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<ProductionRecordViewModel>> GetEmployeeProductionRecordsAsync(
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
                return new List<ProductionRecordViewModel>(); // Employee not found or no designation
            }

            // Check if there are any existing production records for the employee
            var existingRecords = await _dbContext.productionRecords
                .AnyAsync(x => x.CompanyId == comid &&
                               x.EmpID == empId &&
                               x.AppraisalCycleId == appraisalCycleId, token);

            if (!existingRecords)
            {
                // If no existing records, create new records from the template
                var productionTemplates = await _dbContext.productionTemplates
                    .Where(x => x.DesignationID == designationId &&
                                x.CompanyId == comid)
                    .ToListAsync(token);

                var newRecords = productionTemplates.Select(template => new ProductionRecord
                {
                    EmpID = empId,
                    ProductionItem = template.ProductionItem,
                    UnitType = template.UnitType,
                    CompanyId = comid,
                    AppraisalCycleId = appraisalCycleId,
                    Weightage = template.Weightage,
                    TargetUnits = template.TargetUnits,
                    TargetEfficiency = template.TargetEfficiency,
                    UnitsProduced = template.UnitsProduced ?? 0,
                    EfficiencyRate = template.EfficiencyRate ?? 0,
                    Remarks = template.Remarks,
                    AdminDocument = template.AdminDocuments, // Changed from AdminDocuments
                    UserDocument = null, // Changed from UserDocuments
                    EmployeeComments = null,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow,
                    Status = 0,
                    CreatedByUserId = userid,
                    IsDelete = false
                }).ToList();

                if (newRecords.Count > 0)
                {
                    await _dbContext.productionRecords.AddRangeAsync(newRecords, token);
                    await _dbContext.SaveChangesAsync(token);
                }
            }

            // Fetch all data
            var productionData = await (from prodRecord in _dbContext.productionRecords
                                        join employee in _dbContext.Employees on prodRecord.EmpID equals employee.Id
                                        join appraisalCycle in _dbContext.appraisalCycles on prodRecord.AppraisalCycleId equals appraisalCycle.Id
                                        where prodRecord.EmpID == empId
                                              && prodRecord.CompanyId == comid
                                              && prodRecord.AppraisalCycleId == appraisalCycleId
                                              && !prodRecord.IsDelete
                                        select new ProductionRecordViewModel
                                        {
                                            Id = prodRecord.Id,
                                            EmployeeId = prodRecord.EmpID,
                                            AppraisalCycleId = appraisalCycle.Id,
                                            AppraisalCycleName = appraisalCycle.CycleName,
                                            ProductionItem = prodRecord.ProductionItem,
                                            Empscore = prodRecord.Empscore,
                                            UnitType = prodRecord.UnitType,
                                            Weightage = prodRecord.Weightage,
                                            TargetUnits = prodRecord.TargetUnits,
                                            TargetEfficiency = prodRecord.TargetEfficiency,
                                            UnitsProduced = prodRecord.UnitsProduced,
                                            EfficiencyRate = prodRecord.EfficiencyRate,
                                            Remarks = prodRecord.Remarks,
                                            AdminDocument = prodRecord.AdminDocument, // Changed from AdminDocuments
                                            UserDocument = prodRecord.UserDocument, // Changed from UserDocuments
                                            EmployeeComments = prodRecord.EmployeeComments,
                                            AdminRemarks = prodRecord.AdminRemarks,
                                            AchievementPercentage = prodRecord.AchievementPercentage,
                                            Status = prodRecord.Status
                                        })
                                       .AsNoTracking()
                                       .ToListAsync(token);

            return productionData ?? new List<ProductionRecordViewModel>();
        }
    }
}