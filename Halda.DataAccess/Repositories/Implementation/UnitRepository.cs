using Halda.Core.DTO;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class UnitRepository : BaseRepository<Unit, string>, IUnitRepository
    {
        public UnitRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<Unit>> GetUnitListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Units.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.LocalName.ToLower().Contains(searchTerm) ||
                    x.ShortName.ToLower().Contains(searchTerm) ||
                    x.UnitName.ToLower().Contains(searchTerm)
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Paginate the results
            var units = await query
                 .OrderBy(x => x.SL)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return units;
        }

        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Units.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.LocalName.ToLower().Contains(searchTerm) ||
                    x.ShortName.ToLower().Contains(searchTerm) ||
                    x.UnitName.ToLower().Contains(searchTerm)
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            return await query.CountAsync(token);
        }


        public async Task<List<SelectListdto>> GetAllUnit(string searchTerm, string companyId, string selectedvalue, CancellationToken token)
        {
            var query = _dbContext.Units
                .Where(x => x.CompanyId == companyId)
                .AsQueryable();

            if (string.IsNullOrEmpty(searchTerm))
            {
                query = query
                    .OrderBy(x => x.SL)
                    .Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query
                    .Where(d => d.UnitName.ToLower().Contains(lowerCaseSearchTerm) ||
                                d.LocalName.ToLower().Contains(lowerCaseSearchTerm))
                    .OrderBy(x => x.SL);
            }

            var result = await query.Select(d => new SelectListdto
            {
                Id = d.Id,
                Text = d.UnitName,
                Selected = d.UnitName == "N/A"
            }).ToListAsync(token);

            return result;
        }



        public async Task<string> GetOrCreateUnitIdAsync(
            string unitName,
            string companyId,
            CancellationToken token = default)
        {
            // -------------------------------------------------
            // 1. Validate inputs
            // -------------------------------------------------
            if (string.IsNullOrWhiteSpace(unitName))
                throw new ArgumentException("Unit name cannot be null or empty.", nameof(unitName));

            if (string.IsNullOrWhiteSpace(companyId))
                throw new ArgumentException("Company ID is required.", nameof(companyId));

            // -------------------------------------------------
            // 2. Normalize for lookup, keep original for insert
            // -------------------------------------------------
            var originalName = unitName.Trim();                 // Keep for DB insert
            var lookupName = originalName.ToLowerInvariant(); // For case-insensitive search

            // -------------------------------------------------
            // 3. Case-insensitive search
            // -------------------------------------------------
            var existing = await _dbContext.Units
                .Where(u =>
                    u.UnitName.ToLower() == lookupName &&
                    u.CompanyId == companyId &&
                    !u.IsDelete)  // assuming soft delete
                .FirstOrDefaultAsync(token);

            if (existing != null)
                return existing.Id;

            // -------------------------------------------------
            // 4. Insert with original casing
            // -------------------------------------------------
            var newUnit = new Unit
            {
                UnitName = originalName,   // e.g., "Unit A" not "unit a"
                CompanyId = companyId,
                // IsDelete = false, etc.
            };

            _dbContext.Units.Add(newUnit);
            await _dbContext.SaveChangesAsync(token);

            return newUnit.Id;
        }

        public async Task<Dictionary<string, string>> GetUnitLookupAsync(string companyId)
        {
            return await _dbContext.Units
                .Where(d => d.CompanyId == companyId)
                .ToDictionaryAsync(
                    d => d.Id,
                    d => d.UnitName
                );
        }

        public async Task<int?> GetSLNo(string comid, CancellationToken token)
        {
            var maxval = await _dbContext.Units.Where(x => x.CompanyId == comid).MaxAsync(x => x.SL, token);
            return maxval == null ? 1 : maxval + 1;

        }
    }
}
