using Halda.Core.DTO;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SectionRepository : BaseRepository<Section, string>, ISectionRepository

    {
        public SectionRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<Section>> GetSectionListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Sections.Include(x => x.Department).AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();

                query = query.Where(x =>
                    (x.SecName != null && x.SecName.ToLower().Contains(searchTerm)) ||
                    (x.SecCode != null && x.SecCode.ToLower().Contains(searchTerm))
                );
            }

            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Get total record count
            int totalRecordCount = await query.CountAsync(token);

            // Paginate the results
            var sections = await query
                 .OrderBy(x => x.Order)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return sections;
        }
        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Sections.Include(x => x.Department).AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();

                query = query.Where(x =>
                    (x.SecName != null && x.SecName.ToLower().Contains(searchTerm)) ||
                    (x.SecCode != null && x.SecCode.ToLower().Contains(searchTerm))
                );
            }

            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Return the total count
            return await query.CountAsync(token);
        }


        public async Task<List<SelectListdto>> GetAllSection(string searchTerm, string companyId, string selectedvalue, CancellationToken token)
        {

            var query = _dbContext.Sections.AsQueryable();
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
                query = query.Where(d => d.SecName.ToLower().Contains(lowerCaseSearchTerm) ||
                                 d.SecCode.ToLower().Contains(lowerCaseSearchTerm));
            }

            query = query.OrderBy(d => d.Order);

            var result = await query.Select(d => new SelectListdto
            {
                Id = d.Id,
                Text = d.SecName,
                Selected = d.SecName == "N/A"
            }).ToListAsync(token);

            return result;
        }


        public async Task<string> GetOrCreateSectionIdAsync(
            string sectionName,
            string companyId,
            CancellationToken token = default)
        {
            // -------------------------------------------------
            // 1. Validate input
            // -------------------------------------------------
            if (string.IsNullOrWhiteSpace(sectionName))
                throw new ArgumentException("Section name cannot be null or empty.", nameof(sectionName));

            if (string.IsNullOrWhiteSpace(companyId))
                throw new ArgumentException("Company ID is required.", nameof(companyId));

            // -------------------------------------------------
            // 2. Normalize for lookup, keep original for insert
            // -------------------------------------------------
            var originalName = sectionName.Trim();               // Keep for DB insert
            var lookupName = originalName.ToLowerInvariant();  // For case-insensitive search

            // -------------------------------------------------
            // 3. Case-insensitive search
            // -------------------------------------------------
            var existing = await _dbContext.Sections
                .Where(s =>
                    s.SecName.ToLower() == lookupName &&
                    s.CompanyId == companyId &&
                    !s.IsDelete)  // assuming soft delete
                .FirstOrDefaultAsync(token);

            if (existing != null)
                return existing.Id;

            // -------------------------------------------------
            // 4. Insert with **original** casing
            // -------------------------------------------------
            var newSection = new Section
            {
                SecName = originalName,   // e.g., "Production A" not "production a"
                CompanyId = companyId,
                // IsDelete = false, etc.
            };

            _dbContext.Sections.Add(newSection);
            await _dbContext.SaveChangesAsync(token);

            return newSection.Id;
        }

        public async Task<Dictionary<string, string>> GetSectionLookupAsync(string companyId)
        {
            return await _dbContext.Sections
                .Where(d => d.CompanyId == companyId)
                .ToDictionaryAsync(
                    d => d.Id,
                    d => d.SecName
                );
        }
        public async Task<int?> GetSLNo(string comid, CancellationToken token)
        {
            var maxval = await _dbContext.Sections.Where(x => x.CompanyId == comid).MaxAsync(x => x.Order, token);
            return maxval == null ? 1 : maxval + 1;

        }
    }
}
