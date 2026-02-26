using Halda.Core.Models.Process;
using System;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEarnedLeaveSettingsRepository : IRepository<EarnedLeaveSettings, string>
    {
        //Task<EarnedLeaveSettings> GetFirstOrDefaultAsync(Expression<Func<EarnedLeaveSettings, bool>> predicate);
    }
}