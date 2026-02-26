using Halda.Core.Models.Learning;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class TrainingModuleRepository : BaseRepository<TrainingModule, string>, ITrainingModuleRepository
    {
        public TrainingModuleRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}
