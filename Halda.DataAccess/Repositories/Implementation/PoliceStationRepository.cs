using Halda.Core.DTO;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class PoliceStationRepository : BaseRepository<PoliceStation, string>, IPoliceStationRepository
    {
        public PoliceStationRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        public async Task<List<PoliceStation>> GetPoliceStationAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            var query = _dbContext.policeStations
                .Include(x => x.District)
                .AsNoTracking()  // Optimizing performance for read-only queries
                .Where(x => x.CompanyId == companyId && !x.IsDelete);  // Apply company filter at the beginning

            // Apply search filter directly
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();

                query = query.Where(x =>
                    (x.Name != null && x.Name.ToLower().Contains(searchTerm)) ||
                    (x.LocalName != null && x.LocalName.ToLower().Contains(searchTerm)) ||
                    (x.District.Name != null && x.District.Name.ToLower().Contains(searchTerm))
                );
            }

            // Get total record count
            int totalRecordCount = await query.CountAsync(token);

            // Paginate the results
            var policeStations = await query
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return policeStations;
        }

        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.policeStations
                .Include(x => x.District)
                .AsNoTracking()  // Optimizing performance for read-only queries
                .Where(x => x.CompanyId == companyId && !x.IsDelete);  // Apply company filter at the beginning

            // Apply search filter directly
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();

                query = query.Where(x =>
                    (x.Name != null && x.Name.ToLower().Contains(searchTerm)) ||
                    (x.LocalName != null && x.LocalName.ToLower().Contains(searchTerm)) ||
                    (x.District.Name != null && x.District.Name.ToLower().Contains(searchTerm))
                );
            }

            // Return the total record count
            return await query.CountAsync(token);
        }


        public async Task<List<SelectListdto>> GetAllPoliceStation(string searchTerm, string companyId, string selectedvalue, CancellationToken token)
        {

            var query = _dbContext.policeStations.AsQueryable();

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
