using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace Halda.DataAccess.Repositories.Implementation
{
    public class ProductionTemplatesRepository : BaseRepository<ProductionTemplate, string>, IProductionTemplatesRepository
    {
        public ProductionTemplatesRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        public async Task AddOrUpdateRangeAsync(List<ProductionTemplateDto> models,string companyId,string userId,CancellationToken token)
        {
            foreach (var model in models)
            {
                if (string.IsNullOrEmpty(model.Id)) 
                {
                    var template = new ProductionTemplate
                    {
                        Id = Guid.NewGuid().ToString(),
                        ProductionItem = model.ProductionItem,
                        UnitType = model.UnitType,
                        Weightage = (decimal)model.Weightage,
                        TargetUnits = model.TargetUnits,
                        TargetEfficiency = model.TargetEfficiency,
                        UnitsProduced = model.UnitsProduced,
                        AdminDocuments = model.AdminDocuments,
                        EfficiencyRate = model.EfficiencyRate,
                        Remarks = model.Remarks,
                        AppraisalCycleID = model.AppraisalCycleID,
                        DesignationID = model.DesignationID,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow
                    };

                    await AddAsync(template);
                }
                else // ✅ Update existing record
                {
                    var existingTemplate = await GetByIdAsync(model.Id, token);
                    if (existingTemplate == null)
                    {
                        throw new InvalidOperationException(
                            $"Production template with ID {model.Id} not found");
                    }

                    // Update fields
                    existingTemplate.ProductionItem = model.ProductionItem;
                    existingTemplate.UnitType = model.UnitType;
                    existingTemplate.Weightage = (decimal)model.Weightage;
                    existingTemplate.TargetUnits = model.TargetUnits;
                    existingTemplate.TargetEfficiency = model.TargetEfficiency;
                    existingTemplate.UnitsProduced = model.UnitsProduced;
                    existingTemplate.AdminDocuments = model.AdminDocuments;
                    existingTemplate.Remarks = model.Remarks;
                    existingTemplate.DesignationID = model.DesignationID;
                    existingTemplate.AppraisalCycleID = model.AppraisalCycleID;
                    existingTemplate.CreatedByUserId = userId;
                    existingTemplate.DateUpdated = DateTime.UtcNow;




                    await EditAsync(existingTemplate);
                }
            }

            // ✅ Persist once at the end
            await SaveAsync();
        }

        public async Task<List<DesignationProductionTemplateViewModel>> GetProductionTemplatesByDesignationAsync(string searchTerm, string companyId, CancellationToken token, int page, int size)
        {
            try
            {
                var query = _dbContext.productionTemplates
                    .AsNoTracking()
                    .Include(x => x.Designation)
                    .Where(x => x.Designation != null)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    searchTerm = searchTerm.ToLower();
                    query = query.Where(x => x.Designation != null && x.Designation.DesigName.ToLower().Contains(searchTerm));
                }

                query = query.Where(x => x.CompanyId == companyId);

                var groupedData = await query
                    .GroupBy(x => x.Designation)
                    .Select(designationGroup => new DesignationProductionTemplateViewModel
                    {
                        DesignationID = designationGroup.Key.Id,
                        DesignationName = designationGroup.Key.DesigName,
                        ProductionTemplates = designationGroup
                            .Select(productionTemplate => new ProductionTemplateViewModel
                            {
                                Id = productionTemplate.Id,
                                DesignationID = productionTemplate.DesignationID,
                                DesignationName = designationGroup.Key.DesigName,
                                ProductionItem = productionTemplate.ProductionItem,
                                UnitType = productionTemplate.UnitType,
                                Weightage = productionTemplate.Weightage,
                                TargetUnits = (int)productionTemplate.TargetUnits,
                                TargetEfficiency = (decimal)productionTemplate.TargetEfficiency,
                                UnitsProduced = (int)productionTemplate.UnitsProduced,
                                Remarks = productionTemplate.Remarks,
                                AppraisalCycleID = productionTemplate.AppraisalCycleID,
                                AdminDocuments = productionTemplate.AdminDocuments
                            }).ToList()
                    }).ToListAsync(token);

                Console.WriteLine($"GroupedData Count: {groupedData.Count}");
                var pagedData = groupedData
                    .OrderBy(x => x.DesignationName)
                    .Skip((page - 1) * size)
                    .Take(size)
                    .ToList();

                return pagedData;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetProductionTemplatesByDesignationAsync: {ex.Message}");
                throw;
            }
        }
        public async Task<int> GetTotalProductionRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.productionTemplates // Corrected DbSet name
                .Include(x => x.Designation)
                .Where(x => x.Designation != null)
                .AsQueryable();

            // Apply search filter (optional)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.Designation != null && x.Designation.DesigName.ToLower().Contains(searchTerm));
            }

            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId);

            // Count distinct designations
            var totalCount = await query
                .GroupBy(x => x.Designation.Id)
                .CountAsync(token);
            Console.WriteLine($"Calculated totalRecordCount: {totalCount}");

            return totalCount;
        }

        public async Task<bool> DeleteByDesignationIdAsync(string designationId, string companyId)
        {
            try
            {
                // Define the filter expression to match DesignationID and CompanyId
                Expression<Func<ProductionTemplate, bool>> filter = ct =>
                    ct.DesignationID == designationId && ct.CompanyId == companyId;

                // Check if any records exist before attempting deletion
                var exists = await AnyAsync(filter);
                if (!exists)
                {
                    return false; // No records found to delete
                }

                // Use RemoveAsync from IBaseRepository to delete matching records
                await RemoveAsync(filter);

                // Save changes to the database
                var saveResult = await SaveAsync();

                // Return true if any rows were affected
                return saveResult > 0;
            }
            catch
            {
                return false; // Return false on error
            }
        }

        public async Task<List<ProductionTemplateViewModel>> GetProductionTemplatesAsync(string designationId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(designationId))
            {
                return new List<ProductionTemplateViewModel>(); // Return empty if invalid
            }

            var query = _dbContext.Set<ProductionTemplate>()
                .Include(x => x.Designation)
                .Include(x => x.AppraisalCycle)
                .AsQueryable();

            // Filter only by DesignationId
            query = query.Where(x => x.DesignationID == designationId);

            var productionTemplates = await query
                .Select(x => new ProductionTemplateViewModel
                {
                    Id = x.Id,
                    DesignationID = x.DesignationID,
                    DesignationName = x.Designation.DesigName,
                    ProductionItem = x.ProductionItem,
                    UnitType = x.UnitType,
                    Weightage = x.Weightage,
                    TargetUnits = (int)x.TargetUnits,
                    TargetEfficiency = (decimal)x.TargetEfficiency,
                    UnitsProduced = (int)x.UnitsProduced,
                    EfficiencyRate = (decimal)x.EfficiencyRate,
                    Remarks = x.Remarks,
                    AdminDocuments = x.AdminDocuments,
                    AppraisalCycleID = x.AppraisalCycleID,
                    AppraisalCycleName = x.AppraisalCycle.CycleName
                })

                .ToListAsync(token);

            return productionTemplates;
        }
    }
}