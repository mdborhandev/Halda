using Halda.Core.Models.AttendanceTemp;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class LeavesDevRepository : BaseRepository<LeavesDev, string>, ILeavesDevRepository
    {
        public LeavesDevRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.leaves_dev.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.LeaveName.ToLower().Contains(searchTerm) ||
                                         x.AllowedFor.ToLower().Contains(searchTerm));
            }

            // Filter by Company ID
            return await query.CountAsync(token);
        }

        public async Task<List<LeavesDev>> GetLeaveListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            var query = _dbContext.leaves_dev.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.LeaveName.ToLower().Contains(searchTerm) ||
                                         x.AllowedFor.ToLower().Contains(searchTerm));
            }

            // Filter by Company ID
            query = query.Where(x => x.CompanyId == companyId && x.IsDelete == false);

            // Get total record count
            int totalRecordCount = await query.CountAsync(token);

            // Paginate the results
            var leaves = await query
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return leaves;
        }

    }
}
