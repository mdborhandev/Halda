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
    public class ProcessLockRepository : BaseRepository<Processlock, string>, IProcessLockRepository
    {
        public ProcessLockRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<Processlock>> GetProcessLockListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5, string fromDate = "", string toDate = "")
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.processlocks.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.LockType.ToLower().Contains(searchTerm)  
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Apply date filters if provided
            if (!string.IsNullOrEmpty(fromDate))
            {
                var parsedFromDate = DateOnly.Parse(fromDate);
                query = query.Where(x => x.LockDate >= parsedFromDate);
            }

            if (!string.IsNullOrEmpty(toDate))
            {
                var parsedToDate = DateOnly.Parse(toDate);
                query = query.Where(x => x.LockDate <= parsedToDate);
            }

            // Paginate the results
            var processLocks = await query
                .OrderBy(x => x.LockDate) // Adjust the ordering as needed
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return processLocks;
        }

        public async Task<int> GetTotalProcessLockCountAsync(string searchTerm, string companyId, CancellationToken token, string fromDate = "", string toDate = "")
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.processlocks.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.LockType.ToLower().Contains(searchTerm) 
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Apply date filters if provided
            if (!string.IsNullOrEmpty(fromDate))
            {
                var parsedFromDate = DateOnly.Parse(fromDate);
                query = query.Where(x => x.LockDate >= parsedFromDate);
            }

            if (!string.IsNullOrEmpty(toDate))
            {
                var parsedToDate = DateOnly.Parse(toDate);
                query = query.Where(x => x.LockDate <= parsedToDate);
            }

            return await query.CountAsync(token);
        }

    }
}
