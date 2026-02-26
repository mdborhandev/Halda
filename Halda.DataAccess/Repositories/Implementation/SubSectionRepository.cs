using Halda.Core.DTO;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SubSectionRepository : BaseRepository<SubSection, string>, ISubSectionRepository
    {
        public SubSectionRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<SubSection>> GetSubSectionListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.SubSections
                .Include(x => x.Department)
                .Include(x => x.Section)
                .AsNoTracking()  // Adding AsNoTracking for read-only scenarios to improve performance
                .AsQueryable();

            // Apply search filter if provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    (x.SubSectionName != null && x.SubSectionName.ToLower().Contains(searchTerm)) ||
                    (x.LocalName != null && x.LocalName.ToLower().Contains(searchTerm))
                );
            }

            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Get total record count
            int totalRecordCount = await query.CountAsync(token);

            // Paginate the results
            var subSections = await query
                 .OrderBy(x => x.SLNo)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return subSections;
        }

        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.SubSections
                .Include(x => x.Department)
                .Include(x => x.Section)
                .AsNoTracking()  // Adding AsNoTracking for read-only scenarios to improve performance
                .AsQueryable();

            // Apply search filter if provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    (x.SubSectionName != null && x.SubSectionName.ToLower().Contains(searchTerm)) ||
                    (x.LocalName != null && x.LocalName.ToLower().Contains(searchTerm))
                );
            }

            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Return the total count
            return await query.CountAsync(token);
        }

        public async Task<List<SelectListdto>> GetAllSubSection(string searchTerm, string companyId, string selectedvalue, CancellationToken token)
        {

            var query = _dbContext.SubSections.AsQueryable();

            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Check if searchTerm is null or empty, if so load the first 10 departments
            if (string.IsNullOrEmpty(searchTerm))
            {
                // Convert the result of GetAll() to IQueryable
                query = query.Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(d => d.SubSectionName.ToLower().Contains(lowerCaseSearchTerm));
            }

            var result = await query.Select(d => new SelectListdto
            {
                Id = d.Id,
                Text = d.SubSectionName
            }).ToListAsync(token);

            return result;
        }

        public async Task<string> GetOrCreateSubSectionIdAsync(
            string subsectionName,
            string companyId,
            string sectionId,
            CancellationToken token = default)
        {
            // -------------------------------------------------
            // 1. Validate inputs
            // -------------------------------------------------
            if (string.IsNullOrWhiteSpace(subsectionName))
                throw new ArgumentException("Subsection name cannot be null or empty.", nameof(subsectionName));

            if (string.IsNullOrWhiteSpace(companyId))
                throw new ArgumentException("Company ID is required.", nameof(companyId));

            if (string.IsNullOrWhiteSpace(sectionId))
                throw new ArgumentException("Section ID is required.", nameof(sectionId));

            // -------------------------------------------------
            // 2. Normalize for lookup, keep original for insert
            // -------------------------------------------------
            var originalName = subsectionName.Trim();               // Keep for DB insert
            var lookupName = originalName.ToLowerInvariant();     // For case-insensitive search

            // -------------------------------------------------
            // 3. Case-insensitive search
            // -------------------------------------------------
            var existing = await _dbContext.SubSections
                .Where(s =>
                    s.SubSectionName.ToLower() == lookupName &&
                    s.CompanyId == companyId &&
                    s.SectionId == sectionId &&
                    !s.IsDelete)  // assuming soft delete
                .FirstOrDefaultAsync(token);

            if (existing != null)
                return existing.Id;

            // -------------------------------------------------
            // 4. Insert with original casing
            // -------------------------------------------------
            var newSubSection = new SubSection
            {
                SubSectionName = originalName,   // e.g., "Assembly Line 1" not "assembly line 1"
                CompanyId = companyId,
                SectionId = sectionId,
                // IsDelete = false, etc.
            };

            _dbContext.SubSections.Add(newSubSection);
            await _dbContext.SaveChangesAsync(token);

            return newSubSection.Id;
        }


        public async Task<List<SelectListdto>> GetAllSubSectionBySection(string searchTerm, string sectionId, string companyId, string selectedvalue, CancellationToken token)
        {
            var query = _dbContext.SubSections.AsQueryable();

            // Filter by companyId
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Filter by sectionId
            if (!string.IsNullOrEmpty(sectionId))
            {
                query = query.Where(x => x.SectionId == sectionId);
            }

            // Search functionality
            if (string.IsNullOrEmpty(searchTerm))
            {
                // Load the first 10 subsections if no search term is provided
                query = query.Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(d => d.SubSectionName.ToLower().Contains(lowerCaseSearchTerm));
            }

            query = query.OrderBy(d => d.SLNo);

            // Select into the DTO
            var result = await query.Select(d => new SelectListdto
            {
                Id = d.Id,
                Text = d.SubSectionName,
                Selected = d.SubSectionName == "N/A"
            }).ToListAsync(token);

            return result;
        }


        public async Task<int?> GetSLNo(string comid, CancellationToken token)
        {
            var maxval = await _dbContext.SubSections.Where(x => x.CompanyId == comid).MaxAsync(x => x.SLNo, token);
            return maxval == null ? 1 : maxval + 1;

        }
    }
}
