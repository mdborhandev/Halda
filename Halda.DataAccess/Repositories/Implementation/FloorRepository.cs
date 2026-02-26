using Halda.Core.DTO;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class FloorRepository : BaseRepository<Floor, string>, IFloorRepository

    {
        public FloorRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<Floor>> GetFloorListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Floors.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();

                query = query.Where(x =>
                    (x.FloorCode != null && x.FloorCode.ToLower().Contains(searchTerm)) ||
                    (x.LocalName != null && x.LocalName.ToLower().Contains(searchTerm)) ||
                    (x.FloorName != null && x.FloorName.ToLower().Contains(searchTerm))
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Get total record count
            var totalRecordCount = await query.CountAsync(token);

            // Paginate the results
            var floors = await query
                 .OrderBy(x => x.Order)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return floors;
        }

        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Floors.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();

                query = query.Where(x =>
                    (x.FloorCode != null && x.FloorCode.ToLower().Contains(searchTerm)) ||
                    (x.FloorName != null && x.FloorName.ToLower().Contains(searchTerm))
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Return the total count
            return await query.CountAsync(token);
        }



        public async Task<List<SelectListdto>> GetAllFloor(string searchTerm, string companyId, CancellationToken token)
        {

            var query = _dbContext.Floors.AsQueryable();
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
                query = query.Where(d => d.FloorName.ToLower().Contains(lowerCaseSearchTerm) ||
                                 d.FloorCode.ToLower().Contains(lowerCaseSearchTerm));
            }

            query = query.OrderBy(d => d.Order);

            var result = await query.Select(d => new SelectListdto
            {
                Id = d.Id,
                Text = d.FloorName,
                Selected = d.FloorName == "N/A"
            }).ToListAsync(token);

            return result;
        }

        public async Task<string> GetOrCreateFloorIdAsync(
            string floorName,
            string companyId,
            CancellationToken token = default)
        {
            // -------------------------------------------------
            // 1. Validate inputs
            // -------------------------------------------------
            if (string.IsNullOrWhiteSpace(floorName))
                throw new ArgumentException("Floor name cannot be null or empty.", nameof(floorName));

            if (string.IsNullOrWhiteSpace(companyId))
                throw new ArgumentException("Company ID is required.", nameof(companyId));

            // -------------------------------------------------
            // 2. Normalize for lookup, keep original for insert
            // -------------------------------------------------
            var originalName = floorName.Trim();                 // Keep for DB insert
            var lookupName = originalName.ToLowerInvariant();  // For case-insensitive search

            // -------------------------------------------------
            // 3. Case-insensitive search
            // -------------------------------------------------
            var existing = await _dbContext.Floors
                .Where(f =>
                    f.FloorName.ToLower() == lookupName &&
                    f.CompanyId == companyId &&
                    !f.IsDelete)  // assuming soft delete
                .FirstOrDefaultAsync(token);

            if (existing != null)
                return existing.Id;

            // -------------------------------------------------
            // 4. Insert with original casing
            // -------------------------------------------------
            var newFloor = new Floor
            {
                FloorName = originalName,   // e.g., "Ground Floor" not "ground floor"
                CompanyId = companyId,
                // IsDelete = false, etc.
            };

            _dbContext.Floors.Add(newFloor);
            await _dbContext.SaveChangesAsync(token);

            return newFloor.Id;
        }

        public async Task<Dictionary<string, string>> GetFloorLookupAsync(string companyId)
        {
            return await _dbContext.Floors
                .Where(d => d.CompanyId == companyId)
                .ToDictionaryAsync(
                    d => d.Id,
                    d => d.FloorName
                );
        }

        public async Task<int?> GetSLNo(string comid, CancellationToken token)
        {
            var maxval = await _dbContext.Floors.Where(x => x.CompanyId == comid).MaxAsync(x => x.Order, token);
            return maxval == null ? 1 : maxval + 1;

        }
    }
}
