using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface.PerformanceInterface;

namespace Halda.DataAccess.Repositories.Implementation.PerformanceRepository
{
    public class KRAvsGoalRepository : BaseRepository<KRAvsGoal, string>, IKRAvsGoalRepository
    {
        public KRAvsGoalRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}
