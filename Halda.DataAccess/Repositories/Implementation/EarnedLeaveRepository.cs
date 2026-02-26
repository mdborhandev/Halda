using Halda.Core.Models.Process;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EarnedLeaveRepository : BaseRepository<EarnedLeave, string>, IEarnedLeaveRepository
    {
        public EarnedLeaveRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        // Override GetAll to include navigation properties
        public override IList<EarnedLeave> GetAll()
        {
            return _dbContext.Set<EarnedLeave>()
                .Include(e => e.Employee)
                .Include(e => e.Designation)
                .Include(e => e.Section)
                .Where(x => !x.IsDelete)
                .ToList();
        }

        // Override GetAllAsync to include navigation properties
        public override async Task<IList<EarnedLeave>> GetAllAsync(CancellationToken token)
        {
            return await _dbContext.Set<EarnedLeave>()
                .Include(e => e.Employee)
                .Include(e => e.Designation)
                .Include(e => e.Section)
                .Where(x => !x.IsDelete)
                .ToListAsync(token);
        }

        // Add a method to get IQueryable with includes for filtering
        public IQueryable<EarnedLeave> GetQueryable()
        {
            return _dbContext.Set<EarnedLeave>()
                .Where(x => !x.IsDelete)
                .Include(e => e.Employee)
                .Include(e => e.Designation)
                .Include(e => e.Section);
        }

        // Custom find method with includes
        public async Task<IEnumerable<EarnedLeave>> FindWithIncludes(Expression<Func<EarnedLeave, bool>> predicate)
        {
            return await _dbContext.Set<EarnedLeave>()
                .Include(e => e.Employee)
                .Include(e => e.Designation)
                .Include(e => e.Section)
                .Where(predicate)
                .ToListAsync();
        }

        public async Task<EarnedLeave> GetFirstOrDefaultAsync(Expression<Func<EarnedLeave, bool>> predicate)
        {
            return await _dbContext.Set<EarnedLeave>()
                .Include(e => e.Employee)
                .Include(e => e.Designation)
                .Include(e => e.Section)
                .FirstOrDefaultAsync(predicate);
        }

        // Get earned leave list with filtering by period
        public async Task<IList<EarnedLeave>> GetEarnedLeaveListAsync(
            string companyId,
            string filterType = "monthly",
            int? year = null,
            int? month = null,
            string quarter = null)
        {
            var query = _dbContext.Set<EarnedLeave>()
                .Include(e => e.Employee)
                .Include(e => e.Designation)
                .Include(e => e.Section)
                .Where(e => e.CompanyId == companyId && !e.IsDelete);

            // Apply date filters based on filterType
            if (year.HasValue)
            {
                if (filterType == "monthly" && month.HasValue)
                {
                    // Filter by specific month and year
                    query = query.Where(e =>
                        e.DtInput.Year == year.Value &&
                        e.DtInput.Month == month.Value);
                }
                else if (filterType == "quarterly" && !string.IsNullOrEmpty(quarter))
                {
                    // Filter by quarter
                    var (startMonth, endMonth) = quarter switch
                    {
                        "Q1" => (1, 3),
                        "Q2" => (4, 6),
                        "Q3" => (7, 9),
                        "Q4" => (10, 12),
                        _ => (1, 12)
                    };

                    query = query.Where(e =>
                        e.DtInput.Year == year.Value &&
                        e.DtInput.Month >= startMonth &&
                        e.DtInput.Month <= endMonth);
                }
                else if (filterType == "annually")
                {
                    // Filter by year only
                    query = query.Where(e => e.DtInput.Year == year.Value);
                }
            }

            return await query.ToListAsync();
        }

        // Get earned leave list with filtering - returns IQueryable for further operations
        public IQueryable<EarnedLeave> GetEarnedLeaveQuery(
            string companyId,
            string filterType = "monthly",
            int? year = null,
            int? month = null,
            string quarter = null)
        {
            var query = _dbContext.Set<EarnedLeave>()
                .Include(e => e.Employee)
                .Include(e => e.Designation)
                .Include(e => e.Section)
                .Where(e => e.CompanyId == companyId && !e.IsDelete);

            // Apply date filters based on filterType
            if (year.HasValue)
            {
                if (filterType == "monthly" && month.HasValue)
                {
                    query = query.Where(e =>
                        e.DtInput.Year == year.Value &&
                        e.DtInput.Month == month.Value);
                }
                else if (filterType == "quarterly" && !string.IsNullOrEmpty(quarter))
                {
                    var (startMonth, endMonth) = quarter switch
                    {
                        "Q1" => (1, 3),
                        "Q2" => (4, 6),
                        "Q3" => (7, 9),
                        "Q4" => (10, 12),
                        _ => (1, 12)
                    };

                    query = query.Where(e =>
                        e.DtInput.Year == year.Value &&
                        e.DtInput.Month >= startMonth &&
                        e.DtInput.Month <= endMonth);
                }
                else if (filterType == "annually")
                {
                    query = query.Where(e => e.DtInput.Year == year.Value);
                }
            }

            return query;
        }
    }
}