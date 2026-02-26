using Halda.Core.DTO;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class KPIMasterRepository : BaseRepository<KPIMaster, string>, IKPIMasterRepository
    {
        public KPIMasterRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }


        public async Task<List<KPIMaster>> GetKPIMasterListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {


            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.kPIMasters.AsQueryable();

            // Apply CompanyId and IsDelete filters
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Apply search filter across Name, Description, and Unit
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.Name.ToLower().Contains(searchTerm) ||
                    (x.Description != null && x.Description.ToLower().Contains(searchTerm)) 
                );
            }

            // Paginate and order the results
            var kpiMasters = await query
                .OrderBy(x => x.Name)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return kpiMasters;
        }

        public async Task<int> GetTotalKPIMasterCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.kPIMasters.AsQueryable();

            // Apply CompanyId and IsDelete filters
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Apply search filter across Name, Description, and Unit
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.Name.ToLower().Contains(searchTerm) ||
                    (x.Description != null && x.Description.ToLower().Contains(searchTerm)) 
                    );
            }

            return await query.CountAsync(token);
        }

        public async Task<List<SelectListdto>> GetAllKPIMasterAsync(
    string searchTerm,
    string companyId,
    string selectedValue,
    CancellationToken token)
        {
            var query = _dbContext.kPIMasters.AsQueryable();

            query = query.Where(x => x.CompanyId == companyId);

            if (string.IsNullOrEmpty(searchTerm))
            {
                query = query.Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(k => k.Name.ToLower().Contains(lowerCaseSearchTerm));
            }

            query = query.OrderBy(k => k.Name);

            var result = await query
                .Select(k => new SelectListdto
                {
                    Id = k.Id,
                    Text = k.Name
                })
                .ToListAsync(token);

            return result;
        }


        public async Task<string> GetOrCreateKPIIdAsync(string kpiName, string companyId, CancellationToken token)
        {
            // Validate and normalize the KPI name for case-insensitive comparison
            if (string.IsNullOrWhiteSpace(kpiName))
            {
                throw new ArgumentException("KPI name cannot be null or empty.", nameof(kpiName));
            }
            kpiName = kpiName.Trim().ToLowerInvariant();

            // Check if the KPI already exists for the given company
            var existingKPI = await _dbContext.kPIMasters
                .Where(k => k.Name.ToLower() == kpiName && k.CompanyId == companyId && !k.IsDelete)
                .FirstOrDefaultAsync(token);

            if (existingKPI != null)
            {
                return existingKPI.Id; // Return existing KPI ID
            }

            // If the KPI does not exist, create a new one
            var newKPI = new KPIMaster
            {
                Id = Guid.NewGuid().ToString(),
                Name = kpiName, // Store as normalized or as provided, depending on needs
                CompanyId = companyId,
                IsDelete = false
                // Add other properties if needed
            };

            _dbContext.kPIMasters.Add(newKPI);
            await _dbContext.SaveChangesAsync(token);

            return newKPI.Id; // Return the newly created KPI ID
        }


    }

}
