using Halda.Core.Models.Process;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EarnedLeaveSettingsRepository : BaseRepository<EarnedLeaveSettings, string>, IEarnedLeaveSettingsRepository
    {
        public EarnedLeaveSettingsRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        //public async Task<EarnedLeaveSettings> GetFirstOrDefaultAsync(Expression<Func<EarnedLeaveSettings, bool>> predicate)
        //{
        //    return await _dbContext.Set<EarnedLeaveSettings>().FirstOrDefaultAsync(predicate);
        //}
    }
}