using Halda.Core.DTO;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class DistrictRepository : BaseRepository<District, string>, IDistrictRepository
    {
        public DistrictRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        public async Task<List<District>> GetDistrictListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Districts
                .AsNoTracking()  // Adding AsNoTracking for read-only performance improvement
                .AsQueryable();

            // Apply search filter if provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    (x.Name != null && x.Name.ToLower().Contains(searchTerm)) ||
                    (x.LocalName != null && x.LocalName.ToLower().Contains(searchTerm)) ||
                    (x.ShortName != null && x.ShortName.ToLower().Contains(searchTerm))
                );
            }

            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Get total record count
            int totalRecordCount = await query.CountAsync(token);

            // Paginate the results
            var districts = await query
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return districts;
        }

        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Districts
                .AsNoTracking()  // Adding AsNoTracking for read-only performance improvement
                .AsQueryable();

            // Apply search filter if provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    (x.Name != null && x.Name.ToLower().Contains(searchTerm)) ||
                    (x.LocalName != null && x.LocalName.ToLower().Contains(searchTerm)) ||
                    (x.ShortName != null && x.ShortName.ToLower().Contains(searchTerm))
                );
            }

            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Return the total count
            return await query.CountAsync(token);
        }


        public async Task<List<SelectListdto>> GetAllDistrict(string searchTerm, string companyId, string selectedvalue, CancellationToken token)
        {

            var query = _dbContext.Districts.AsQueryable();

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
                query = query.Where(d => d.Name.ToLower().Contains(lowerCaseSearchTerm));
            }

            var result = await query.Select(d => new SelectListdto
            {
                Id = d.Id,
                Text = d.Name
            }).ToListAsync(token);

            return result;
        }
    }
}
