using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface.PerformanceInterface;

namespace Halda.DataAccess.Repositories.Implementation.PerformanceRepository
{
    public class AppraisalModuleScoreDetailRepository : BaseRepository<AppraisalModuleScoreDetail, string>, IAppraisalModuleScoreDetailRepository
    {
        public AppraisalModuleScoreDetailRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}