using Halda.Core.Models.Learning;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class TrainingModuleStatusRepository : BaseRepository<TrainingModuleStatus, string>, ITrainingModuleStatusRepository
    {
        public TrainingModuleStatusRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}
