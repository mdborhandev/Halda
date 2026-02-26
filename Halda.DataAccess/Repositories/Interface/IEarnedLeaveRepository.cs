using Halda.Core.Models.Process;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEarnedLeaveRepository : IRepository<EarnedLeave, string>
    {
        Task<EarnedLeave> GetFirstOrDefaultAsync(Expression<Func<EarnedLeave, bool>> predicate);
        IQueryable<EarnedLeave> GetQueryable();
        Task<IEnumerable<EarnedLeave>> FindWithIncludes(Expression<Func<EarnedLeave, bool>> predicate);

        // Methods for filtered queries
        Task<IList<EarnedLeave>> GetEarnedLeaveListAsync(
            string companyId,
            string filterType = "monthly",
            int? year = null,
            int? month = null,
            string quarter = null);

        IQueryable<EarnedLeave> GetEarnedLeaveQuery(
            string companyId,
            string filterType = "monthly",
            int? year = null,
            int? month = null,
            string quarter = null);
    }
}