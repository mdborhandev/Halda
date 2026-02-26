using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

using Microsoft.EntityFrameworkCore;
using Halda.Core.DTO.Performance;

namespace Halda.DataAccess.Repositories.Implementation
{

    public class KRATemplateRepository : BaseRepository<KRATemplate, string>, IKRATemplateRepository
    {


        public KRATemplateRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<KRATemplate>> GetKRATemplateAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            return await _dbContext.kRATemplates
                .Where(x => x.CompanyId == companyId)
                .Include(x => x.KRA) // Ensure KRAMaster is included
                .OrderByDescending(x => x.Id)
                .Select(template => new KRATemplate
                {
                    Id = template.Id,
                    KRAId = template.KRAId,
                    KRA = template.KRA, // Directly map KRAMaster
                    Weightage = template.Weightage,
                    DesignationId = template.DesignationId,
                    Designation = template.Designation,
                    CompanyId = template.CompanyId,
                    CreatedByUserId = template.CreatedByUserId
                })
                .ToListAsync(token);
        }



        public async Task<int> GetTotalKRARecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.kRATemplates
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


        public async Task<List<KRATemplateViewModel>> GetKraTemplatesAsync(string designationId,string? companyId,CancellationToken token)
        {
            var query = _dbContext.kRATemplates
                .Include(x => x.KRA)
                .Include(x => x.Designation)
                .Where(x => x.DesignationId == designationId && !x.IsDelete);

            if (!string.IsNullOrEmpty(companyId))
            {
                query = query.Where(x => x.CompanyId == companyId);
            }

            var kraTemplates = await (
                from template in query
                    // LEFT JOIN with VariableData for AdminExpectation
                join adminVar in _dbContext.VariableData
                    on new { Id = template.AdminExpectation, Type = "KRA Expectation" }
                    equals new { Id = adminVar.Id, Type = adminVar.Type } into adminGj
                from adminVar in adminGj.DefaultIfEmpty()

                select new KRATemplateViewModel
                {
                    Id = template.Id,
                    KRAId = template.KRAId,
                    Name = template.KRA.Name,
                    Weightage = template.Weightage,
                    DesignationId = template.DesignationId,
                    DesignationName = template.Designation.DesigName,
                    AdminDocuments = template.AdminDocument,
                    AdminExpectation = template.AdminExpectation,
                    FilePath = template.FilePath,
                    // NEW: Get text from VariableData
                    AdminExpectationText = adminVar != null ? adminVar.Value : null
                })
                .AsNoTracking()
                .ToListAsync(token);

            return kraTemplates;
        }
        public async Task<IEnumerable<KRATemplate>> GetKRATemplatesByDesignationIdAsync(string designationId, CancellationToken token)
        {
            return await _dbContext.kRATemplates
                .Where(e => e.DesignationId == designationId)
                .ToListAsync(token);
        }

        public async Task<List<KRAListDTO>> GetKRAsByDesignationAsync(string designationId, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(designationId))
                throw new ArgumentException("Designation ID cannot be null or empty.", nameof(designationId));

            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.kRATemplates
                .Include(x => x.KRA) // ✅ eager load KRAMaster
                .Where(x => x.DesignationId == designationId
                            && x.CompanyId == companyId
                            && !x.IsDelete);
            var kraList = await query
                .Select(x => new KRAListDTO
                {
                    Id = x.KRAId,
                    Name = x.KRA != null ? x.KRA.Name : "N/A"
                })
                .ToListAsync(token);

            return kraList;
        }
        public async Task<List<DesignationKRATemplateViewModel>> GetKRATemplatesByDesignationAsync(string searchTerm, string companyId, CancellationToken token, int page, int size)
        {
            var query = _dbContext.kRATemplates
                .Include(x => x.Designation)
                .Include(x => x.KRA)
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

            // Group data by Designation and ResourceTemplate
            var groupedData = query
                .GroupBy(x => x.Designation)
                .Select(designationGroup => new DesignationKRATemplateViewModel
                {
                    DesignationId = designationGroup.Key.Id,
                    DesignationName = designationGroup.Key.DesigName,
                    KRATemplate = designationGroup
                        .Select(KRATemplate => new KRATemplateViewModel
                        {
                            DesignationId = KRATemplate.DesignationId,
                            KRAId = KRATemplate.KRAId,
                            Name = KRATemplate.KRA.Name,
                            Weightage = KRATemplate.Weightage
                        }).ToList()
                });

            // Apply pagination
            var pagedData = await groupedData
                .OrderBy(x => x.DesignationName)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return pagedData;
        }
    }
}