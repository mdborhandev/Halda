using Halda.Core.DTO;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class KRAMasterRepository : BaseRepository<KRAMaster, string>, IKRAMasterRepository
    {


        public KRAMasterRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<KRAMaster>> GetKRAMasterListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {


            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.kRAMasters.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.Name.ToLower().Contains(searchTerm)
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Paginate the results
            var kRAMasters = await query
                .OrderBy(x => x.Name) // Adjust the ordering as needed
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return kRAMasters;
        }

        public async Task<int> GetTotalKRAMasterCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.kRAMasters.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.Name.ToLower().Contains(searchTerm)
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            return await query.CountAsync(token);
        }



        public async Task<List<SelectListdto>> GetAllKRAMasterAsync(
    string searchTerm,
    string companyId,
    string selectedValue,
    CancellationToken token)
        {
            var query = _dbContext.kRAMasters.AsQueryable();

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


        public async Task<string> GetOrCreateKRAIdAsync(string kraName, string companyId, CancellationToken token)
        {
            // Validate and normalize the KRA name for case-insensitive comparison
            if (string.IsNullOrWhiteSpace(kraName))
            {
                throw new ArgumentException("KRA name cannot be null or empty.", nameof(kraName));
            }
            kraName = kraName.Trim().ToLowerInvariant();

            // Check if the KRA already exists for the given company
            var existingKRA = await _dbContext.kRAMasters
                .Where(k => k.Name.ToLower() == kraName && k.CompanyId == companyId && !k.IsDelete)
                .FirstOrDefaultAsync(token);

            if (existingKRA != null)
            {
                return existingKRA.Id; // Return existing KRA ID
            }

            // If the KRA does not exist, create a new one
            var newKRA = new KRAMaster
            {
                Id = Guid.NewGuid().ToString(),
                Name = kraName, // Store as normalized or as provided, depending on needs
                CompanyId = companyId,
                IsDelete = false
                // Add other properties if needed
            };

            _dbContext.kRAMasters.Add(newKRA);
            await _dbContext.SaveChangesAsync(token);

            return newKRA.Id; // Return the newly created KRA ID
        }
    }
}
