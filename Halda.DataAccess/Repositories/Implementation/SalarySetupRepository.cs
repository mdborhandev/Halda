using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SalarySetupRepository : BaseRepository<SalarySetup, string>, ISalarySetupRepository
    {
        public SalarySetupRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}