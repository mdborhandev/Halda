using Halda.Core.DTO;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class LineRepository : BaseRepository<Line, string>, ILineRepository

    {
        public LineRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<List<Line>> GetLineListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Lines.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.LineName.ToLower().Contains(searchTerm) ||
                    x.LineCode.ToLower().Contains(searchTerm) ||
                    x.LocalName.ToLower().Contains(searchTerm)
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Paginate the results
            var lines = await query
                 .OrderBy(x => x.Order)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return lines;
        }

        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Lines.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.LineName.ToLower().Contains(searchTerm) ||
                    x.LineCode.ToLower().Contains(searchTerm) ||
                    x.LocalName.ToLower().Contains(searchTerm)
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            return await query.CountAsync(token);
        }


        public async Task<List<SelectListdto>> GetAllLine(string searchTerm, string companyId, string selectedvalue, CancellationToken token)
        {
            var query = _dbContext.Lines
                .Where(x => x.CompanyId == companyId)
                .AsQueryable();

            if (string.IsNullOrEmpty(searchTerm))
            {
                query = query
                    .OrderBy(x => x.Order)
                    .Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query
                    .Where(d => d.LineName.ToLower().Contains(lowerCaseSearchTerm) ||
                                d.LineCode.ToLower().Contains(lowerCaseSearchTerm))
                    .OrderBy(x => x.Order);
            }

            var result = await query.Select(d => new SelectListdto
            {
                Id = d.Id,
                Text = d.LineName,
                Selected = d.LineName == "N/A"
            }).ToListAsync(token);

            return result;
        }

        public async Task<int?> GetSLNo(string comid, CancellationToken token)
        {
            var maxval = await _dbContext.Lines.Where(x => x.CompanyId == comid).MaxAsync(x => x.Order, token);
            return maxval == null ? 1 : maxval + 1;

        }

        public async Task<string> GetOrCreateLineIdAsync(
            string lineName,
            string companyId,
            CancellationToken token = default)
        {
            // -------------------------------------------------
            // 1. Validate inputs
            // -------------------------------------------------
            if (string.IsNullOrWhiteSpace(lineName))
                throw new ArgumentException("Line name cannot be null or empty.", nameof(lineName));

            if (string.IsNullOrWhiteSpace(companyId))
                throw new ArgumentException("Company ID is required.", nameof(companyId));

            // -------------------------------------------------
            // 2. Normalize for lookup, keep original for insert
            // -------------------------------------------------
            var originalName = lineName.Trim();                 // Keep for DB insert
            var lookupName = originalName.ToLowerInvariant(); // For case-insensitive search

            // -------------------------------------------------
            // 3. Case-insensitive search
            // -------------------------------------------------
            var existing = await _dbContext.Lines
                .Where(l =>
                    l.LineName.ToLower() == lookupName &&
                    l.CompanyId == companyId &&
                    !l.IsDelete)  // assuming soft delete
                .FirstOrDefaultAsync(token);

            if (existing != null)
                return existing.Id;

            // -------------------------------------------------
            // 4. Insert with original casing
            // -------------------------------------------------
            var newLine = new Line
            {
                LineName = originalName,   // e.g., "Line 101" not "line 101"
                CompanyId = companyId,
                // IsDelete = false, etc.
            };

            _dbContext.Lines.Add(newLine);
            await _dbContext.SaveChangesAsync(token);

            return newLine.Id;
        }
    }
}
