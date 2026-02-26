using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class KPITemplateRepository : BaseRepository<KPITemplate, string>, IKPITemplateRepository
    {
        public KPITemplateRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        public async Task<List<KPITemplateViewModel>> GetKPITemplatesAsync(string designationId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(designationId))
            {
                return new List<KPITemplateViewModel>(); // Return empty list if designationId is invalid
            }

            var query = _dbContext.KPITemplates
                .Include(x => x.Designation) // Include related designation data
                .Include(x => x.KPI) // Include KPI to access x.KPI.Name without null
                .Include(x => x.KRA) // Include KRA for KRAName
                .Include(x => x.AppraisalCycle) // Include AppraisalCycle for CycleName
                .AsQueryable();

            // Filter by DesignationId
            query = query.Where(x => x.DesignationId == designationId);

            // Fetch and map data to KPIViewModel
            var kpiTemplates = await query
                .Select(x => new KPITemplateViewModel
                {
                    Id = x.Id, // FIXED: Use template ID (x.Id) for uniqueness/edit/delete, not x.KPIId
                    KPIId = x.KPI.Id,
                    Name = x.KPI.Name, // Now safe with Include
                    KRAId = x.KRAId,
                    KRAName = x.KRA != null ? x.KRA.Name : null,
                    Unit = x.Unit,
                    Weightage = x.Weightage,
                    DefaultTarget = x.DefaultTarget,
                    DesignationId = x.DesignationId,
                    DesignationName = x.Designation.DesigName,
                    AppraisalCycleId = x.AppraisalCycleId,
                    AdminDocuments =x.AdminDocument,
                    AdminComments =x.AdminComments,
                    AppraisalCycleName = x.AppraisalCycle != null ? x.AppraisalCycle.CycleName : null
                })
                .ToListAsync(token);

            return kpiTemplates;
        }
        public async Task<List<DesignationKPITemplateViewModel>> GetKPITemplatesByDesignationAsync(string searchTerm, string companyId, CancellationToken token, int page, int size)
        {

            var query = _dbContext.KPITemplates
                .Include(x => x.Designation)
                .Include(x => x.KPI)
                .Include(x => x.KRA)
                .Include(x => x.AppraisalCycle)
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

            // Group data by Designation and KPITemplate
            var groupedData = query
                .GroupBy(x => x.Designation)
                .Select(designationGroup => new DesignationKPITemplateViewModel
                {
                    DesignationId = designationGroup.Key.Id,
                    DesignationName = designationGroup.Key.DesigName,
                    KPITemplates = designationGroup
                        .Select(kpiTemplate => new KPITemplateViewModel
                        {
                            //Id = kpiTemplate.Id,
                            KPIId = kpiTemplate.KPIId,
                            KPI = kpiTemplate.KPI,
                            KRAId = kpiTemplate.KRAId,
                            KRA = kpiTemplate.KRA,
                            Unit = kpiTemplate.Unit,
                            Designation = kpiTemplate.Designation,
                            Weightage = kpiTemplate.Weightage,
                            DefaultTarget = kpiTemplate.DefaultTarget,
                            AdminDocuments = kpiTemplate.AdminDocument,
                            //AppraisalCycleId = kpiTemplate.AppraisalCycleId,
                            AppraisalCycle = kpiTemplate.AppraisalCycle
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

        public async Task<int> GetTotalKPIRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.KPITemplates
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

        public async Task<IEnumerable<KPITemplate>> GetKPITemplatesByDesignationIdAsync(string designationId, CancellationToken token)
        {
            return await _dbContext.KPITemplates
                .Where(e => e.DesignationId == designationId)
                .ToListAsync(token);
        }

    }

}


