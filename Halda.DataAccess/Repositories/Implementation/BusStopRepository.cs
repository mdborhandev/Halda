using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class BusStopRepository : BaseRepository<Busstop, string>, IBusStopRepository
    {
        public BusStopRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        public async Task<List<Busstop>> GetBusStopListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.busstops.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.BusStopName.ToLower().Contains(searchTerm) ||
                    x.Rate.ToLower().Contains(searchTerm) ||  // Assuming Rate is stored as a string
                    x.Remarks.ToLower().Contains(searchTerm)
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Paginate the results
            var busStops = await query
                .OrderBy(x => x.BusStopName) // Adjust the ordering as needed
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return busStops;
        }
        public async Task<int> GetTotalBusStopCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.busstops.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.BusStopName.ToLower().Contains(searchTerm) ||
                    x.Rate.ToLower().Contains(searchTerm) ||
                    x.Remarks.ToLower().Contains(searchTerm)
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            return await query.CountAsync(token);
        }

    }
}
