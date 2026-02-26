using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

using Microsoft.EntityFrameworkCore;

using System.Linq.Expressions;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class DisciplineTemplatesRepository : BaseRepository<DisciplineTemplate, string>, IDisciplineTemplatesRepository
    {
        public DisciplineTemplatesRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        public async Task AddOrUpdateRangeAsync(List<DisciplineTemplateDto> models, string companyId, string userId, CancellationToken token)
        {
            if (models == null || !models.Any())
            {
                throw new InvalidOperationException("No discipline templates provided for add or update.");
            }

            foreach (var model in models)
            {
                // Map DTO to Entity
                var entity = new DisciplineTemplate
                {
                    Id = string.IsNullOrEmpty(model.Id) ? Guid.NewGuid().ToString() : model.Id,
                    DesignationID = model.DesignationID,
                    DisciplineName = model.DisciplineName,
                    Weightage = model.Weightage,
                    AppraisalCycleID = model.AppraisalCycleID,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow
                };

                // Check if the entity already exists
                var existingEntity = await _dbContext.disciplineTemplates
                    .FirstOrDefaultAsync(e => e.Id == entity.Id && e.CompanyId == companyId, token);

                if (existingEntity != null)
                {
                    // Update existing entity
                    existingEntity.DesignationID = entity.DesignationID;
                    existingEntity.DisciplineName = entity.DisciplineName;
                    existingEntity.Weightage = entity.Weightage;
                    existingEntity.AppraisalCycleID = entity.AppraisalCycleID;
                    existingEntity.CreatedByUserId = userId;
                    existingEntity.DateUpdated = DateTime.UtcNow;

                    _dbContext.disciplineTemplates.Update(existingEntity);
                }
                else
                {
                    // Add new entity
                    await _dbContext.disciplineTemplates.AddAsync(entity, token);
                }
            }

            // Save changes to the database
            await _dbContext.SaveChangesAsync(token);
        }

        public async Task<List<DisciplineTemplateViewModel>> GetDisciplineTemplatesAsync(string designationId,CancellationToken token)
        {
            if (string.IsNullOrEmpty(designationId))
            {
                return new List<DisciplineTemplateViewModel>();
            }

            var query = _dbContext.Set<DisciplineTemplate>()
                .Include(x => x.Designation)
                .Include(x => x.AppraisalCycle)
                .Where(x => x.DesignationID == designationId);

            var disciplineTemplates = await (
                from template in query
                    // LEFT JOIN with VariableData for AdminExpectation
                join varData in _dbContext.VariableData
                    on new { Id = template.AdminExpectation, Type = "Discipline Expectation" } // ← Type চেক করুন
                    equals new { Id = varData.Id, Type = varData.Type } into varGj
                from varData in varGj.DefaultIfEmpty()

                select new DisciplineTemplateViewModel
                {
                    Id = template.Id,
                    DesignationID = template.DesignationID,
                    DesignationName = template.Designation.DesigName,
                    DisciplineName = template.DisciplineName,
                    Weightage = (decimal)template.Weightage,
                    AppraisalCycleID = template.AppraisalCycleID,
                    AppraisalCycleName = template.AppraisalCycle.CycleName,
                    AdminDocument = template.AdminDocument ?? "",
                    AdminExpectation = template.AdminExpectation,                    // ID
                    AdminExpectationText = varData != null ? varData.Value : "N/A"   // TEXT
                })
                .AsNoTracking()
                .ToListAsync(token);

            return disciplineTemplates;
        }
        public async Task<List<DesignationDisiciplineTemplateViewModel>>GetDisciplineTemplatesByDesignationAsync(string searchquery, string companyId, CancellationToken token, int page, int size)
        {
            try
            {
                // Base query for DisciplineTemplates with necessary includes
                var query = _dbContext.disciplineTemplates
                    .AsNoTracking()
                    .Include(x => x.Designation)
                    .Where(x => x.Designation != null)
                    .AsQueryable();

                // Apply search filter on DesignationName if provided
                if (!string.IsNullOrEmpty(searchquery))
                {
                    searchquery = searchquery.ToLower();
                    query = query.Where(x => x.Designation != null && x.Designation.DesigName.ToLower().Contains(searchquery));
                }

                // Group by Designation and project into DesignationDisciplineTemplateViewModel
                var groupedData = await query
                    .GroupBy(x => x.Designation)
                    .Select(designationGroup => new DesignationDisiciplineTemplateViewModel
                    {
                        DesignationID = designationGroup.Key.Id,
                        DesignationName = designationGroup.Key.DesigName ?? "Unknown",
                        DisciplineTemplates = designationGroup
                            .Select(disciplineTemplate => new DisciplineTemplateViewModel
                            {
                                Id = disciplineTemplate.Id,
                                DesignationID = disciplineTemplate.DesignationID,
                                DesignationName = designationGroup.Key.DesigName ?? "Unknown",
                                DisciplineName = disciplineTemplate.DisciplineName,
                                Weightage = (decimal)disciplineTemplate.Weightage, // Nullable decimal, no cast needed
                                AppraisalCycleID = disciplineTemplate.AppraisalCycleID,
                                AdminDocument = disciplineTemplate.AdminDocument,

                            }).ToList()
                    })
                    .ToListAsync(token);

                // Log the count of grouped data
                Console.WriteLine($"GroupedData Count: {groupedData.Count}");

                // Apply pagination
                var pagedData = groupedData
                    .OrderBy(x => x.DesignationName)
                    .Skip((page - 1) * size)
                    .Take(size)
                    .ToList();

                return (pagedData);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetDisciplineTemplatesByDesignationAsync: {ex.Message}");
                throw;
            }
        }
        public async Task<int> GetTotalDisciplineRecordCountAsync(string searchquery, string companyId, CancellationToken token)
        {
            try
            {
                var query = _dbContext.disciplineTemplates
                    .Include(x => x.Designation)
                    .Where(x => x.Designation != null && x.CompanyId == companyId)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(searchquery))
                {
                    searchquery = searchquery.ToLower();
                    query = query.Where(x => x.Designation != null && x.Designation.DesigName.ToLower().Contains(searchquery));
                }

                var totalCount = await query
                    .GroupBy(x => x.Designation.Id)
                    .CountAsync(token);

                Console.WriteLine($"Calculated totalDisciplineRecordCount: {totalCount}");
                return totalCount;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetTotalDisciplineRecordCountAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteByDesignationIdAsync(string designationId, string companyId)
        {
            try
            {
                // Define the filter expression to match DesignationID and CompanyId
                Expression<Func<DisciplineTemplate, bool>> filter = dt =>
                    dt.DesignationID == designationId && dt.CompanyId == companyId;

                // Check if any records exist before attempting deletion
                var exists = await AnyAsync(filter);
                if (!exists)
                {
                    return false; // No records found to delete
                }

                // Use RemoveAsync from BaseRepository to delete matching records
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
    }
}

