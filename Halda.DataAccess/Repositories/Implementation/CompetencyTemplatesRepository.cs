using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class CompetencyTemplatesRepository : BaseRepository<CompetencyTemplate, string>, ICompetencyTemplatesRepository
    {
        public CompetencyTemplatesRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        public async Task AddOrUpdateRangeAsync(List<CompetencyTemplateDto> models,string companyId,string userId,CancellationToken token)
        {
            foreach (var model in models)
            {
                if (string.IsNullOrEmpty(model.Id)) // ✅ New record
                {
                    var template = new CompetencyTemplate
                    {
                        Id = Guid.NewGuid().ToString(),
                        CompetencyName = model.CompetencyName,
                        Description = model.Description,
                        Weightage = (decimal)model.Weightage,
                        ExpectedLevel = model.ExpectedLevel,
                        AppraisalCycleID = model.AppraisalCycleId,
                        AdminDocument = model.AdminDocuments,
                        AdminRemarks = model.AdminRemarks,
                        DesignationID = model.DesignationId,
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
                            $"Competency template with ID {model.Id} not found");
                    }

                    // Update fields
                    existingTemplate.CompetencyName = model.CompetencyName;
                    existingTemplate.Description = model.Description;
                    existingTemplate.Weightage = (decimal)model.Weightage;
                    existingTemplate.ExpectedLevel = model.ExpectedLevel;
                    existingTemplate.AppraisalCycleID = model.AppraisalCycleId;
                    existingTemplate.AdminDocument = model.AdminDocuments;
                    existingTemplate.AdminRemarks = model.AdminRemarks;
                    existingTemplate.DesignationID = model.DesignationId;
                    existingTemplate.CreatedByUserId = userId;
                    existingTemplate.DateUpdated = DateTime.UtcNow;

                    await EditAsync(existingTemplate);
                }
            }

            // ✅ Persist once at the end
            await SaveAsync();
        }


        public async Task<List<DesignationCompetencyTemplateViewModel>> GetCompetencyTemplatesByDesignationAsync(
            string searchTerm,
            string companyId,
            CancellationToken token,
            int page,
            int size)
        {
            var query = _dbContext.competenciesTemplates
                .Include(x => x.Designation)
                .Where(x => x.Designation != null && x.CompanyId == companyId)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim().ToLower();
                query = query.Where(x =>
                    x.Designation.DesigName != null &&
                    x.Designation.DesigName.ToLower().Contains(searchTerm));
            }

            // LEFT JOIN for ExpectedLevelText
            var dataWithText = from template in query
                               join expVar in _dbContext.VariableData
                                   on new { Id = template.ExpectedLevel ?? "", Type = "Competency Expectation" }
                                   equals new { Id = expVar.Id, Type = expVar.Type } into expGj
                               from expVar in expGj.DefaultIfEmpty()
                               select new { template, ExpectedLevelText = expVar != null ? expVar.Value : null };

            // Group by Designation
            var groupedData = dataWithText
                .GroupBy(x => x.template.Designation)
                .Select(g => new DesignationCompetencyTemplateViewModel
                {
                    DesignationId = g.Key.Id,
                    DesignationName = g.Key.DesigName,
                    CompetencyTemplate = g.Select(x => new CompetencyTemplateViewModel
                    {
                        Id = x.template.Id,
                        DesignationId = x.template.DesignationID,
                        DesignationName = x.template.Designation.DesigName,
                        CompetencyName = x.template.CompetencyName,
                        Description = x.template.Description ?? "",
                        Weightage = x.template.Weightage,
                        ExpectedLevel = x.template.ExpectedLevel,           // ID
                        ExpectedLevelText = x.ExpectedLevelText,                // TEXT
                        AppraisalCycleId = x.template.AppraisalCycleID ?? "",
                        AdminDocuments = x.template.AdminDocument ?? "",
                        AdminRemarks = x.template.AdminRemarks ?? ""
                    }).ToList()
                });

            // Pagination
            var result = await groupedData
                .OrderBy(x => x.DesignationName)
                .Skip((page - 1) * size)
                .Take(size)
                .AsNoTracking()
                .ToListAsync(token);

            return result;
        }
        public async Task<int> GetTotalCompetencyRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.competenciesTemplates // Corrected DbSet name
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
                Expression<Func<CompetencyTemplate, bool>> filter = ct =>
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

        public async Task<List<CompetencyTemplateViewModel>> GetCompetencyTemplatesAsync( string designationId,CancellationToken token)
        {
            if (string.IsNullOrEmpty(designationId))
            {
                return new List<CompetencyTemplateViewModel>();
            }

            var query = _dbContext.Set<CompetencyTemplate>()
                .Include(x => x.Designation)
                .Include(x => x.AppraisalCycle)
                .Where(x => x.DesignationID == designationId);

            var competencyTemplates = await (
                from template in query
                    // LEFT JOIN with VariableData for ExpectedLevel
                join varData in _dbContext.VariableData
                    on new { Id = template.ExpectedLevel, Type = "Competency Expectation" } // ← Type চেক করুন
                    equals new { Id = varData.Id, Type = varData.Type } into varGj
                from varData in varGj.DefaultIfEmpty()

                select new CompetencyTemplateViewModel
                {
                    Id = template.Id,
                    DesignationId = template.DesignationID,
                    DesignationName = template.Designation.DesigName,
                    CompetencyName = template.CompetencyName,
                    Description = template.Description ?? "",
                    Weightage = template.Weightage,
                    ExpectedLevel = template.ExpectedLevel ?? "",                    // ID
                    ExpectedLevelText = varData != null ? varData.Value : "N/A",     // TEXT
                    AppraisalCycleId = template.AppraisalCycleID,
                    AppraisalCycleName = template.AppraisalCycle.CycleName,
                    AdminDocuments = template.AdminDocument ?? "",
                    AdminRemarks = template.AdminRemarks ?? ""
                })
                .AsNoTracking()
                .ToListAsync(token);

            return competencyTemplates;
        }
    }
}
